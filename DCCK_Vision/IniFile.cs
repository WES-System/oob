using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DCCK_Vision;

namespace DCCK_Vision
{
    public class ConfigSection
    {
        public string SaveImage;
        public string SaveOKImage;
        public string SaveNGImage;
        public string TuBiaoPath;
        public string LogEnable;
        public string IsRotation;
        public string RecordIndex;
        public string RecordIndex2;
        public string RecordIndex3;
        public string RecordIndex4;
        public string ImagePathOK;
        public string ImagePathNG;
        public string ImagePathTuBiao;
        public string selectimageindex;
        public string Column;
        public string Row;
        public string ByPass;
        public string TotalCount ;
        public string FailCount ;
        public string OKCount ;
        public string ByPassCount;
        public string OOBCount;
        public string NoTemplateCount;
        public string okflag;
        public string time;
        public string ismessagebox;
        public string picture;
        #region 7.26新增
        public string Line;
        #endregion
    }

    public class ProductConfig
    {
        public string sum;
        public string passnum;
        public string ID;
    }
  
    public class CommunicationSection
    {
        public string DefaultOnline;
    }


    public class EthernetSection
    {
        public string MotionIP;
        public string MotionPort;
        public string OPIP;
        public string OPPort;
        public string IP;
        public string Port;
    }

    public class ComPortSection
    {
        public string PortName1;
        public string DataBits1;
        public string BaudRate1;
        public string Parity1;
        public string StopBits1;
        public string PortName2;
        public string DataBits2;
        public string BaudRate2;
        public string Parity2;
        public string StopBits2;
        public string PortName3;
        public string DataBits3;
        public string BaudRate3;
        public string Parity3;
        public string StopBits3;
       
    }
    internal class RegisterSection
    {
        public string Key;
    }

    public class IniFile
    {
        #region field
        private string _path;
        IniOperation _iniOperation;
        private ConfigSection _config;
        private ProductConfig _productconfig;
        private CommunicationSection _communication;
        private EthernetSection _ethernet;
        private RegisterSection _register;
        private ComPortSection _comport;

        #endregion

        #region Property
        public ConfigSection Config
        {
            get { return _config; }
            set { _config = value; }
        }
        
        public ComPortSection Comport
        {
            get { return _comport; }
            set { _comport = value; }
        }
        public ProductConfig productconfig
        {
            get { return _productconfig; }
            set { _productconfig = value; }
        }
     
        public CommunicationSection Communication
        {
            get { return _communication; }
            set { _communication = value; }
        }
        public EthernetSection Ethernet
        {
            get { return _ethernet; }
            set { _ethernet = value; }
        }
        internal RegisterSection Register
        {
            get { return _register; }
            set { _register = value; }
        }
        #endregion

        public IniFile(string flag,string path)
        {
            this._path = path;
            _iniOperation = new IniOperation(_path);
            _config = new ConfigSection();
            _productconfig = new ProductConfig();
            _communication = new CommunicationSection();
            _comport = new ComPortSection();
            _ethernet = new EthernetSection();
            _register = new RegisterSection();
  
            switch (flag)
            {
                case "Common":

                    ReadConfigSection();
                    ReadProductConfigSection();
                    ReadCommunicationSection();
                    ReadEtherNetSection();
                    ReadRegisterSection();
                    ReadComport();
                    break;
                default:
                    break;
            }
        }

     



