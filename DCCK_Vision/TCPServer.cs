using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Collections.Generic;
using DCCK_Vision;

namespace dcck_2013
{
    public delegate void ShowMsg(string text);

    public class ReceivedInfoEventArgs : EventArgs
    {
        public ReceivedInfoEventArgs(string data, RemoteData rmtData)
        {
            this._data = data;
            this._rmtData = rmtData;
        }

        string _data;
        RemoteData _rmtData;

        public RemoteData RmtData
        {
            get { return _rmtData; }
            set { _rmtData = value; }
        }

        public string Data
        {
            get { return _data; }
            set { _data = value; }
        }
    }

    // State object for reading client data asynchronously
    public class StateObject
    {
        // Client  socket.
        public Socket workSocket = null;
        // Size of receive buffer.
        public const int BufferSize = 1024;
        // Receive buffer.
        public byte[] buffer = new byte[BufferSize];
        // Received data string.
        public StringBuilder sb = new StringBuilder();
    }

    public class AsynchronousSocketListener : IDisposable,IServer
    {
        // Thread signal.
        public static ManualResetEvent allDone = new ManualResetEvent(false);
        private Socket server;
        public Socket client;
        private List<RemoteData> _remotelist;
        private bool _listened = false;
        public event EventHandler<ReceivedInfoEventArgs> DataReceived;
        public AsyncCallback pfnWorkerCallBack;
        //Thread serverThread;
        private  IPAddress _ipAddress;// = IPAddress.Parse("192.168.1.222");
        private int _port;


        

        private AsynchronousSocketListener()
        {
        }

        public AsynchronousSocketListener(string ip, int port)
        {
            this._ipAddress = IPAddress.Parse(ip);
            this._port = port;
        }

        #region 实现Iserver接口
        public bool IsServerOn
        {
            get { return _listened; }
        }

        //public void SendData(object sender, string data)
        //{
        //    RemoteData rmt = (RemoteData)sender;
        //    Send(rmt.WorkSocket, data);

