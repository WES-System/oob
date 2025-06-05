using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Sockets;
using System.Net;

namespace DCCK_Vision
{
    public class RemoteData
    {
        #region field
        EndPoint _remoteEndPoint;
        Socket _workSocket;
        #endregion

        #region Property
        public EndPoint RemoteEndPoint
        {
            get { return _remoteEndPoint; }
            set { _remoteEndPoint = value; }
        }

        public Socket WorkSocket
        {
            get { return _workSocket; }
            set { _workSocket = value; }
        }
        #endregion

        public RemoteData()
        {
        }

        public RemoteData(Socket workSocket,EndPoint endPoint)
        {
            this._remoteEndPoint = endPoint;
            this._workSocket = workSocket;
        }
    }
}
