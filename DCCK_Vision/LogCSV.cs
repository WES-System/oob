using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;

namespace DCCK_Vision
{
    public class LogCSV
    {
        private static string logPath = string.Empty;
        private static object _lock = new object();

        public static string LogPath
        {
            get {
                    if (logPath == string.Empty)
                    {
                        logPath = System.AppDomain.CurrentDomain.BaseDirectory+"\\结果数据\\";
                       
                    }
                    return logPath;
                }
            set { LogCSV.logPath = value; }
        }

        public static void WriteLog(string name, string text, string path)
        {
            System.IO.StreamWriter sw = null;
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string fileFullFileName = path + name + ".csv";
            if (!File.Exists(fileFullFileName))
            {
                    string str = "DATA,USN,TemplateName,Inspection,SFCResult,VisionResult,Judge";
                    System.IO.File.AppendAllText(fileFullFileName, str, Encoding.Default);
                    System.IO.File.AppendAllText(fileFullFileName, "\r\n", Encoding.Default);
            }
            lock (_lock)
            {

                try
                {
                    System.IO.File.AppendAllText(fileFullFileName,DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss: ")+"," +text, Encoding.Default);
                    System.IO.File.AppendAllText(fileFullFileName, "\r\n", Encoding.Default);
            
                }
                catch
                {
                    foreach (Process process in System.Diagnostics.Process.GetProcesses())
                    {
                        if (process.ProcessName.ToUpper().Equals("EXCEL"))
                            process.Kill();    //杀进程
                    }
                    GC.Collect();
                    Thread.Sleep(200);
                    System.IO.File.AppendAllText(fileFullFileName, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss: ") + "," + text, Encoding.Default);
                    System.IO.File.AppendAllText(fileFullFileName, "\r\n", Encoding.Default);
            
                }
            }
        }
    }
}