        private void ReadConfigSection()
        {
            _config.LogEnable = _iniOperation.ReadValue("Config", "LogEnabled");
            _config.IsRotation = _iniOperation.ReadValue("Config", "IsRotation");
            _config.SaveImage = _iniOperation.ReadValue("Config", "SaveImage");
            _config.SaveOKImage = _iniOperation.ReadValue("Config", "SaveOKImage");
            _config.SaveNGImage = _iniOperation.ReadValue("Config", "SaveNGImage");
            _config.RecordIndex = _iniOperation.ReadValue("Config", "RecordIndex");
            _config.RecordIndex2 = _iniOperation.ReadValue("Config", "RecordIndex2");
            _config.RecordIndex3 = _iniOperation.ReadValue("Config", "RecordIndex3");
            _config.RecordIndex4 = _iniOperation.ReadValue("Config", "RecordIndex4");
            _config.ImagePathOK = _iniOperation.ReadValue("Config", "ImagePathOK");
            _config.ImagePathNG = _iniOperation.ReadValue("Config", "ImagePathNG");
           
            _config.ImagePathTuBiao = _iniOperation.ReadValue("Config", "ImagePathTuBiao");
            _config.selectimageindex = _iniOperation.ReadValue("Config", "selectimageindex");
            _config.Column = _iniOperation.ReadValue("Config", "Column");
            _config.Row = _iniOperation.ReadValue("Config", "Row");
            _config.ByPass = _iniOperation.ReadValue("Config", "ByPass");

            _config.TotalCount = _iniOperation.ReadValue("Config", "TotalCount");
            _config.OKCount = _iniOperation.ReadValue("Config", "OKCount");
            _config.FailCount = _iniOperation.ReadValue("Config", "FailCount");
            _config.ByPassCount = _iniOperation.ReadValue("Config", "ByPassCount");
            _config.OOBCount = _iniOperation.ReadValue("Config", "OOBCount");
            _config.NoTemplateCount = _iniOperation.ReadValue("Config", "NoTemplateCount");
            _config.okflag = _iniOperation.ReadValue("Config", "okflag");
            _config.time = _iniOperation.ReadValue("Config", "time");
            _config.ismessagebox = _iniOperation.ReadValue("Config", "ismessagebox");
            _config.picture = _iniOperation.ReadValue("Config", "picture");

            _config.Line = _iniOperation.ReadValue("Config", "Line");
        }

        public void WriteConfigSection()
        {
            string sectionName="Config";
            _iniOperation.WriteValue(sectionName, "LogEnabled", _config.LogEnable);
            _iniOperation.WriteValue(sectionName, "IsRotation", _config.IsRotation);
            _iniOperation.WriteValue(sectionName, "SaveImage", _config.SaveImage);
            _iniOperation.WriteValue(sectionName, "SaveOKImage", _config.SaveOKImage);
            _iniOperation.WriteValue(sectionName, "SaveNGImage", _config.SaveNGImage);
            _iniOperation.WriteValue(sectionName, "RecordIndex", _config.RecordIndex);
            _iniOperation.WriteValue(sectionName, "RecordIndex2", _config.RecordIndex2);
            _iniOperation.WriteValue(sectionName, "RecordIndex3", _config.RecordIndex3);
            _iniOperation.WriteValue(sectionName, "RecordIndex4", _config.RecordIndex4);
            _iniOperation.WriteValue(sectionName, "ImagePathOK", _config.ImagePathOK);
            _iniOperation.WriteValue(sectionName, "ImagePathNG", _config.ImagePathNG);
            _iniOperation.WriteValue(sectionName, "ImagePathTuBiao", _config.ImagePathTuBiao);
            _iniOperation.WriteValue(sectionName, "selectimageindex", _config.selectimageindex);
            _iniOperation.WriteValue(sectionName, "Column", _config.Column);
            _iniOperation.WriteValue(sectionName, "Row", _config.Row);
            _iniOperation.WriteValue(sectionName, "ByPass", _config.ByPass);

            _iniOperation.WriteValue(sectionName, "TotalCount", _config.TotalCount);
            _iniOperation.WriteValue(sectionName, "OKCount", _config.OKCount);
            _iniOperation.WriteValue(sectionName, "FailCount", _config.FailCount);
            _iniOperation.WriteValue(sectionName, "ByPassCount", _config.ByPassCount);
            _iniOperation.WriteValue(sectionName, "OOBCount", _config.OOBCount);
            _iniOperation.WriteValue(sectionName, "NoTemplateCount", _config.NoTemplateCount);

            _iniOperation.WriteValue(sectionName, "okflag", _config.okflag);
            _iniOperation.WriteValue(sectionName, "time", _config.time);
            _iniOperation.WriteValue(sectionName, "ismessagebox", _config.ismessagebox);
            _iniOperation.WriteValue(sectionName, "picture", _config.picture);
        }

        private void ReadProductConfigSection()
        {
            _productconfig.sum  = _iniOperation.ReadValue("ProductConfig", "sum");
            _productconfig.passnum  = _iniOperation.ReadValue("ProductConfig", "passnum");
            _productconfig.ID = _iniOperation.ReadValue("ProductConfig", "ID");
 
        }

        public void WriteProductConfigSection()
        {
            string sectionName = "ProductConfig";
            _iniOperation.WriteValue(sectionName, "sum", _productconfig .sum );
            _iniOperation.WriteValue(sectionName, "passnum",_productconfig .passnum );
            _iniOperation.WriteValue(sectionName, "ID", _productconfig.ID );
           

        }
        private void ReadCommunicationSection()
        {
            _communication.DefaultOnline = _iniOperation.ReadValue("Communication", "DefaultOnline");
        }

