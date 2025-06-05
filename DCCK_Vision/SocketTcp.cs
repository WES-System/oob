using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
//using Loading;

namespace DCCK_Vision
{
    public class SocketTcp
    {
        private Socket socket;
        private IPEndPoint ipEndPoint;
        private byte[] tempByte = new byte[1024];
        private string recMsg;
        private bool connectedResult;
        private ServerOrClient socketStatus;
        public delegate void ConnectedHandle(object sender, ConnectedEventArgs e);
        public delegate void ReceiveHandle(object sender, ReceiveEventArgs e);
        public event ConnectedHandle ConnectedEvent;
        public event ReceiveHandle ReceiveEvent;
        private System.Threading.Thread connectThread = null;
        private System.Threading.Thread receiveThread = null;

        private object Connectlocker = new object();
        private object Receivelocker = new object();
        public class ConnectedEventArgs : EventArgs
        {
            public readonly bool Connected;
            public ConnectedEventArgs(bool connectResult)
            {
                Connected = connectResult;
            }
        }
        public class ReceiveEventArgs : EventArgs
        {
            public readonly string Message;
            public ReceiveEventArgs(string msg)
            {
                Message = msg;
            }
        }

        private void ConnectedDo(ConnectedEventArgs e)
        {
            if (ConnectedEvent != null)
            {
                ConnectedEvent(this, e);
            }
        }

        private void ReceivedDo(ReceiveEventArgs e)
        {
            if (ReceiveEvent != null)
            {
                ReceiveEvent(this, e);
            }
        }

        public enum ServerOrClient
        {
            Server,
            Client
        }

        public string IP
        {
            get
            {
                return ipEndPoint.Address.ToString();
            }

            set
            {
                ipEndPoint.Address = IPAddress.Parse(value);
            }
        }

        public int Port
        {
            get
            {
                return ipEndPoint.Port;
            }

            set
            {
                ipEndPoint.Port = value;
            }
        }

        public bool ConnectedResult
        {
            get
            {
                return connectedResult;
            }

            set
            {
                connectedResult = value;
            }
        }

        public SocketTcp(ServerOrClient serverOrClient, string ip, int port)
        {
            ipEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            this.socketStatus = serverOrClient;

            connectThread = new System.Threading.Thread(Connect);
            connectThread.SetApartmentState(System.Threading.ApartmentState.STA);
            connectThread.IsBackground = true;
            connectThread.Start();

            receiveThread = new System.Threading.Thread(ReceiveData);
            receiveThread.SetApartmentState(System.Threading.ApartmentState.STA);
            receiveThread.IsBackground = true;
            receiveThread.Start();
            recMsg = "";
        }

        public void Connect()
        {
            while (true)
            {
                lock (this)
                {
                    if (socketStatus == ServerOrClient.Server)
                    {
                        try
                        {
                            System.Threading.Thread.Sleep(500);
                            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                            socket.Bind(ipEndPoint);
                            socket.Listen(2);
                            socket = socket.Accept();

                            connectedResult = true;
                            ConnectedEventArgs e = new ConnectedEventArgs(connectedResult);
                            ConnectedDo(e);
                            break;
                        }
                        catch
                        {
                            connectedResult = false;
                        }

                    }
                    else
                    {
                        try
                        {
                            System.Threading.Thread.Sleep(500);
                            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                            socket.Connect(ipEndPoint);
                            connectedResult = true;
                            ConnectedEventArgs e = new ConnectedEventArgs(connectedResult);
                            ConnectedDo(e);
                            break;
                        }
                        catch
                        {
                            connectedResult = false;
                        }
                    }
                }
            }
        }

        public void SendData(string data)
        {
            if (socket.Connected)
            {
                byte[] buffer = Encoding.ASCII.GetBytes(data);
                try
                {
                    socket.Send(buffer, buffer.Length, SocketFlags.None);
                }
                catch
                {
                    //System.Windows.Forms.MessageBox.Show("网络可能没有成功连接，发送数据时出现错误!");
                }
            }
            else
            {
                //System.Windows.Forms.MessageBox.Show("网络未连接!");
            }
        }

       
        public void ReceiveData()
        {
            while (true)
            {
                lock (Receivelocker)
                {
                    if (socket != null)
                    {
                        if (socket.Connected)
                        {
                            int recLength = 0;
                            try
                            {
                                recLength = socket.Receive(tempByte, tempByte.Length, SocketFlags.None);
                                if (recLength == 0)
                                {
                                    byte[] temp = Encoding.ASCII.GetBytes(" ");
                                    System.Threading.Thread.Sleep(700);
                                    try
                                    {
                                        if (socket.Connected)
                                            socket.Send(temp);
                                    }
#pragma warning disable CS0168 // 声明了变量“ex”，但从未使用过
                                    catch (Exception ex)
#pragma warning restore CS0168 // 声明了变量“ex”，但从未使用过
                                    {
                                        //Log.write(DateTime.Now.ToString()+ex.ToString(), PathCollection.LogPath);
                                        //Log.write(DateTime.Now.ToString() + ex.ToString(), PathCollection.LogPath);
                                        connectedResult = false;
                                        ConnectedEventArgs e = new ConnectedEventArgs(connectedResult);
                                        ConnectedDo(e);
                                        if (this.socket.Connected)
                                        {
                                            this.socket.Shutdown(SocketShutdown.Both);
                                        }
                                        if (this.socket != null)
                                        {
                                            this.socket.Close();
                                            this.socket = null;
                                        }
                                        GC.Collect();
                                        this.socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                                        System.Threading.Thread connectThread = new System.Threading.Thread(Connect);
                                        connectThread.SetApartmentState(System.Threading.ApartmentState.STA);
                                        connectThread.IsBackground = true;
                                        connectThread.Priority = System.Threading.ThreadPriority.Normal;
                                        connectThread.Start();
                                    }
                                }
                            }
#pragma warning disable CS0168 // 声明了变量“ex”，但从未使用过
                            catch (Exception ex)
#pragma warning restore CS0168 // 声明了变量“ex”，但从未使用过
                            {
                                if (this.socket != null)
                                {
                                    connectedResult = false;
                                    ConnectedEventArgs e = new ConnectedEventArgs(connectedResult);
                                    ConnectedDo(e);
                                    if (this.socket.Connected)
                                    {
                                        this.socket.Shutdown(SocketShutdown.Both);
                                    }
                                    if (this.socket != null)
                                    {
                                        this.socket.Close();
                                        this.socket = null;
                                    }
                                    GC.Collect();
                                    this.socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                                    System.Threading.Thread connectThread = new System.Threading.Thread(Connect);
                                    connectThread.SetApartmentState(System.Threading.ApartmentState.STA);
                                    connectThread.IsBackground = true;
                                    connectThread.Priority = System.Threading.ThreadPriority.Normal;
                                    connectThread.Start();
                                }

                            }
                            if (recLength > 0)
                            {
                                recMsg = Encoding.ASCII.GetString(tempByte, 0, recLength);
                                ReceiveEventArgs e = new ReceiveEventArgs(recMsg);
                                ReceivedDo(e);
                            }
                        }
                    }
                }
            }
        }
        public void DisConnected()
        {
            if (this.socket.Connected)
            {
                this.socket.Shutdown(SocketShutdown.Both);
            }
            if (this.socket != null)
            {
                lock (Connectlocker)
                {
                    connectThread.Abort();
                }
                lock (Receivelocker)
                {
                    receiveThread.Abort();
                }
                this.socket.Close();
                this.socket = null;
            }
            GC.Collect();
        }
    }
}
