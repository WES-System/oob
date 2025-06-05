using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Configuration;
using System.Collections.Specialized;
using System.Diagnostics;
using Cognex.VisionPro;
using Cognex.VisionPro.ToolBlock;
using System.Data;

namespace DCCK_Vision
{

    public class Globals
    {
        public struct DisplayCount
        {
            public string Column;
            public string Row;
            public string TBNumber;
            public string CameraNumber;
        }
        public enum RunStateEnum
        {
            /// <summary>
            /// 运行OK
            /// </summary>
            Run_OK,
            /// <summary>
            /// 运行NG
            /// </summary>
            Run_NG,
            /// <summary>
            /// 待机状态
            /// </summary>
            Run_Wait,
        }
        public enum LoginLevel
        {
            Operator,
            Administrator
        }
        public struct CogCamerakDeal
        {
            public CogAcqFifoTool tool;
            public string path;
            public string tbname;
        }
        public struct ProductInformation
        {
            public string bupingfanhao;
            public string chanplx;
            public string ID;

        }
        public struct CogToolBlockDeal
        {
            public CogToolBlock tool;
            public string path;
            public string result;
            public string tbname;
            public string cameranumber;
            public string pointindex;
            public string Inspect;
        }
        public struct SFCInfo
        {
            public string SignalInfo;
            public string BoxInfo;

        }
        public static bool IsTemplate;
        public static string SmailImagePath;
        public static string CryImagePath;
        public static string WaitImagePath;
        public static string BoxFileName;
        public static string LabelFileName;
        public static string PLabelFileName;
        public static bool IsOnLine;
        public static string ReadBarcode;
        public static int CAMERA_NUM = 2;
        public static readonly string AppNameDir;
        public static readonly bool Trace;
        public static readonly string VppsXmlPath;
        public static readonly int MaxDisplay;
        public static LoginLevel Login;
        public static ProductInformation ProInfor;
        public static SFCInfo sfcinfo;
        public static CogToolBlockDeal[] Tool = new CogToolBlockDeal[200];
        public static string[] PLabelName = new string[50];
        public static string[] PLabelResult = new string[50];
        public static string[] LabelInfo = new string[50];
        public static DisplayCount _displaycount;
        public static CogCamerakDeal[] Cameras = new CogCamerakDeal[4];
        //public static IniProductFile prodata = null;
        public static string TemplateNmae = "1234";
        public static string barcode = "";
        public static bool ishavetemplate = true;
        public static string addname = "";
        public static string path_All = null;
        public static Boolean image_Save = false;
        public static string templatename12;
        public static string template;
        public static WebServer webServer = new WebServer();
        #region 10.8
        public static int time;
        #endregion
        static Globals()
        {
            AppNameDir = System.AppDomain.CurrentDomain.BaseDirectory;
            try
            {
                NameValueCollection appSettings = ConfigurationManager.AppSettings;
                Trace = System.Convert.ToBoolean(appSettings["Tracing"]);
                VppsXmlPath = System.Convert.ToString(appSettings["VppXmlPath"]);
                MaxDisplay = System.Convert.ToInt32(appSettings["MaxDisplay"]);
                Login = LoginLevel.Operator;
            }
            catch
            {
                Trace = false;
            }
        }

    }
}