        public void WriteCommunicationSection()
        {
             _iniOperation.WriteValue("Communication", "DefaultOnline", _communication.DefaultOnline);
        }

        private void ReadEtherNetSection()
        {
            _ethernet.MotionIP = _iniOperation.ReadValue("EtherNet", "MotionIP");
            _ethernet.MotionPort = _iniOperation.ReadValue("EtherNet", "MotionPort");
            _ethernet.OPIP = _iniOperation.ReadValue("EtherNet", "OPIP");
            _ethernet.OPPort = _iniOperation.ReadValue("EtherNet", "OPPort");
            _ethernet.IP = _iniOperation.ReadValue("EtherNet", "IP");
            _ethernet.Port = _iniOperation.ReadValue("EtherNet", "Port");
        }

        public void WriteEtherNetSection()
        {
            _iniOperation.WriteValue("EtherNet", "MotionIP", _ethernet.MotionIP);
            _iniOperation.WriteValue("EtherNet", "MotionPort", _ethernet.MotionPort);
            _iniOperation.WriteValue("EtherNet", "OPIP", _ethernet.OPIP);
            _iniOperation.WriteValue("EtherNet", "OPPort", _ethernet.OPPort);
        }
        private void ReadComport()
        {
            _comport.PortName1 = _iniOperation.ReadValue("ComPort", "PortName1");
            _comport.DataBits1 = _iniOperation.ReadValue("ComPort", "DataBits1");
            _comport.BaudRate1 = _iniOperation.ReadValue("ComPort", "BaudRate1");
            _comport.Parity1 = _iniOperation.ReadValue("ComPort", "Parity1");
            _comport.StopBits1 = _iniOperation.ReadValue("ComPort", "StopBits1");
            _comport.PortName2 = _iniOperation.ReadValue("ComPort", "PortName2");
            _comport.DataBits2 = _iniOperation.ReadValue("ComPort", "DataBits2");
            _comport.BaudRate2 = _iniOperation.ReadValue("ComPort", "BaudRate2");
            _comport.Parity2 = _iniOperation.ReadValue("ComPort", "Parity2");
            _comport.StopBits2 = _iniOperation.ReadValue("ComPort", "StopBits2");
            _comport.PortName3 = _iniOperation.ReadValue("ComPort", "PortName3");
            _comport.DataBits3 = _iniOperation.ReadValue("ComPort", "DataBits3");
            _comport.BaudRate3 = _iniOperation.ReadValue("ComPort", "BaudRate3");
            _comport.Parity3 = _iniOperation.ReadValue("ComPort", "Parity3");
            _comport.StopBits3 = _iniOperation.ReadValue("ComPort", "StopBits3");
            
        }
        public void WriteComport()
        {
            _iniOperation.WriteValue("ComPort", "PortName", _comport.PortName1);
            _iniOperation.WriteValue("ComPort", "DataBits", _comport.DataBits1);
            _iniOperation.WriteValue("ComPort", "BaudRate", _comport.BaudRate1);
            _iniOperation.WriteValue("ComPort", "Parity", _comport.Parity1);
            _iniOperation.WriteValue("ComPort", "StopBits", _comport.StopBits1);
            _iniOperation.WriteValue("ComPort", "PortName", _comport.PortName2);
            _iniOperation.WriteValue("ComPort", "DataBits", _comport.DataBits2);
            _iniOperation.WriteValue("ComPort", "BaudRate", _comport.BaudRate2);
            _iniOperation.WriteValue("ComPort", "Parity", _comport.Parity2);
            _iniOperation.WriteValue("ComPort", "StopBits", _comport.StopBits2);
            _iniOperation.WriteValue("ComPort", "PortName", _comport.PortName3);
            _iniOperation.WriteValue("ComPort", "DataBits", _comport.DataBits3);
            _iniOperation.WriteValue("ComPort", "BaudRate", _comport.BaudRate3);
            _iniOperation.WriteValue("ComPort", "Parity", _comport.Parity3);
            _iniOperation.WriteValue("ComPort", "StopBits", _comport.StopBits3);
           
        }
        private void ReadRegisterSection()
        {
            _register.Key = _iniOperation.ReadValue("Register", "Key");
        }

        public void WriteRegisterSection()
        {
            _iniOperation.WriteValue("Register", "Key", _register.Key);
        }
    }
}
