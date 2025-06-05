using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DCCK_Vision
{
    interface IServer
    {
        bool IsServerOn { get; }
        void SendData(object sender, string data);
        bool ServerOn();
    }
}
