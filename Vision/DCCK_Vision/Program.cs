using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;

namespace DCCK_Vision
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                Application.ThreadException += new ThreadExceptionEventHandler(Program.OnAppException);
                Application.SetCompatibleTextRenderingDefault(false);
                Application.EnableVisualStyles();
                bool canCreateNew;
                string mutexName = System.Reflection.Assembly.GetEntryAssembly().FullName;
                using (Mutex m = new Mutex(false, mutexName, out canCreateNew))
                {
                    if (!canCreateNew)
                    {
                        MessageBox.Show(null, "有一个和本程序相同的应用程序已经在运行，请不要同时运行多个本程序。\n\n这个程序即将退出。", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Environment.Exit(1);
                    }
                    else
                    {
                        Log.WriteLog("打开应用程序！");
                       // Splasher.Show();
                        FormMainFrame f = new FormMainFrame();
                        Thread.Sleep(100);
                       // Splasher.Status = "Initializing...";
                        f.Init();
                        Splasher.Close();
                        Application.Run(f);
                    }
                }
            }
            catch (Exception ex)
            {
                OnAppException(null, new ThreadExceptionEventArgs(ex));
            }
            finally
            {
                Log.WriteLog("关闭应用程序！");
            }
        }

        static void OnAppException(object sender, ThreadExceptionEventArgs e)
        {
            Exception ex = e.Exception;
            MessageBox.Show("应用程序出现错误，即将退出，错误信息为 " + ex.Message);
            Log.WriteLog ("应用程序出现错误，即将退出，错误信息为"+ex.Message );
            Environment.Exit(1);
        }
    }
}