        //}
        public void SendData(object sender, string data)
        {
            RemoteData rmt = (RemoteData)sender;
            Send(rmt.WorkSocket, data);

        }
        public bool  ServerOn()
        {
            try
            {
                ThreadPool.QueueUserWorkItem(StartListening);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        public  void StartListening(object obj)
        {
            IPEndPoint localEndPoint = new IPEndPoint(_ipAddress, _port);
            
            // Create a TCP/IP socket.
            server = new Socket(AddressFamily.InterNetwork,
                                SocketType.Stream, ProtocolType.Tcp);

            // Bind the socket to the local endpoint and listen for incoming connections.
            try
            {
                server.Bind(localEndPoint);
               
                server.Listen(10);
                _listened = true;
                while (true)
                {
                    // Set the event to nonsignaled state.
                    allDone.Reset();

                    // Start an asynchronous socket to listen for connections.
                    if (server != null)
                    {
                        server.BeginAccept(new AsyncCallback(AcceptCallback), server);
                    }
                    else
                    {
                        break;
                    }
                    allDone.WaitOne();
                }
            }
            catch (ObjectDisposedException exception)
            {
                //Console.WriteLine(exception.Message);
            }
            catch (SocketException se)
            {
               // MessageBox.Show(se.ErrorCode.ToString() + ": " + se.Message, "Socket Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
            }
            catch (Exception e)
            {
                //MessageBox.Show(e.ToString() + "\r\n" + e.Message);
            }
        }

        public  void AcceptCallback(IAsyncResult ar)
        {
            // Signal the main thread to continue.
            try
            {
                allDone.Set();

                // Get the socket that handles the client request.
                if (_listened)
                {
                    Socket listener = (Socket)ar.AsyncState;
                   
                    if (listener != null)
                    {
                       
                        //已连接上                        
                        //Socket handler = listener.EndAccept(ar);//得到客户端的socket
                        client = listener.EndAccept(ar);
                        Console.WriteLine( client.RemoteEndPoint.ToString() + " 已连接" );
                        RemoteData remoteData = new RemoteData(client, client.RemoteEndPoint);
                        if (_remotelist == null)
                        {
                            _remotelist = new List<RemoteData>();
                        }
                        _remotelist.Add(remoteData);
                        WaitForData(remoteData);
                    }
                }
            }
            catch(ObjectDisposedException exception)
            {
                Console.WriteLine(exception.ToString());
            }
            catch (Exception e)
            {
                //MessageBox.Show(e.ToString());
            }
        }

        public void WaitForData(RemoteData remoteData)
        {
            try
            {
                if (pfnWorkerCallBack == null)
                {
                    // Specify the call back function which is to be 
                    // invoked when there is any write activity by the 
                    // connected client
                    pfnWorkerCallBack = new AsyncCallback(ReadCallback);
                }
                StateObject state = new StateObject();
                state.workSocket = remoteData.WorkSocket;
                // Start receiving any data written by the connected client
                remoteData.WorkSocket.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0, pfnWorkerCallBack, state);
            }
            catch (SocketException se)
            {
               // MessageBox.Show(se.Message);
            }
        }

        public  void ReadCallback(IAsyncResult ar)
        {
            try
            {
                String content = String.Empty;

                // Retrieve the state object and the handler socket
                // from the asynchronous state object.
                StateObject state = (StateObject)ar.AsyncState;
                Socket handler = state.workSocket;

                // Read data from the client socket. 
                int bytesRead = handler.EndReceive(ar);
                RemoteData rmtData = new RemoteData(handler, handler.RemoteEndPoint);
                if (bytesRead == 0)
                {
                    bool isFound = false;
                    int index = 0;                    

                    for (int i = 0; i < _remotelist.Count; i++)
                    {
                        if (_remotelist[i].RemoteEndPoint == rmtData.RemoteEndPoint)
                        {
                            isFound = true;
                            index = i;
                            break;
                        }
                    }
                    if (isFound)
                    {
                        _remotelist.RemoveAt(index);
                    }
                    Console.WriteLine(rmtData.RemoteEndPoint.ToString() + " 远程已断开");
                }

                // Data was read from the client socket.
                if (bytesRead > 0)
                {
                    // There  might be more data, so store the data received so far.
                    state.sb.Append(Encoding.ASCII.GetString(state.buffer, 0, bytesRead));

                    content = state.sb.ToString();
                    ReceivedInfoEventArgs e = new ReceivedInfoEventArgs(content, rmtData);
                    OnReceived(e);
                    state.sb.Remove(0, state.sb.Length);

                    RemoteData remoteData = new RemoteData(handler, handler.LocalEndPoint);
                    WaitForData(remoteData);
                }
            }
            catch (ObjectDisposedException ex)
            {
                Console.WriteLine(ex.ToString());
            }
            catch (Exception e)
            {
                //MessageBox.Show(e.ToString());
            }
        }

        protected virtual void OnReceived(ReceivedInfoEventArgs e)
        {
            // Copy to a temporary variable to be thread-safe.
            EventHandler<ReceivedInfoEventArgs> temp = DataReceived;
            if (temp != null)
            {
                temp(this, e);
            }
        }

        

        public void Send(Socket handler, String data)
        {
            // Convert the string data to byte data using ASCII encoding.
            byte[] byteData = Encoding.ASCII.GetBytes(data);

            // Begin sending the data to the remote device.
            handler.BeginSend(byteData, 0, byteData.Length, 0, new AsyncCallback(SendCallback), handler);
        }



        private  void SendCallback(IAsyncResult ar)
        {
            try
            {
                // Retrieve the socket from the state object.
                Socket handler = (Socket)ar.AsyncState;
                // Complete sending the data to the remote device.
                int bytesSent = handler.EndSend(ar);
                Console.WriteLine("Sent {0} bytes to client.", bytesSent);
            }
            catch (Exception e)
            {
                //MessageBox.Show(e.ToString());
            }
        }

        public void Dispose()
        {
            if (server != null)
            {
                //server.Shutdown(SocketShutdown.Receive);
                server.Close();
                server = null;
                _listened = false;
            }

            if (_remotelist != null)
            {
                int count = _remotelist.Count;
                for (int i = 0; i < count; i++)
                {
                    if (_remotelist[i].WorkSocket != null)
                    {
                        if (_remotelist[i].WorkSocket.Connected)
                        {
                            _remotelist[i].WorkSocket.Shutdown(SocketShutdown.Both);
                            _remotelist[i].WorkSocket.Close();
                        }
                    }

                }
                _remotelist.Clear();
            }
            //try
            //{

            //    if (serverThread != null)
            //    {
            //        serverThread.Abort();
            //    }
            //}
            //catch
            //{
            //}
            //finally
            //{
            //    serverThread = null;
            //}
        }
        

    }
}