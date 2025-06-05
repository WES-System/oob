
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DCCK_Vision;
using System.Threading;
using System.Collections;
using System.IO;
using Cognex.VisionPro;
using Cognex.VisionPro.ToolBlock;
using Cognex.VisionPro.ImageProcessing;
using System.IO.Ports;
using System.Diagnostics;
using Cognex.VisionPro.Exceptions;
using dcck_2013;
using System.Net.Sockets;
using System.Net;
using DCCK_Vision.SF_WebServiceReference;
using Cognex.VisionPro.ImageFile;

namespace DCCK_Vision
{
    public partial class FormMainFrame : Form
    {
        #region field

        DataSet sndata;
        bool boxflag = false;
        bool[] label = new bool[50];
        bool[] plabel = new bool[50];
        bool[] picture = new bool[50];
        bool[] comprintlabel = new bool[50];//2023/08/28新加
        bool toplabel = true;//2024/12/2新加
        bool labelflag = true;
        bool pictureflag = true;
        bool comprintlabelflag = true;//2023/08/28新加

        private bool _initialized = false;
        private FormChildToolBlockEdit _frmToolblock;
        private FormCamera _frmcamera;
        private FrmDisplay _frmDisplay;
        private FormChildSetting _frmSetting;

        private IniFile _ini;
        private string _caption = string.Empty;
        private bool _isRegistered = false;

     

        #endregion
        int vppcount = 0;

        private object obj = new object();


        int displaycount = 0;


        string sn = string.Empty;

        string[] ReceivedData = new string[20];


        //SFCS
        private WebServiceSoapClient m_sfClient = new WebServiceSoapClient();
        //public WebServiceSoapClient m_sfClient = new WebServiceSoapClient();
        public IniFile _iniTemplate;


        private Thread Communicationth2;

        private Thread m_barcodeThread;

    


    
        Queue<string>[] myinfoqueue = new Queue<string>[10];


        public double TotalCount = 0;
        public double FailCount = 0;
        public double OKCount = 0;
        public double ByPassCount = 0;
        public double OOBCount = 0;
        public double NoTemplateCount = 0;
        bool TotalFlag = true;
        private Socket m_barcodeSocket;
        private Queue<string> m_readBarcodeQueue = new Queue<string>();
        private Queue SNQueue = new Queue();
        private Queue<DataSet> mydata = new Queue<DataSet>();
        private StringBuilder _tcpMotionReceived;
        public AsynchronousSocketListener _tcpMotionServer;
        string SNShoudong = "";

        #region 2024.12.14
        private SocketTcp socket;
        #endregion


        #region Property

        public IniFile Ini
        {
            get { return _ini; }
        }
        public IniFile IniTemplate
        {
            get { return _iniTemplate; }
            // set { _ini = value; }
        }
        public string Caption
        {
            get { return _caption; }
        }

        internal bool IsRegistered
        {
            get { return _isRegistered; }
            set { _isRegistered = value; }
        }

        public struct VProParam_One
        {
            public CogToolBlock tooBlock;
            public string cameraindex;
            public int positionindex;
            public CogImage8Grey myimage;
            public string InputStr;
            public Cognex.VisionPro.CogRecordDisplay display;

            public int i;
            public string tbname;

        }

        private VProParam_One[] vproParam_one = new VProParam_One[100];

        #endregion


        public FormMainFrame()
        {
            InitializeComponent();
        }

        public void Init()
        {
            if (_initialized == false)
            {

                _frmToolblock = new FormChildToolBlockEdit();

                _ini = new IniFile("Common", Globals.AppNameDir + "settings.ini");
                IniGlobalsVariable();
                _frmDisplay = new FrmDisplay(this);
                double percent = 0;
                if (TotalCount != 0)
                {
                    percent = 100 - FailCount / TotalCount * 100;
                }
                else
                {
                    percent = 0;
                }

                _frmDisplay.ResultDisplay(Color.Green, TotalCount.ToString(), 1);
                _frmDisplay.ResultDisplay(Color.Green, OKCount.ToString(), 2);
                _frmDisplay.ResultDisplay(Color.Green, FailCount.ToString(), 3);
                _frmDisplay.ResultDisplay(Color.Green, percent.ToString("0.0") + "%", 4);
                _frmDisplay.ResultDisplay(Color.Green, ByPassCount.ToString(), 5);
                _frmDisplay.ResultDisplay(Color.Green, OOBCount.ToString(), 6);
                _frmDisplay.ResultDisplay(Color.Green, NoTemplateCount.ToString(), 7);
                _caption = "XMS Vision                             Ver. " +
                            System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString() + "  产品型号：" + "WistronBoxInspectVision" + "  " +
                            System.IO.File.GetLastWriteTime(this.GetType().Assembly.Location).ToString();

                ShowLogin();
                Splasher.Show();
                Splasher.Status = string.Format("初始化主界面");
                Splasher.StatusBar = 10;
                Thread.Sleep(10);
                // _iniTemplate = new IniFile("Template", System.Windows.Forms.Application.StartupPath + "\\" + "Parameter" + "\\" + Globals.ProInfor.chanplx + "\\" + "Parameter.ini");

                _frmSetting = new FormChildSetting(this, _ini, null);

                Splasher.Status = string.Format("初始化配置setting");
                Splasher.StatusBar = 15;
                Thread.Sleep(10);
                #region 初始化相机
                for (int i = 0; i < 4; i++)
                {
                    Splasher.Status = string.Format("准备加载Camera{0}.vpp", i + 1);
                    string path = Globals.AppNameDir + "Camera\\" + string.Format("Camera{0}.vpp", i + 1);
                    if (File.Exists(path))
                    {
                        try
                        {
                            Globals.Cameras[i].path = path;
                            Globals.Cameras[i].tool = CogSerializer.LoadObjectFromFile(path) as CogAcqFifoTool;
                            Splasher.Status = string.Format("加载相机配置Camera{0}.vpp", i + 1);
                            Splasher.StatusBar = 15 + (int)Math.Round(i * 8.0, 0);
                            Thread.Sleep(10);

                        }
                        catch (Exception ex)
                        {
                            Log.WriteLog(string.Format("产品文件配置{0}已存在，但无法成功加载，程序将会退出运行", i + 1) + ex.Message);
                            MessageBox.Show(string.Format("产品文件配置{0}已存在，但无法成功加载，程序将会退出运行", i + 1), "Error", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                            Environment.Exit(1);

                        }
                    }
                    else
                    {
                        Log.WriteLog(string.Format("产品文件配置{0}不存在，无法加载，程序将会退出运行", i + 1));
                        MessageBox.Show(string.Format("产品文件配置{0}不存在，无法加载，程序将会退出运行", i + 1), "Error", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        Environment.Exit(1);
                    }
                }
                #endregion
           


                _frmDisplay.OKNGImageShow(true, Globals.WaitImagePath);
                Splasher.Status = string.Format("初始化产品");
                Splasher.StatusBar = 95;
                Thread.Sleep(10);
                Splasher.StatusBar = 100;
                _initialized = true;
            }

        }
        private void IniGlobalsVariable()
        {
            Globals._displaycount.Column = _ini.Config.Column;
            Globals._displaycount.Row = _ini.Config.Row;
            Globals.BoxFileName = Application.StartupPath + "\\Products\\Box\\";
            Globals.LabelFileName = Application.StartupPath + "\\Products\\LABEL\\";
            Globals.PLabelFileName = Application.StartupPath + "\\Products\\PrintLabel\\";
            Globals.SmailImagePath = Application.StartupPath + "\\smail.png";
            Globals.CryImagePath = Application.StartupPath + "\\cry.png";
            Globals.WaitImagePath = Application.StartupPath + "\\wait.png";
            Globals.IsTemplate = true;
            for (int i = 0; i < 10; i++)
            {
             
                myinfoqueue[i] = new Queue<string>();
         
            }
            TotalCount = Convert.ToDouble(_ini.Config.TotalCount);
            OKCount = Convert.ToDouble(_ini.Config.OKCount);
            FailCount = Convert.ToDouble(_ini.Config.FailCount);
            ByPassCount = Convert.ToDouble(_ini.Config.ByPassCount);
            OOBCount = Convert.ToDouble(_ini.Config.OOBCount);
            NoTemplateCount = Convert.ToDouble(_ini.Config.NoTemplateCount);
        }
        private void FormMainFrame_Load(object sender, EventArgs e)
        {
            Init();
            WriteLog(Color.Green, "初始化完成");


            this.Text = _caption + "         registered";

            try
            {
                Globals.time = int.Parse(_ini.Config.time);
            }
            catch (Exception ex)
            {
                Globals.time = 0;
                WriteLog(Color.Green, ex.Message + "延时时间初始化失败");
            }
            
        }

        private void ShowLogin()
        {
            try
            {

                FormLogin frm = new FormLogin();
                if (DialogResult.OK == frm.ShowDialog())
                {
                    Globals.LoginLevel level = Globals.Login;
                    //this.Text = this.Text + "   " + Globals.Login.ToString();
                    this.tsbComboPrivilege.SelectedIndex = (int)level;
                    UpdateUI();
                 
                }
                else
                {
                    Environment.Exit(1);
                }
            }
            catch (Exception ex)
            {
                Log.WriteLog("登录出现错误：" + ex.Message);

            }
        }

        private void UpdateUI()
        {
            ShowView();
            ShowMainFrame();
        }
        private void ShowProinfor()
        {
           


        }
        //已登录后显示view
        private void ShowView()
        {
            _frmDisplay.MdiParent = this;
            _frmDisplay.Dock = DockStyle.Fill;
            _frmDisplay.Show();
        }

        public void ShowMainFrame()
        {
            if (Globals.Login == Globals.LoginLevel.Administrator)
            {
                this.tsbMain.Enabled = true;

                this.tsbOpenVpp.Enabled = true;
             
                this.tsbSetting.Enabled = true;
               
            }
            else
            {
                this.tsbMain.Enabled = true;

                this.tsbOpenVpp.Enabled = false;
                this.tsbSetting.Enabled = false;
             
            }
            for (int i = 0; i < tsbOpenVpp.DropDownItems.Count; i++)
            {
                if (i < 4)
                    tsbOpenVpp.DropDownItems[i].Visible = true;
                else
                    tsbOpenVpp.DropDownItems[i].Visible = false;
            }
         
            this.tsbComboPrivilege.Enabled = true;
            this.tsbOnline.Enabled = true;

        }
        public void DisableMenu()
        {
            this.tsbMain.Enabled = false;

            this.tsbOpenVpp.Enabled = false;
            this.tsbSetting.Enabled = false;
           


            this.tsbComboPrivilege.Enabled = false;
            this.tsbOnline.Enabled = false;
        }

        #region 窗体菜单
        # region 退出菜单
        private void tsbExit_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        # endregion
        # region 登录者选择菜单
        private void tsbComboPrivilege_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((this.tsbComboPrivilege.SelectedIndex == 1) && (Globals.Login != Globals.LoginLevel.Administrator))
            {//选择了管理员，且当前不是管理员权限
                using (FormCheckPW frm = new FormCheckPW())
                {
                    if (DialogResult.OK == frm.ShowDialog())
                    {
                        ShowMainFrame();
                        ShowView();
                    }
                }

            }
            else if ((this.tsbComboPrivilege.SelectedIndex == 1) && (Globals.Login == Globals.LoginLevel.Administrator))
            {//选择了管理员，且当前已是管理员权限

            }
            else
            {
                Globals.Login = Globals.LoginLevel.Operator;
                ShowMainFrame();
                _frmDisplay.Activate();
            }
        }
        # endregion
        # region 设定菜单
        private void tsbSetting_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (!ExistsMdiChildrenInstance(_frmSetting.Name))
            {
                //MessageBox.Show("无设置界面 实例");
                this._frmSetting.LoadForm();
                this._frmSetting.MdiParent = this;
                this._frmSetting.Dock = DockStyle.Fill;
                this._frmSetting.Show();
            }
            else
            {
                this._frmSetting.LoadForm();
                _frmSetting.Activate();
            }
            Cursor.Current = Cursors.Arrow;
        }
        # endregion
        # region 主界面菜单
        private void tsbMain_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                if (this.ActiveMdiChild == _frmDisplay)
                {
                    Cursor.Current = Cursors.Arrow;
                    return;
                }
                if (_frmToolblock != null)
                {
                    if (ExistsMdiChildrenInstance(_frmToolblock.Name))
                    {
                        _frmToolblock.Close();
                        _frmToolblock.Dispose();
                    }
                }

                if (!ExistsMdiChildrenInstance(_frmDisplay.Name))
                {
                    this._frmDisplay.MdiParent = this;
                    this._frmDisplay.Dock = DockStyle.Fill;
                    this._frmDisplay.Show();
                }
                else
                {
                    ShowView();
                    this._frmDisplay.Activate();
                }
                Cursor.Current = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                Log.WriteLog("点击主界面菜单出现错误：" + ex.Message);

            }
        }
        # endregion
        # region 帮助菜单
        private void menuHelpVpro_Click(object sender, EventArgs e)
        {
            //System.Diagnostics.Process.Start(Environment.GetEnvironmentVariable("VPRO_ROOT") + @"\Doc\en\VisionPro.Documentation.chm");
            //System.Diagnostics.Process.Start(Globals.AppNameDir + "使用说明书.pdf");
        }
        private void 联系我们ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //using (FormContact frm = new FormContact())
            //{
            //    frm.ShowDialog();
            //}
        }

        private void menuHelpAbout_Click(object sender, EventArgs e)
        {
            //using (FormAbout frm = new FormAbout())
            //{
            //    frm.ShowDialog();
            //}
        }
        # endregion
        # region 联接菜单
        private void tsbOnline_CheckedChanged(object sender, EventArgs e)
        {

            if (tsbOnline.Checked)
            {

                tsbMain_Click(null, null);

                if (_tcpMotionServer == null)
                {
                    _tcpMotionServer = new AsynchronousSocketListener(this._ini.Ethernet.MotionIP, int.Parse(this._ini.Ethernet.MotionPort));
                    _tcpMotionServer.DataReceived += new EventHandler<ReceivedInfoEventArgs>(_tcpMotionServer_DataReceived);
                }
                if (_tcpMotionReceived == null)
                {
                    _tcpMotionReceived = new StringBuilder();
                }

                _tcpMotionServer.ServerOn();
                Thread.Sleep(500);
                if (!(CheckServerOn(_tcpMotionServer)))
                {
                    this.tsb9001.BackColor = Color.Red;
                    WriteLog(Color.Red, "与Motion连接失败");
                    tsbOnline.Checked = false;
                    return;
                }
                else
                {
                    this.tsb9001.BackColor = Color.Green;
                    WriteLog(Color.Green, "与Motion连接成功");
                }
       
                if (!InitBarcodeSoceket(this._ini.Ethernet.OPIP, int.Parse(this._ini.Ethernet.OPPort)))
                {
                    this.tsb1024.BackColor = Color.Red;
                    WriteLog(Color.Red, "与OP连接失败");
                    tsbOnline.Checked = false;
                    return;
                }
                else
                {
                    this.tsb1024.BackColor = Color.Green;
                    WriteLog(Color.Green, "与OP连接成功");
                }
                try
                {
                    socket = new SocketTcp(SocketTcp.ServerOrClient.Client, this._ini.Ethernet.IP, int.Parse(this._ini.Ethernet.Port));
                    socket.ConnectedEvent += RobotSocket_Auto_ConnectedEvent;
                }
                catch (Exception ex)
                {
                    WriteLog(Color.Red, ex.Message);
                }
                try
                {
                    m_sfClient.GetDynamicData("LABCMP", "USN", "");
                }
                catch (Exception SFCe)
                {
                    WriteLog(Color.Red, "与SFC连接失败");

                }
                Globals.IsOnLine = true;
                this.tsonline.BackColor = Color.Green;
            }
            else
            {
                Globals.IsOnLine = false;
                ShowMainFrame();
                Communicationth2 = new Thread(StopClient);
                Communicationth2.IsBackground = true;
                Communicationth2.Start();
            }
        }
        #region TCP事件
        private void RobotSocket_Auto_ConnectedEvent(object sender, SocketTcp.ConnectedEventArgs e)
        {
            if (e.Connected)
            {
                WriteLog(Color.Green, "与码垛连接成功");
            }
            else
            {
                WriteLog(Color.Green, "与码垛连接失败");
            }
        }
        private bool InitBarcodeSoceket(string ip, int port)
        {
            bool flag = false;
            try
            {
                m_barcodeSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                IPEndPoint localEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);
                m_barcodeSocket.Bind(localEndPoint);
                m_barcodeSocket.Listen(100);
                m_barcodeThread = new Thread(ReceiveBarcodeSocketData);
                m_barcodeThread.IsBackground = true;
                m_barcodeThread.Start();
                flag = true;
            }
            catch (Exception ex)
            {
                WriteLog(Color.Red, "与OP连接失败:" + ex.Message);
            }
            return flag;
        }
        



        private void ReceiveBarcodeSocketData()
        {
            try
            {
                while (true)
                {
                    byte[] buffers = new byte[1024];
                    Socket soc = m_barcodeSocket.Accept();
                    soc.Receive(buffers);
                    Globals.ReadBarcode = Encoding.Default.GetString(buffers).Replace("\0", "");
         
                    if (!m_readBarcodeQueue.Contains(Globals.ReadBarcode))
                    {
                        m_readBarcodeQueue.Enqueue(Globals.ReadBarcode);
                        //SNQueue.Enqueue(Globals.ReadBarcode);
                        WriteLog(Color.Green, "条码入队列：" + Globals.ReadBarcode);
                        //Thread.Sleep(Convert.ToInt32(_ini.Config.time));
                        Thread.Sleep(Globals.time);
                        WriteLog(Color.Green, Globals.time.ToString()+ " dataset查询开始:" + Globals.ReadBarcode);
                        mydata.Enqueue(m_sfClient.GetDynamicData("LABCMP_TEST", "USN", Globals.ReadBarcode));
                        WriteLog(Color.Green, "dataset入队列：" + Globals.ReadBarcode);

                        WriteLog(Color.Green, "条码队列数量：" + m_readBarcodeQueue.Count.ToString());
                        
                        //20221018条码缓存显示
                        _frmDisplay.LabelDisplay(Color.Green, "", 16);
                        //WriteLog(Color.Green, "清空：");
                        //string[] df = m_readBarcodeQueue.ToArray();
                        //WriteLog(Color.Green, "条码队列数量：" + df.Length.ToString());
                       
                        //for (int i = 0; i < df.Length; i++)
                        //{
                        //    _frmDisplay.LabelDisplay(Color.Green, df[i].ToString(), 15);
                        //    //WriteLog(Color.Green, "连接SFC结束");
                        //}
                        if (m_readBarcodeQueue.Count > 0)
                        {
                            foreach (var item in m_readBarcodeQueue)
                            {
                                _frmDisplay.LabelDisplay(Color.Green, item, 15);
                            }
                        }

                    }
                    else
                    {
                        WriteLog(Color.Green, "条码重复：" + Globals.ReadBarcode);

                    }

                    Thread.Sleep(10);
                }
            }
            catch (Exception ex)
            {
                WriteLog(Color.Green, "OPSocket接收信息失败：" + ex.Message);

            }

        }
        void _tcpMotionServer_DataReceived(object sender, ReceivedInfoEventArgs e)
        {
            try
            {

                _tcpMotionReceived.Append(e.Data);
                string received = _tcpMotionReceived.ToString();
                ReceivedData = received.Replace("\r\n", "").Split(";".ToCharArray(), 10);
                _tcpMotionReceived.Remove(0, _tcpMotionReceived.Length);
                if (received.Contains("p_inspect"))
                {
                    //接收拍照信号：p_inspect;tbindex;pointindex;info
                    WriteLog(Color.Green, "获取Motion信号:" + received);
                    if (ReceivedData[1] == "0")
                    {
                        Thread.Sleep(50);
                    }
                    else
                    {
                        Thread.Sleep(50);
                    }
                    Object obj = new object();
                    obj = Convert.ToInt16(ReceivedData[1]);
                    myinfoqueue[Convert.ToInt16(ReceivedData[1])].Enqueue(ReceivedData[2]);
                    Thread camera = new Thread(AcquireImage);
                    camera.IsBackground = true;
                    camera.Start(obj);
                    _tcpMotionReceived.Remove(0, _tcpMotionReceived.Length);
                }
                if (received.Contains("p_readystart"))
                {
                    _frmDisplay.OKNGImageShow(true, Globals.WaitImagePath);
                    _frmDisplay.ClearRegionlabel();
                    for (int i = 0; i < 12; i++)
                    {
                        _frmDisplay.ImageShow(i, null, null);
                        _frmDisplay.LabelDisplay(Color.Green, "", i);
                    }

                    TotalFlag = true;
                    _frmDisplay.ClearMesage(Color.Green, "");
                    _frmDisplay.ListViewClear();
                    TotalCount += 1;
                    WriteLog(Color.Green, "********视觉拍摄开始********");
                    WriteLog(Color.Green, "获取Motion信号:" + received);
                    Thread snt = new Thread(ASN);
                    snt.IsBackground = true;
                    snt.Start();
                }
                if (received.Contains("p_result"))
                {
                    WriteLog(Color.Green, "获取Motion信号:" + received);
                    VPPResult();

                }
                if (received.Contains("Vision_Reset"))
                {
                    m_readBarcodeQueue.Enqueue("1S20L90022MZR90QD0P1");
                    if (_tcpMotionServer.client != null)
                    {

                        _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + Globals.TemplateNmae + "\r\n");
                    }

                    m_readBarcodeQueue.Clear();
                    mydata.Clear();
                    _frmDisplay.ClearMesage(Color.Green, "");
                    WriteLog(Color.Green, "获取Motion信号清除条码:" + received);
                }
                //}
                _tcpMotionReceived.Remove(0, _tcpMotionReceived.Length);
            }
            catch (Exception tcpe)
            {
                WriteLog(Color.Green, tcpe.Message);
                //MessageBox.Show(tcpe.Message);
            }
        }
        #endregion
        # endregion
        #endregion
        #region 条码解析
        private void ASN()
        {
            try
            {
                sn = "";
                if (_ini.Config.ByPass != "1")
                {
                    if (mydata.Count > 0)
                    {

                        //sn = m_readBarcodeQueue.Dequeue();
                        sn = m_readBarcodeQueue.Peek();
                        sndata = mydata.Dequeue();
                        WriteLog(Color.Green, "dataset出队列：" + sn);

                        


                        #region 显示SFC读取内容
                        for (int i = 0; i < sndata.Tables[0].Rows.Count; i++)
                        {
                            _frmDisplay.ListViewShowsfc(sn, sndata.Tables[0].Rows[i][1].ToString(), sndata.Tables[0].Rows[i][2].ToString());
                        }

                        #endregion
                        WriteLog(Color.Green, "连接SFCS结束");
                        AnalysisSn(sndata, sn);
                    }
                    else
                    {
                        Globals.IsTemplate = false;
                        ByPassCount += 1;
                        _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + sn + ";" + "bypass" + ";" + Globals.TemplateNmae );
                        WriteLog(Color.Red, "没有解析出条码ByPass中");
                        WriteLog(Color.Red, "发送信号:" + "p_readystart" + ";" + sn + ";" + "bypass" + ";" + Globals.TemplateNmae + "\r\n");

                    }
                }
                else
                {
                    ByPassCount += 1;
                    _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + sn + ";" + "bypass" + ";" + Globals.TemplateNmae );

                    m_readBarcodeQueue.Clear();//2022/07/13新加清空队列
                    mydata.Clear();//2022/07/13新加清空队列
                    _frmDisplay.ClearMesage(Color.Green, "");//2022/07/13新加清空队列

                    WriteLog(Color.Red, "ByPass");
                    WriteLog(Color.Red, "ByPass");

                }
            }
            catch (Exception asne)
            {
                WriteLog(Color.Red, "解析条码出现错误：" + asne.Message);

            }
        }

        #endregion

        #region 保存图像
        private void SaveImage(Cognex.VisionPro.CogImage8Grey display, string path, string name, string templatename, string sn, int i)
        {
            try
            {
                Random random = new Random();
                if (!System.IO.Directory.Exists(path))
                {
                    System.IO.Directory.CreateDirectory(path);
                }
                if (!System.IO.Directory.Exists(path + templatename + "\\"))
                {
                    System.IO.Directory.CreateDirectory(path + templatename + "\\");
                }
                if (!System.IO.Directory.Exists(path + templatename + "\\" + name + "\\"))
                {
                    System.IO.Directory.CreateDirectory(path + templatename + "\\" + name + "\\");
                }
                string filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                Bitmap bmp = display.ToBitmap();
               // Globals.path_All = "D:\\保存图片\\" + filename;
                bmp.Save(path + templatename + "\\" + name + "\\" + filename, System.Drawing.Imaging.ImageFormat.Jpeg);


            }
            catch
            {

            }
        }
        private void NewSaveSourceImage(ICogImage image,string fullName)
        {

            using (CogImageFileTool imagefile = new CogImageFileTool())
            {
                imagefile.InputImage = image;
                imagefile.Operator.Open(fullName, CogImageFileModeConstants.Write);
                (imagefile.Operator.Provider as CogImageFileJPEG).Quality = 50;
                imagefile.Run();
                imagefile.Operator.Close();
            }
        }
        private void NewSaveRecordImage(CogRecordDisplay record, string path,string name, string templatename, string sn, int i)
        {
            Random random = new Random();
            if (!System.IO.Directory.Exists(path))
            {
                System.IO.Directory.CreateDirectory(path);
            }
            if (!System.IO.Directory.Exists(path + templatename + "\\"))
            {
                System.IO.Directory.CreateDirectory(path + templatename + "\\");
            }
            if (!System.IO.Directory.Exists(path + templatename + "\\" + name + "\\"))
            {
                System.IO.Directory.CreateDirectory(path + templatename + "\\" + name + "\\");
            }

            string filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
            Bitmap image = record.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;
            string fullName = path + templatename + "\\" + name + "\\" + filename;
            image.Save(fullName);
        }
        #endregion

        #region 相机取图线程
        private void AcquireImage(object ob)
        {
            int i =  Convert.ToInt16(ob.ToString());


            try
            {
                ICogImage image;
                image = Globals.Cameras[i].tool.OutputImage;
                Thread.Sleep(500);
                Globals.Cameras[i].tool.Run();
                image = Globals.Cameras[i].tool.OutputImage;

                string positionindex = "";
                lock (obj)
                {
                    positionindex = myinfoqueue[i].Dequeue();
                }
                if (!pictureflag)
                {
                    if (i == 0)
                    {
                        SaveImage((CogImage8Grey)image, _ini.Config.ImagePathTuBiao + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", i.ToString() + positionindex, "TUBIAO", sn, i);
                    }
                }
                if (Globals.sfcinfo.SignalInfo == "MuBan")
                {
                    if (1 == i)
                    {
                        string path = Application.StartupPath + "\\TemplateImage\\" + Globals.sfcinfo.BoxInfo + "_" + Globals.template + "_" + i.ToString() + "_0.Jpg";
                        NewSaveSourceImage((CogImage8Grey)image, path);
                        WriteLog(Color.Green,"获取图像成功:"+ path + "\r\n");
                    }
                    if (2 == i)
                    {
                        string path = Application.StartupPath + "\\TemplateImage\\" + Globals.sfcinfo.BoxInfo + "_" + Globals.template + "_" + i.ToString() + "_0.Jpg";
                        NewSaveSourceImage((CogImage8Grey)image, path);
                        WriteLog(Color.Green, "获取图像成功:" + path + "\r\n");
                    }
                    if (3 == i)
                    {
                        string path = Application.StartupPath + "\\TemplateImage\\" + Globals.sfcinfo.BoxInfo + "_" + Globals.template + "_" + i.ToString() + "_0.Jpg";
                        NewSaveSourceImage((CogImage8Grey)image, path);
                        WriteLog(Color.Green, "获取图像成功:" + path + "\r\n");
                    }
                    //NewSaveSourceImage((CogImage8Grey)image,);
                }
                #region 判断目前的相机拍照点位哪些检测项有

                for (int index = 0; index < vppcount; index++)
                {
                    if (Globals.Tool[index].cameranumber == i.ToString())
                    {
                        if (Globals.Tool[index].pointindex == positionindex)
                        {

                            vproParam_one[index].cameraindex = i.ToString();
                            vproParam_one[index].myimage = (CogImage8Grey)image;
                            vproParam_one[index].tooBlock = Globals.Tool[index].tool;

                            vproParam_one[index].InputStr = Globals.Tool[index].result;
                            vproParam_one[index].i = index;
                            vproParam_one[index].tbname = Globals.Tool[index].tbname;
                            vproParam_one[index].positionindex = Convert.ToInt16(positionindex);

                            // _frmDisplay.ImageShow(index, image, null);
                            WriteLog(Color.Green, vproParam_one[index].tbname+" "+ i.ToString() +" "+ positionindex.ToString()+" " + index.ToString() + ":" + "获取图像成功" + "\r\n");
                        }
                    }

                }
                #endregion

                _tcpMotionServer.Send(_tcpMotionServer.client, "p_inspect" + ";" + i.ToString() + ";" + "ok");
                WriteLog(Color.Green, "发送信号:" + "p_inspect" + ";" + i.ToString() + ";" + "ok" + "\r\n");

            }
            catch (Exception acqe)
            {
                _tcpMotionServer.Send(_tcpMotionServer.client, "p_inspect" + ";" + i.ToString() + ";" + "ok" );
                WriteLog(Color.Green, "发送信号:" + "p_inspect" + ";" + i.ToString() + ";" + "ok" + "\r\n");

                // MessageBox.Show(acqe.Message);
            }
        }
        #endregion
        #region vpp结果处理
        private void VPPResult()
        {
      
            int count = 0;
            bool laststag = true;
            string SN1 = m_readBarcodeQueue.Peek();
            if (Globals.sfcinfo.SignalInfo == "NG")
            {
                laststag = true;
                Globals.sfcinfo.SignalInfo = "OK";
            }
            if (_ini.Config.ByPass == "0")
            {
                if (Globals.IsTemplate & pictureflag)
                {
                    if (laststag)
                    {
                        if (Globals.sfcinfo.SignalInfo == "OK")
                        {
                            count = Globals.LabelInfo.Length - 1 + Globals.PLabelName.Length;
                        }
                        else
                        {
                            count = Globals.LabelInfo.Length - 1 + Globals.PLabelName.Length - 1;
                        }

                        WriteLog(Color.Green, "VPP开始处理");
                        int recordcount = 0;
                        int recordindex = 0;
                        for (int i = 0; i < vppcount; i++)
                        {
                            InspectVPP(vproParam_one, i, recordindex,out recordcount);
                            recordindex = recordcount;
                        }
                        WriteLog(Color.Green, "VPP处理结束");

                        if (_ini.Config.okflag == "1")
                        {
                            TotalFlag = true;
                        }

                        if (TotalFlag)
                        {
                            //imagepath = Application .StartupPath +"\\smail.png";
                            _frmDisplay.OKNGImageShow(true, Globals.SmailImagePath);
                         
                            OKCount += 1;
                            WriteLog(Color.Green, "测试信号1:" + Globals.sfcinfo.SignalInfo);
                            switch (Globals.sfcinfo.SignalInfo)
                            {
                                
                                case "OOB":
                                    _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;oob;info;"+ SN1);
                                    WriteLog(Color.Green, "发送信号:" + "p_result;oob;info;" + SN1 + "\r\n");

                                    break;
                                case "QE":
                                    _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;qe;info;" + SN1);
                                    WriteLog(Color.Green, "发送信号:" + "p_result;qe;info;" + SN1 + "\r\n");

                                    break;
                                case "OK":
                                    #region 过站
                                    string nRet = Globals.webServer.CheckRoute(SN1, "EC");
                                    WriteLog(Color.Green, "检测流程:" + SN1 + "\r\n");
                                    if (nRet == "OK")
                                    {
                                        string[] data = new string[1];
                                        //nRet = Globals.webServer.Complete(SN1, _ini.Config.Line/*"D"*/, "EC", "AUTO", "1", true, data);
                                        nRet = Globals.webServer.Complete(SN1, "OOB", "EC", "AUTO", "1", true, data);
                                        WriteLog(Color.Green, "过站:" + SN1 + "\r\n");
                                        if (nRet == "OK")
                                        {
                                            _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ok;info;" + SN1);
                                            WriteLog(Color.Green, "发送信号:" + "p_result;ok;info;" + SN1 + "\r\n");
                                            socket.SendData(sn + "-OK");
                                        }
                                        else
                                        {
                                            _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ng5;info;" + SN1 );
                                            OKCount = OKCount - 1; FailCount = FailCount + 1;
                                            WriteLog(Color.Green, "发送信号过站失败:" + "p_result;ng5;info;" + SN1 +nRet+ "\r\n");
                                            socket.SendData(sn + "-NG");
                                        }
                                    }
                                    else
                                    {
                                        _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ng5;info;" + SN1);
                                        OKCount = OKCount - 1; FailCount = FailCount + 1;
                                        WriteLog(Color.Green, "发送信号过站失败:" + "p_result;ng5;info;" + SN1 + nRet + "\r\n");
                                        socket.SendData(sn + "-NG");
                                    }
                                    #endregion


                                    //_tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ok;info;" + SN1 + "\r\n");
                                    //WriteLog(Color.Green, "发送信号:" + "p_result;ok;info;" + SN1 + "\r\n");

                                    break;
                                case "NG":


                                    break;
                                case "MuBan":
                                    _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ng2;info;" + SN1);
                                    OKCount = OKCount - 1;FailCount = FailCount + 1;
                                    WriteLog(Color.Green, "发送信号没有模板:" + "p_result;ng2;info;" + SN1 + "\r\n");
                                    socket.SendData(sn + "-NG");
                                    break;

                            }

                        }
                        else
                        {
                            //机台检测ＮＧ
                            //imagepath = Application.StartupPath + "\\cry.png";
                            _frmDisplay.OKNGImageShow(true, Globals.CryImagePath);
                           
                            FailCount += 1;
                            _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ng2;info;" + SN1);
                            WriteLog(Color.Green, "发送信号:" + "p_result;ng2;info;" + SN1 + "\r\n");
                            socket.SendData(sn + "-NG");
                        }

                    }
                    else
                    {
                        #region 过站
                        string nRet = Globals.webServer.CheckRoute(SN1, "EC");
                        WriteLog(Color.Green, "检测流程:" + SN1 + "\r\n");
                        if (nRet == "OK")
                        {
                            string[] data = new string[1];
                            //nRet = Globals.webServer.Complete(SN1, _ini.Config.Line/*"D"*/, "EC", "AUTO", "1", true, data);
                            nRet = Globals.webServer.Complete(SN1, "OOB", "EC", "AUTO", "1", true, data);
                            WriteLog(Color.Green, "过站:"+ SN1 + "\r\n");
                            if (nRet == "OK")
                            {
                                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ok;info;" + SN1 );
                                WriteLog(Color.Green, "发送信号:" + "p_result;ok;info;" + SN1 + "\r\n");
                                socket.SendData(sn + "-OK");
                            }
                            else
                            {
                                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ng5;info;" + SN1 );
                                OKCount = OKCount - 1; FailCount = FailCount + 1;
                                WriteLog(Color.Green, "发送信号过站失败:" + "p_result;ng5;info;" + SN1 + nRet + "\r\n");
                                socket.SendData(sn + "-NG");
                            }
                        }
                        else
                        {
                            _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ng5;info;" + SN1 );
                            OKCount = OKCount - 1; FailCount = FailCount + 1;
                            WriteLog(Color.Green, "发送信号过站失败:" + "p_result;ng5;info;" + SN1 + nRet + "\r\n");
                            socket.SendData(sn + "-NG");
                        }
                        #endregion
                        ////前站ＮＧ
                        //_frmDisplay.OKNGImageShow(true, Globals.CryImagePath);
             
                        //// FailCount += 1;
                        //_tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ng5;info;" + SN1 + "\r\n");
                        //WriteLog(Color.Green, "发送信号:" + "p_result;ng5;info;" + SN1 + "\r\n");

                    }
                }
                else
                {
                    Globals.IsTemplate = true;
                    if (_ini.Config.okflag == "1")
                    {
                        _frmDisplay.OKNGImageShow(true, Globals.SmailImagePath);
                      
                        OKCount += 1;
                        WriteLog(Color.Green, "测试信号2:" + Globals.sfcinfo.SignalInfo);
                        switch (Globals.sfcinfo.SignalInfo)
                        {
                            case "OOB":
                                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;oob;info;" + SN1 );
                                WriteLog(Color.Green, "发送信号:" + "p_result;oob;info;" + SN1 + "\r\n");
                                socket.SendData(sn + "-NG");
                                break;
                            case "QE":
                                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;qe;info;" + SN1 );
                                WriteLog(Color.Green, "发送信号:" + "p_result;qe;info;" + SN1 + "\r\n");
                                socket.SendData(sn + "-NG");
                                break;
                            case "OK":
                                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ok;info;" + SN1 );
                                WriteLog(Color.Green, "发送信号:" + "p_result;ok;info;" + SN1 + "\r\n");
                                socket.SendData(sn + "-OK");

                                break;
                            case "NG":
                                socket.SendData(sn + "-NG");

                                break;
                            case "MuBan":
                                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ng2;info;" + SN1 );
                                OKCount = OKCount - 1; FailCount = FailCount + 1;
                                WriteLog(Color.Green, "发送信号没有模板:" + "p_result;ng2;info;" + SN1 + "\r\n");
                                socket.SendData(sn + "-NG");
                                break;

                        }
                    }
                    else
                    {

                        if (_ini.Config.ismessagebox == "1")
                        {
                            MessageBox.Show("没有模板，请联系厂商！");
                        }
                        WriteLog(Color.Green, "测试信号3:" + Globals.sfcinfo.SignalInfo);
                        switch (Globals.sfcinfo.SignalInfo)
                        {
                            case "OOB":
                                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;oob;info;" + SN1 );
                                WriteLog(Color.Green, "发送信号:" + "p_result;oob;info;" + SN1 + "\r\n");
                                socket.SendData(sn + "-NG");
                                break;
                            case "QE":
                                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;qe;info;" + SN1 );
                                WriteLog(Color.Green, "发送信号:" + "p_result;qe;info;" + SN1 + "\r\n");
                                socket.SendData(sn + "-NG");
                                break;
                            case "OK":
                                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ok;info;" + SN1 );
                                WriteLog(Color.Green, "发送信号:" + "p_result;ok;info;" + SN1 + "\r\n");
                                socket.SendData(sn + "-OK");
                                break;
                            case "NG":
                                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ng5;info;" + SN1 );
                                WriteLog(Color.Green, "发送信号:" + "p_result;ng5;info;" + SN1 + "\r\n");
                                socket.SendData(sn + "-NG");
                                break;
                            case "MuBan":
                                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ng2;info;" + SN1 );
                                FailCount = FailCount + 1;
                                WriteLog(Color.Green, "发送信号没有模板:" + "p_result;ng2;info;" + SN1 + "\r\n");
                                socket.SendData(sn + "-NG");
                                break;

                        }
                        //_tcpMotionServer.Send(_tcpMotionServer.client, "p_result;ng;info" + "\r\n");
                        //WriteLog(Color.Green,  "没有模板，发送信号:" + "p_result;ng;info" + "\r\n");
                    }


                    //_tcpMotionServer.Send(_tcpMotionServer.client, "p_result;"+Globals.sfcinfo.SignalInfo.ToLower()+  ";info" + "\r\n");
                    //WriteLog(Color.Green, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff:") + "  " + "发送信号:" + "p_result;" + Globals.sfcinfo.SignalInfo.ToLower() + ";info" + "\r\n");

                }
            }
            else
            {

                _tcpMotionServer.Send(_tcpMotionServer.client, "p_result;" + Globals.sfcinfo.SignalInfo.ToLower() + ";info;" + SN1);
                WriteLog(Color.Green, "发送信号:" + "p_result;" + Globals.sfcinfo.SignalInfo.ToLower() + ";info;" + SN1 + "\r\n");

            }



            //20221018条码缓存显示
            string AD = m_readBarcodeQueue.Dequeue();
            WriteLog(Color.Green, "移除条码" + AD);
            for (int i = 0; i < vppcount; i++)
            {
                Globals.Tool[i].tool.Dispose();
            }
            GC.Collect();
            WriteLog(Color.Green, "********视觉拍摄结束********" + AD);
            _frmDisplay.LabelDisplay(Color.Green, "", 16);
            //WriteLog(Color.Green, "清空：");
            //string[] df = m_readBarcodeQueue.ToArray();
            //WriteLog(Color.Green, "条码队列数量：" + df.Length.ToString());

            //for (int i = 0; i < df.Length; i++)
            //{
            //    _frmDisplay.LabelDisplay(Color.Green, df[i].ToString(), 15);
            //    //WriteLog(Color.Green, "连接SFC结束");
            //}
            if (m_readBarcodeQueue.Count > 0)
            {
                foreach (var item in m_readBarcodeQueue)
                {
                    _frmDisplay.LabelDisplay(Color.Green, item, 15);
                }
            }
            try
            {

                double percent = 100 - (FailCount) / TotalCount * 100;
                _frmDisplay.ResultDisplay(Color.Green, TotalCount.ToString(), 1);
                _frmDisplay.ResultDisplay(Color.Green, OKCount.ToString(), 2);
                _frmDisplay.ResultDisplay(Color.Green, FailCount.ToString(), 3);
                _frmDisplay.ResultDisplay(Color.Green, percent.ToString("0.0") + "%", 4);
                _frmDisplay.ResultDisplay(Color.Green, ByPassCount.ToString(), 5);
                _frmDisplay.ResultDisplay(Color.Green, OOBCount.ToString(), 6);
                _frmDisplay.ResultDisplay(Color.Green, NoTemplateCount.ToString(), 7);
            }
            catch (Exception ex)
            {
                WriteLog(Color.Red, "良率显示失败：" + ex.Message);
            }
            //WriteLog(Color.Green, "********视觉拍摄结束********");

        }
        #endregion

        #region 相机VPP处理异步
        private void InspectVPP(VProParam_One[] VPP, int index)
        {
            try
            {
           
                WriteLog(Color.Green, VPP[index].tbname + "开始处理");
                VPP[index].tooBlock.Inputs["InputImage"].Value = VPP[index].myimage;
                VPP[index].tooBlock.Inputs["Str"].Value = VPP[index].InputStr;
                // VPP[index].tooBlock.Inputs["IsCheckDuoTie"].Value = VPP[index].IsCheckDuoTie;
                //WriteLog(Color.Green, VPP[index].tbname + "开始处理  diyici");
                VPP[index].tooBlock.Run();
                ICogRecord record;
                if (VPP[index].tooBlock.Outputs.Where(a=>a.Name == "Records").Count() > 0)
                {
                    for (int i = 0; i < ((Cognex.VisionPro.Implementation.CogRecords)(VPP[index].tooBlock.Outputs["Records"].Value)).Count; i++)
                    {
                        record = (ICogRecord)(((Cognex.VisionPro.Implementation.CogRecords)(VPP[index].tooBlock.Outputs["Records"].Value))[i]);
                        WriteLog(Color.Green, VPP[index].tbname + "显示结果："+i.ToString());
                        int num = vppcount + i - 1;
                        _frmDisplay.ImageShow(num, VPP[index].myimage, record);
                    }
                   
                }
                else
                {
                    record = VPP[index].tooBlock.CreateLastRunRecord().SubRecords[2];
                    _frmDisplay.ImageShow(index, VPP[index].myimage, record);
                }
                //注释
                //testFlag = (bool)VPP[index].tooBlock.Outputs["Flag"].Value;
                //WriteLog(Color.Green, VPP[index].tbname + "开始处理  dierci");
                //VPP[index].tooBlock.Run();
                //testFlag = (bool)VPP[index].tooBlock.Outputs["Flag"].Value;
                //param.tooBlock.Run();
                if (index > 11)
                {
                    index = 11;
                }
               
                bool flag = true;
                string result = "";
                flag = (bool)VPP[index].tooBlock.Outputs["Flag"].Value;
                TotalFlag = TotalFlag & flag;
                result = (string)VPP[index].tooBlock.Outputs["Str"].Value;
                #region 保存Log,保存结果，保存图片
                if (flag)
                {
                    WriteLog(Color.Green, VPP[index].tbname + ".vpp处理成功");
                    _frmDisplay.LabelDisplay(Color.Green, DateTime.Now.ToString("yyyyMMdd") + " " + VPP[index].tbname + ".vpp" + " OK", 13);
                    //_frmDisplay.LabelDisplay(Color.Green, "OK", index + 1);
                    _frmDisplay.LabelDisplay(Color.Green,VPP[index].tbname + ".vpp" + " OK", index + 1);
                    // _frmDisplay.SMessageShow(Color.Green, param.tbname + "检测OK:" + result);
                    if (_ini.Config.LogEnable == "1")
                    {
                        LogCSV.WriteLog(DateTime.Now.ToString("yyyyMMdd"), sn + "," + Globals.TemplateNmae + "," + VPP[index].tbname + "," + VPP[index].InputStr + "," + result + ",OK" + "\r\n", Application.StartupPath + "\\ResultFile\\");

                    }
                    if (VPP[index].myimage != null)
                    {
                        if (_ini.Config.SaveImage == "1")
                        {
                            //SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImageAllPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, Globals.sfcinfo.sn, index);

                            //SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImageAllPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae);
                            WriteLog(Color.Green, "图像保存成功");
                        }
                        else
                        {
                            if (_ini.Config.SaveOKImage == "1")
                            {
                                Globals.image_Save = false;
                                SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImagePathOK + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, sn, index);
                                Globals.image_Save = true;
                                //_frmDisplay.ImageShow(index, VPP[index].myimage, VPP[index].tooBlock.CreateLastRunRecord().SubRecords[2]);
                                // SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImagePathOK + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae);
                                WriteLog(Color.Green, "图像保存成功");
                            }
                        }
                    }
                }
                else
                {

                    WriteLog(Color.Red, VPP[index].tbname + ".vpp处理失败");
                    _frmDisplay.LabelDisplay(Color.Green, DateTime.Now.ToString("yyyyMMdd") + " " + VPP[index].tbname + ".vpp" + " NG", 13);
                    //_frmDisplay.LabelDisplay(Color.Red, "NG", index + 1);
                    _frmDisplay.LabelDisplay(Color.Red, VPP[index].tbname + ".vpp" + " NG", index + 1);
                    // _frmDisplay.SMessageShow(Color.Green, param.tbname + "检测NG:" + result);
                    if (_ini.Config.LogEnable == "1")
                    {
                        LogCSV.WriteLog(DateTime.Now.ToString("yyyyMMdd"), sn + "," + Globals.TemplateNmae + "," + VPP[index].tbname + "," + VPP[index].InputStr + "," + result + ",NG" + "\r\n", Application.StartupPath + "\\ResultFile\\");

                    }
                    if (VPP[index].myimage != null)
                    {
                        if (_ini.Config.SaveImage == "1")
                        {
                            // SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImageAllPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, Globals.sfcinfo.sn, index);

                            //SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImageAllPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae);
                            WriteLog(Color.Green, "图像保存成功");
                        }
                        else
                        {
                            if (_ini.Config.SaveNGImage == "1")
                            {
                                Globals.image_Save = false;
                                SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImagePathNG + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, sn + "_" + result, index);
                                Globals.image_Save = true;
                                //_frmDisplay.ImageShow(index, VPP[index].myimage, VPP[index].tooBlock.CreateLastRunRecord().SubRecords[2]);
                                //SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImagePathNG + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae);
                                WriteLog(Color.Green, "图像保存成功");

                                #region 保存结果图片
                                if (VPP[index].tooBlock.Outputs.Where(a => a.Name == "Records").Count() > 0)
                                {
                                    for (int i = 0; i < ((Cognex.VisionPro.Implementation.CogRecords)(VPP[index].tooBlock.Outputs["Records"].Value)).Count; i++)
                                    {
                                        record = (ICogRecord)(((Cognex.VisionPro.Implementation.CogRecords)(VPP[index].tooBlock.Outputs["Records"].Value))[i]);
                                        int num = vppcount + i - 1;
                                        _frmDisplay.NewSaveRecordImage(_ini.Config.ImagePathNG + "\\结果\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, sn, num);
                                    }

                                }
                                else
                                {
                                    record = VPP[index].tooBlock.CreateLastRunRecord().SubRecords[2];
                                    _frmDisplay.NewSaveRecordImage(_ini.Config.ImagePathNG + "\\结果\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, sn, index);
                                }
                                
                                #endregion
                            }

                        }
                    }
                }
                #endregion
                
                WriteLog(Color.Green, VPP[index].tbname + "处理结束");
            }

            catch (Exception e)
            {
                TotalFlag = TotalFlag & false;
                WriteLog(Color.Green, VPP[index].tbname + "处理出现错误：" + e.Message);
            }
        }
        private void InspectVPP(VProParam_One[] VPP, int index,int recordIndex,out int count)
        {
            count = recordIndex;
            try
            {
                WriteLog(Color.Green, VPP[index].tbname + "开始处理");
                VPP[index].tooBlock.Inputs["InputImage"].Value = VPP[index].myimage;
                VPP[index].tooBlock.Inputs["Str"].Value = VPP[index].InputStr;
                // VPP[index].tooBlock.Inputs["IsCheckDuoTie"].Value = VPP[index].IsCheckDuoTie;
                //WriteLog(Color.Green, VPP[index].tbname + "开始处理  diyici");
                VPP[index].tooBlock.Run();
                ICogRecord record;
                if (VPP[index].tooBlock.Outputs.Where(a => a.Name == "Records").Count() > 0)
                {
                    for (int i = 0; i < ((Cognex.VisionPro.Implementation.CogRecords)(VPP[index].tooBlock.Outputs["Records"].Value)).Count; i++)
                    {
                        record = (ICogRecord)(((Cognex.VisionPro.Implementation.CogRecords)(VPP[index].tooBlock.Outputs["Records"].Value))[i]);
                        WriteLog(Color.Green, VPP[index].tbname + "显示结果：" + i.ToString());
                        int num = vppcount + i - 1;
                        _frmDisplay.ImageShow(count++, VPP[index].myimage, record);
                    }

                }
                else
                {
                    record = VPP[index].tooBlock.CreateLastRunRecord().SubRecords[2];
                    _frmDisplay.ImageShow(count++, VPP[index].myimage, record);
                }
                //注释
                //testFlag = (bool)VPP[index].tooBlock.Outputs["Flag"].Value;
                //WriteLog(Color.Green, VPP[index].tbname + "开始处理  dierci");
                //VPP[index].tooBlock.Run();
                //testFlag = (bool)VPP[index].tooBlock.Outputs["Flag"].Value;
                //param.tooBlock.Run();
                if (index > 11)
                {
                    index = 11;
                }

                bool flag = true;
                string result = "";
                flag = (bool)VPP[index].tooBlock.Outputs["Flag"].Value;
                TotalFlag = TotalFlag & flag;
                result = (string)VPP[index].tooBlock.Outputs["Str"].Value;
                #region 保存Log,保存结果，保存图片
                if (flag)
                {
                    WriteLog(Color.Green, VPP[index].tbname + ".vpp处理成功");
                    _frmDisplay.LabelDisplay(Color.Green, DateTime.Now.ToString("yyyyMMdd") + " " + VPP[index].tbname + ".vpp" + " OK", 13);
                    //_frmDisplay.LabelDisplay(Color.Green, "OK", index + 1);
                    _frmDisplay.LabelDisplay(Color.Green, VPP[index].tbname + ".vpp" + " OK", index + 1);
                    // _frmDisplay.SMessageShow(Color.Green, param.tbname + "检测OK:" + result);
                    if (_ini.Config.LogEnable == "1")
                    {
                        LogCSV.WriteLog(DateTime.Now.ToString("yyyyMMdd"), sn + "," + Globals.TemplateNmae + "," + VPP[index].tbname + "," + VPP[index].InputStr + "," + result + ",OK" + "\r\n", Application.StartupPath + "\\ResultFile\\");

                    }
                    if (VPP[index].myimage != null)
                    {
                        if (_ini.Config.SaveImage == "1")
                        {
                            //SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImageAllPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, Globals.sfcinfo.sn, index);

                            //SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImageAllPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae);
                            WriteLog(Color.Green, "图像保存成功");
                        }
                        else
                        {
                            if (_ini.Config.SaveOKImage == "1")
                            {
                                Globals.image_Save = false;
                                SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImagePathOK + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, sn, index);
                                Globals.image_Save = true;
                                //_frmDisplay.ImageShow(index, VPP[index].myimage, VPP[index].tooBlock.CreateLastRunRecord().SubRecords[2]);
                                // SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImagePathOK + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae);
                                WriteLog(Color.Green, "图像保存成功");
                            }
                        }
                    }
                }
                else
                {

                    WriteLog(Color.Red, VPP[index].tbname + ".vpp处理失败");
                    _frmDisplay.LabelDisplay(Color.Green, DateTime.Now.ToString("yyyyMMdd") + " " + VPP[index].tbname + ".vpp" + " NG", 13);
                    //_frmDisplay.LabelDisplay(Color.Red, "NG", index + 1);
                    _frmDisplay.LabelDisplay(Color.Red, VPP[index].tbname + ".vpp" + " NG", index + 1);
                    // _frmDisplay.SMessageShow(Color.Green, param.tbname + "检测NG:" + result);
                    if (_ini.Config.LogEnable == "1")
                    {
                        LogCSV.WriteLog(DateTime.Now.ToString("yyyyMMdd"), sn + "," + Globals.TemplateNmae + "," + VPP[index].tbname + "," + VPP[index].InputStr + "," + result + ",NG" + "\r\n", Application.StartupPath + "\\ResultFile\\");

                    }
                    if (VPP[index].myimage != null)
                    {
                        if (_ini.Config.SaveImage == "1")
                        {
                            // SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImageAllPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, Globals.sfcinfo.sn, index);

                            //SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImageAllPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae);
                            WriteLog(Color.Green, "图像保存成功");
                        }
                        else
                        {
                            if (_ini.Config.SaveNGImage == "1")
                            {
                                Globals.image_Save = false;
                                SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImagePathNG + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, sn + "_" + result, index);
                                Globals.image_Save = true;
                                //_frmDisplay.ImageShow(index, VPP[index].myimage, VPP[index].tooBlock.CreateLastRunRecord().SubRecords[2]);
                                //SaveImage((CogImage8Grey)VPP[index].myimage, _ini.Config.ImagePathNG + "\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae);
                                WriteLog(Color.Green, "图像保存成功");

                                #region 保存结果图片
                                if (VPP[index].tooBlock.Outputs.Where(a => a.Name == "Records").Count() > 0)
                                {
                                    for (int i = 0; i < ((Cognex.VisionPro.Implementation.CogRecords)(VPP[index].tooBlock.Outputs["Records"].Value)).Count; i++)
                                    {
                                        record = (ICogRecord)(((Cognex.VisionPro.Implementation.CogRecords)(VPP[index].tooBlock.Outputs["Records"].Value))[i]);
                                        int num = vppcount + i - 1;
                                        _frmDisplay.NewSaveRecordImage(_ini.Config.ImagePathNG + "\\结果\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, sn, num);
                                    }

                                }
                                else
                                {
                                    record = VPP[index].tooBlock.CreateLastRunRecord().SubRecords[2];
                                    _frmDisplay.NewSaveRecordImage(_ini.Config.ImagePathNG + "\\结果\\" + DateTime.Now.ToString("yyyyMMdd") + "\\", VPP[index].tbname, Globals.TemplateNmae, sn, index);
                                }

                                #endregion
                            }

                        }
                    }
                }
                #endregion

                WriteLog(Color.Green, VPP[index].tbname + "处理结束");
            }

            catch (Exception e)
            {
                TotalFlag = TotalFlag & false;
                WriteLog(Color.Green, VPP[index].tbname + "处理出现错误：" + e.Message);
            }
        }
        #endregion
        public DataSet SFChaXun(string SN)
        {
            DataSet SNSF = (m_sfClient.GetDynamicData("LABCMP", "USN", SN));
            ShouTemp(SNSF,SN);
            return SNSF;
        }
        private void ShouTemp(DataSet data, string sn)
        {
            string templatename = "";
            string[] CameraPosition = new string[100];
            string PrintLabelIndex = string.Empty;
            string name = "";
            string BoxName = string.Empty;
            string LabelName = string.Empty;
            string LabelResult = string.Empty;
            string PictureName = string.Empty;
            string PictureResult = string.Empty;
            string[] SplitLabelResult = new string[100];
            string[] SplitLabelName = new string[100];
            string[] SplitPictureName = new string[100];
            string[] SplitPictureResult = new string[100];
            string Variablestr = string.Empty;
            string SfcResult = string.Empty;
            string jizhongpath = string.Empty;
            string vpppath = string.Empty;
            string LastPrintLabelIndex = string.Empty;
            int count = 0;
            jizhongpath = Application.StartupPath + "\\Products\\";
            string PictureLabelIndex = "";
            bool OOBflag = true;
            
            for (int i = 0; i < data.Tables[0].Rows.Count; i++)
            {
                string SFCname = string.Empty;
                Variablestr = data.Tables[0].Rows[i][1].ToString().Replace("|", "@");
                SfcResult = data.Tables[0].Rows[i][2].ToString();
                if (Variablestr.Contains("@"))
                {
                    if (Variablestr.Contains("PICTURE"))
                    {
                        SFCname = "Picture";
                    }
                    else
                    {
                        string[] tem = new string[10];
                        tem = Variablestr.Split("@".ToCharArray());
                        if (tem.Contains("USN"))
                        {
                            PictureLabelIndex = tem[0];
                        }
                        if (!PrintLabelIndex.Contains(tem[0]))
                        {
                            PrintLabelIndex += tem[0];
                            PrintLabelIndex += ",";
                        }
                        SFCname = "PrintLabel";
                    }
                }
                else
                {
                    SFCname = Variablestr;
                }
                switch (SFCname)
                {
                    case "BOX":
                        Globals.sfcinfo.BoxInfo = SfcResult;
                        BoxName = SfcResult;
                        break;
                    case "LABEL":
                        LabelName += SfcResult;
                        LabelName += ",";
                        LabelResult += SfcResult;
                        LabelResult += ",";
                        break;
                    case "SIGNAL":
                        Globals.sfcinfo.SignalInfo = "OK";//SfcResult;
                        if (SfcResult == "OOB")
                        {
                            OOBCount += 1;
                            OOBflag = false;
                            Globals.sfcinfo.SignalInfo = "OOB";
                        }
                        if (SfcResult == "NG")
                        {
                            Globals.sfcinfo.SignalInfo = "NG";
                        }
                        break;
                    case "PrintLabel":
                        LabelName += Variablestr;
                        LabelName += ",";
                        LabelResult += SfcResult;
                        LabelResult += ",";
                        break;
                    case "Picture":
                        string[] picturedata = new string[10];
                        picturedata = Variablestr.Split("@".ToCharArray(), 2);
                        if (_ini.Config.picture.Contains(picturedata[1]))
                        {
                            PictureName += picturedata[1];
                            PictureName += ",";
                            PictureResult += SfcResult.Replace(".jpg", "");
                            PictureResult += ",";
                        }
                        break;

                }
            }
            SplitLabelName = LabelName.Split(",".ToCharArray(), 50);
            SplitPictureName = PictureName.Split(",".ToCharArray(), 50);
            SplitLabelResult = LabelResult.Split(",".ToCharArray(), 50);
            SplitPictureResult = PictureResult.Split(",".ToCharArray(), 50);
            templatename += BoxName;

            string[] vppcut = new string[10];
            DirectoryInfo dir;
            if (Directory.Exists(jizhongpath + BoxName))
            {
                boxflag = true;
                
                dir = new DirectoryInfo(jizhongpath + BoxName);
                
                foreach (DirectoryInfo d in dir.GetDirectories())
                {
                    for (int i = 0; i < SplitLabelName.Length - 1; i++)
                    {
                        
                        foreach (FileInfo file in d.GetFiles("*.vpp"))
                        {
                            
                            if (file.Name.Contains(SplitLabelName[i]))
                            {
                                if (!templatename.Contains(d.Name))
                                {
                                    templatename += "_";
                                    templatename += d.Name;
                                }
                                break;
                            }
                           
                        }
                    }
                    Globals.templatename12 = templatename;
                }
            }
        }
        #region 解析收到的SN
        private void AnalysisSn(DataSet data, string sn)
        {

            IniTsb("", null, 0, 0, false);
            for (int i = 0; i < 14; i++)
            {
                _frmDisplay.ImageShow(i, null, null);
                _frmDisplay.LabelDisplay(Color.Green, "", i + 1);
            }
            vppcount = 0;
            boxflag = false;
            labelflag = true;
            comprintlabelflag = true;//2023/08/28新加
            toplabel = true;//2024/12/2新加
            pictureflag = true;
            string templatename = "";
            string[] CameraPosition = new string[100];
            Globals.IsTemplate = true;
            string PrintLabelIndex = string.Empty;
            string name = "";
            string BoxName = string.Empty;
            string LabelName = string.Empty;
            string LabelResult = string.Empty;
            string PictureName = string.Empty;
            string PictureResult = string.Empty;
            string[] SplitLabelResult = new string[100];
            string[] SplitLabelName = new string[100];
            string[] SplitPictureName = new string[100];
            string[] SplitPictureResult = new string[100];
            string Variablestr = string.Empty;
            string SfcResult = string.Empty;
            string jizhongpath = string.Empty;
            string vpppath = string.Empty;
            string LastPrintLabelIndex = string.Empty;
            int count = 0;
            jizhongpath = Application.StartupPath + "\\Products\\";

            string PictureLabelIndex = "";
            try
            {
                bool OOBflag = true;
                #region 由SN获取SFC资料
                for (int i = 0; i < data.Tables[0].Rows.Count; i++)
                {
                    string SFCname = string.Empty;
                    Variablestr = data.Tables[0].Rows[i][1].ToString().Replace("|", "@").Trim(' ');
                    SfcResult = data.Tables[0].Rows[i][2].ToString().Trim(' ');
                    //WriteLog(Color.Green, Variablestr);
                    //WriteLog(Color.Green, SfcResult);
                    if (Variablestr.Contains("@"))
                    {
                        if (Variablestr.Contains("PICTURE"))
                        {
                            SFCname = "Picture";
                        }
                        else
                        {
                            string[] tem = new string[10];
                            tem = Variablestr.Split("@".ToCharArray());
                            if (tem.Contains("USN"))
                            {
                                PictureLabelIndex = tem[0];
                            }
                            if (!PrintLabelIndex.Contains(tem[0]))
                            {
                                PrintLabelIndex += tem[0];
                                PrintLabelIndex += ",";
                            }
                            SFCname = "PrintLabel";
                        }
                    }
                    else
                    {
                        SFCname = Variablestr;
                    }
                    switch (SFCname)
                    {
                        case "BOX":
                            Globals.sfcinfo.BoxInfo = SfcResult;
                            BoxName = SfcResult;
                            break;
                        case "LABEL":
                            LabelName += SfcResult;
                            LabelName += ",";
                            LabelResult += SfcResult;
                            LabelResult += ",";
                            break;
                        case "SIGNAL":
                            Globals.sfcinfo.SignalInfo = "OK";//SfcResult;
                            if (SfcResult == "OOB")
                            {
                                OOBCount += 1;
                                OOBflag = false;
                                Globals.sfcinfo.SignalInfo = "OOB";
                            }
                            if (SfcResult == "NG")
                            {
                                Globals.sfcinfo.SignalInfo = "NG";
                            }
                            break;
                        case "PrintLabel":
                            LabelName += Variablestr;
                            LabelName += ",";
                            LabelResult += SfcResult;
                            LabelResult += ",";
                            break;
                        case "Picture":
                            string[] picturedata = new string[10];
                            picturedata = Variablestr.Split("@".ToCharArray(), 2);
                            if (_ini.Config.picture.Contains(picturedata[1]))
                            {
                                PictureName += picturedata[1];
                                PictureName += ",";
                                PictureResult += SfcResult.Replace(".jpg", "");
                                PictureResult += ",";
                            }
                            break;

                    }
                }
                #endregion
                SplitLabelName = LabelName.Split(",".ToCharArray(), 50);
                SplitPictureName = PictureName.Split(",".ToCharArray(), 50);
                SplitLabelResult = LabelResult.Split(",".ToCharArray(), 50);
                SplitPictureResult = PictureResult.Split(",".ToCharArray(), 50);
                templatename += BoxName;
                #region 名称
                WriteLog(Color.Green, LabelName);
                WriteLog(Color.Green, PictureName);
                WriteLog(Color.Green, LabelResult);
                WriteLog(Color.Green, PictureResult);
                WriteLog(Color.Green, templatename);
                #endregion
                string[] vppcut = new string[10];
                DirectoryInfo dir;
                #region 判断有无箱体料号文件夹，这是总的文件夹
                if (Directory.Exists(jizhongpath + BoxName))
                {
                    boxflag = true;
                    #region 判断有无Label,PrintLabel文件夹
                    dir = new DirectoryInfo(jizhongpath + BoxName);
                    count = 0;


                    #region 循环遍历路径下所有的文件夹
                    foreach (DirectoryInfo d in dir.GetDirectories())
                    {
                        for (int i = 0; i < SplitLabelName.Length; i++)
                        {
                            #region 循环遍历文件夹下的vpp文件
                            foreach (FileInfo file in d.GetFiles("*.vpp"))
                            {
                                #region 判断文件夹下的有无sfc给出的检测料号


                                vppcut = (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10);
                                if (vppcut[0].Equals(SplitLabelName[i].Trim(' ').Replace("\r\n", "")) &&file.Name.Contains(SplitLabelName[i])&& file.Name.Contains("@"))
                                {
                                    if (!templatename.Contains(d.Name))
                                    {
                                        templatename += "_";
                                        templatename += d.Name;
                                    }
                                    count += 1;
                                    //vppcut = (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10);
                                    Globals.Tool[vppcount].path = file.FullName;
                                    Globals.Tool[vppcount].tbname = file.Name.Replace(".vpp", "").Replace(" ", "");
                                    Globals.Tool[vppcount].cameranumber = vppcut[1];
                                    Globals.Tool[vppcount].pointindex = vppcut[2];
                                    Globals.Tool[vppcount].result = SplitLabelResult[i];
                                    vppcount += 1;
                                    label[i] = true;
                                    WriteLog(Color.Green, "获取文件：" + file.Name+" "+ SplitLabelName[i]);
                                    break;
                                }
                                #endregion
                            }
                        }
                        
                            #endregion
                        if (count > 0)
                        {
                            IniTsb(d.Name, Globals.Tool, vppcount - count, count, true);
                            count = 0;
                        }
                    }

                    #endregion

                    #endregion
                    #region 判断有无ComPrintLabel文件
                    string[] SplitPrintLabelIndex = new string[50];
                    SplitPrintLabelIndex = PrintLabelIndex.Split(",".ToCharArray(), 10);
                    foreach (DirectoryInfo d in dir.GetDirectories())
                    {
                        for (int a = 0; a < SplitPrintLabelIndex.Length - 1; a++)
                        {
                            foreach (FileInfo file1 in d.GetFiles("*.vpp"))
                            {
                                if (file1.Name.Contains(SplitPrintLabelIndex[a] + "@PrintLabel"))
                                {
                                    count += 1;
                                    vppcut = (file1.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10);
                                    Globals.Tool[vppcount].path = file1.FullName;
                                    Globals.Tool[vppcount].tbname = file1.Name.Replace(".vpp", "").Replace(" ", "");
                                    Globals.Tool[vppcount].cameranumber = vppcut[1];
                                    Globals.Tool[vppcount].pointindex = vppcut[2];
                                    Globals.Tool[vppcount].result = "";
                                    vppcount += 1;

                                }
                            }
                        }
                    }
                    if (count > 0)
                    {
                        IniTsb("ComPrintLabel", Globals.Tool, vppcount - count, count, true);
                        count = 0;
                    }
                    #endregion
                    #region 判断有无图标文件夹
                    //if (Directory.Exists(jizhongpath + BoxName + "\\TUBIAO"))
                    //{
                    //    count = 0;
                    //    for (int i = 0; i < SplitPictureName.Length - 1; i++)
                    //    {
                    //        bool vpphereflag = false;
                    //        if (Directory.Exists(jizhongpath + BoxName + "\\TUBIAO\\" + SplitPictureName[i]))
                    //        {
                    //            dir = new DirectoryInfo(jizhongpath + BoxName + "\\TUBIAO\\" + SplitPictureName[i]);
                    //            #region 循环遍历文件夹下的vpp文件
                    //            if (!vpphereflag)
                    //            {
                    //                foreach (FileInfo file in dir.GetFiles("*.vpp"))
                    //                {
                    //                    #region 判断文件夹下的有无sfc给出的检测料号
                    //                    if (file.Name.Contains(PictureLabelIndex + "@" + SplitPictureResult[i].Replace (".JPG", "")))
                    //                    {
                    //                        //if (file.Name.Contains(SplitPictureResult[i]))
                    //                        //{
                    //                        vpphereflag = true;
                    //                        count += 1;
                    //                        vppcut = (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10);
                    //                        Globals.Tool[vppcount].path = file.FullName;
                    //                        Globals.Tool[vppcount].tbname = file.Name.Replace(".vpp", "").Replace(" ", "");
                    //                        Globals.Tool[vppcount].cameranumber = vppcut[1];
                    //                        Globals.Tool[vppcount].pointindex = vppcut[2];
                    //                        Globals.Tool[vppcount].result = "";
                    //                        vppcount += 1;
                    //                        picture[i] = true;
                    //                        break;
                    //                    }
                    //                    #endregion
                    //                }
                    //            }
                    //            else
                    //            {
                    //                break;
                    //            }
                    //            #endregion

                    //        }
                    //        else
                    //        {
                    //            Globals.IsTemplate = false;
                    //            _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                    //            NoTemplateCount += 1; Globals.sfcinfo.SignalInfo = "MuBan";
                    //            //重新新建模板
                    //            _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                    //            WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                    //            WriteLog(Color.Green, SplitPictureName[i] + "文件夹不存在！" + " " + "SN:" + sn + " " + templatename);
                    //            WriteLog(Color.Green, PictureName[i] + "文件夹不存在！" + " " + "SN:" + sn + " " + templatename);
                    //            IniTsb("", null, 0, 0, false);
                    //            return;
                    //        }
                    //    }
                    //    if (count > 0)
                    //    {
                    //        IniTsb("TUBIAO", Globals.Tool, vppcount - count, count, true);
                    //    }
                    //}
                    //else
                    //{
                    //    Globals.IsTemplate = false;
                    //    _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                    //    NoTemplateCount += 1; Globals.sfcinfo.SignalInfo = "MuBan";
                    //    //重新新建模板
                    //    _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                    //    WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                    //    WriteLog(Color.Green, "TUBIAO文件夹不存在！" + " " + "SN:" + sn + " " + templatename);
                    //    IniTsb("", null, 0, 0, false);
                    //    return;
                    //}
                    #endregion
                    #region OK时加载JIAODAI
                    //if (Globals.sfcinfo.SignalInfo == "OK"&&OOBflag ==true )
                    //{
                    //    #region 判断有无胶带文件夹
                    //    if (Directory.Exists(jizhongpath + BoxName + "\\JIAODAI"))
                    //    {
                    //        count = 0;
                    //        dir = new DirectoryInfo(jizhongpath + BoxName + "\\JIAODAI\\");
                    //        #region 循环遍历文件夹下的vpp文件

                    //        foreach (FileInfo file in dir.GetFiles("*.vpp"))
                    //        {
                    //            #region 判断文件夹下的有无sfc给出的检测料号
                    //            if (file.Name.Contains("JIAODAI"))
                    //            {
                    //                count += 1;
                    //                vppcut = (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10);
                    //                Globals.Tool[vppcount].path = file.FullName;
                    //                Globals.Tool[vppcount].tbname = file.Name.Replace(".vpp", "").Replace(" ", "");
                    //                Globals.Tool[vppcount].cameranumber = vppcut[1];
                    //                Globals.Tool[vppcount].pointindex = vppcut[2];
                    //                Globals.Tool[vppcount].result = "";
                    //                vppcount += 1;
                    //                boxflag = true;
                    //                break;
                    //            }
                    //            #endregion
                    //        }
                    //        if (count > 0)
                    //        {
                    //            IniTsb("JIAODAI", Globals.Tool, vppcount - count, count, true);
                    //        }
                    //        #endregion
                    //    }
                    //    else
                    //    {
                    //        Globals.IsTemplate = false;
                    //        _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                    //        NoTemplateCount += 1; Globals.sfcinfo.SignalInfo = "MuBan";
                    //        //重新新建模板
                    //        _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                    //        WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                    //        WriteLog(Color.Green, "JIAODAI文件夹不存在！" + " " + "SN:" + sn + " " + templatename);
                    //        IniTsb("", null, 0, 0, false);
                    //        return;
                    //    }
                    //    #endregion
                    //}
                    #endregion


                    #region 加载顶部
                    if (Directory.Exists(jizhongpath + BoxName + "\\Typle3"))
                    {
                        if (Directory.Exists(jizhongpath + BoxName + "\\Typle3\\"))
                        {
                            dir = new DirectoryInfo(jizhongpath + BoxName + "\\Typle3\\");
                            List<FileInfo> files = new List<FileInfo>();
                            try
                            {
                                for (int i = 0; i < SplitLabelName.Length - 1; i++)
                                {
                                    foreach (FileInfo file in dir.GetFiles("*.vpp"))
                                    {
                                        #region
                                        //if (file.Name.Contains("_"))
                                        //{
                                        //    string[] LabelNames = file.Name.Split('_')[0].Split('@');
                                        //    if (LabelNames.Length == 1)
                                        //    {
                                        //        for (int k = 0; k < SplitLabelName.Length; k++)
                                        //        {
                                        //            if (SplitLabelName[k].Contains(LabelNames[0]))
                                        //            {
                                        //                break;
                                        //            }
                                        //        }
                                        //        files.Add(file);
                                        //    }
                                        //    else if (LabelNames.Length > 1)
                                        //    {
                                        //        bool flag = true;
                                        //        for (int j = 0; j < LabelNames.Length; j++)
                                        //        {
                                        //            for (int k = 0; k < SplitLabelName.Length; k++)
                                        //            {
                                        //                if (!SplitLabelName[k].Contains(LabelNames[j]))
                                        //                {
                                        //                    flag = false;
                                        //                    break;
                                        //                }
                                        //                else
                                        //                {
                                        //                    if (j != 0)
                                        //                    {
                                        //                        label[k] = true;
                                        //                    }
                                        //                }
                                        //            }
                                        //        }
                                        //        if (flag)
                                        //        {
                                        //            label[i] = true;
                                        //            files.Add(file);
                                        //        }
                                        //    }
                                        //}
                                        #endregion
                                        if (file.Name.Contains(SplitLabelName[i].Trim(' ').Replace("\r\n", "")))
                                        {
                                            if (!files.Contains(file))
                                            {
                                                if (file.Name.Contains("_"))
                                                {
                                                    string[] LabelNames = file.Name.Split('_')[0].Split('@');
                                                    if (!SplitLabelName[i].Contains(LabelNames[0]))
                                                    {
                                                        label[i] = true;
                                                        files.Add(file);
                                                    }
                                                    else
                                                    {
                                                        if (LabelNames.Length == 1)
                                                        {
                                                            files.Add(file);
                                                        }
                                                    }

                                                }
                                            }
                                        }
                                    }
                                }
                                files.OrderByDescending(a => a.Name.Length).Reverse();
                                #region 循环遍历文件夹下的vpp文件
                                //if (!vpphereflag)
                                //{
                                //    //List<string> datas = new List<string>();
                                //    //int len = 0;
                                //    //for (int i = 0; i < SplitLabelName.Length; i++)
                                //    //{
                                //    //    if (label[i] == false && SplitLabelName[i].Contains("USN"))
                                //    //    {
                                //    //        string str = SplitLabelName[i].Trim('@').Trim(' ').Replace("/n/r","");
                                //    //        datas.Add(str);
                                //    //        len += str.Length;
                                //    //        WriteLog(Color.Green, str);
                                //    //    }
                                //    //}
                                //    int labellen = 0;
                                //    for (int i = 0; i < SplitLabelName.Length - 1; i++)
                                //    {
                                //        if (SplitLabelName[i].Replace("@", "").Trim(' ').Replace("\r\n", "") != "" && label[i] == false)
                                //        {
                                //            if (labellen > 0)
                                //            {
                                //                labellen += 1;
                                //            }
                                //            labellen += SplitLabelName[i].Replace("@", "").Trim(' ').Replace("\r\n", "").Length;
                                //        }
                                //        WriteLog(Color.Green, SplitLabelName[i].Replace("@", "").Trim(' ').Replace("\r\n", "") + " " + label[i].ToString());
                                //    }
                                //    labellen += 8;
                                //    //WriteLog(Color.Green, len.ToString()+" "+datas.Count.ToString());
                                //    //for (int i = 0; i < datas.Count; i++)
                                //    //{
                                //    //    WriteLog(Color.Green, datas[i]);
                                //    //}
                                //    WriteLog(Color.Green, labellen.ToString());
                                //    foreach (FileInfo file in dir.GetFiles("*.vpp"))
                                //    {
                                //        int flag = 0;
                                //        if (labellen == file.Name.Length)
                                //        {
                                //            for (int j = 0; j < SplitLabelName.Length - 1; j++)
                                //            {
                                //                if (label[j] == false && SplitLabelName[j].Replace("@", "").Trim(' ').Replace("\r\n", "") != "" && file.Name.Contains(SplitLabelName[j].Replace("@", "").Trim(' ').Replace("\r\n", "")))
                                //                {
                                //                    //label[j] = true; 
                                //                    flag++;
                                //                }
                                //            }
                                //            if (flag == (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10)[0].Split('@').Count())
                                //            {
                                //                WriteLog(Color.Green, flag.ToString() + " " + (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10)[0].Split('@').Count());
                                //                vpphereflag = true;
                                //            }
                                //            else
                                //            {
                                //                WriteLog(Color.Green, flag.ToString() + " " + (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10)[0].Split('@').Count());
                                //                vpphereflag = false;
                                //            }
                                //            if (vpphereflag == true)
                                //            {
                                //                for (int j = 0; j < SplitLabelName.Length - 1; j++)
                                //                {
                                //                    if (label[j] == false)
                                //                    {
                                //                        label[j] = true;
                                //                    }
                                //                }
                                //                #region 判断文件夹下的有无sfc给出的检测料号
                                //                templatename += "_";
                                //                templatename += "Typle1";
                                //                vpphereflag = true;
                                //                count += 1;
                                //                vppcut = (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10);
                                //                Globals.Tool[vppcount].path = file.FullName;
                                //                Globals.Tool[vppcount].tbname = file.Name.Replace(".vpp", "").Replace(" ", "");
                                //                Globals.Tool[vppcount].cameranumber = vppcut[1];
                                //                Globals.Tool[vppcount].pointindex = vppcut[2];
                                //                Globals.Tool[vppcount].result = SplitLabelResult[0];
                                //                vppcount += 1;
                                //                WriteLog(Color.Green, "获取文件：" + file.Name);
                                //                break;
                                //                #endregion
                                //            }
                                //        }
                                //        //int num = SplitLabelName.Where(a => a.Contains("SL")).Count();
                                //        //int flag = 0;
                                //        //for (int j = 0; j < SplitLabelName.Length; j++)
                                //        //{
                                //        //    if (file.Name.Contains(SplitLabelName[j].Trim('@').Trim(' ').Replace("/n/r", "")) && file.Name.Length == 10*num+(num-1)+8+len+datas.Count)
                                //        //    {
                                //        //        label[j] = true;
                                //        //        vpphereflag = true;
                                //        //    }
                                //        //    else if(SplitLabelName[j].Contains("@")|| SplitLabelName[j].Contains("SL"))
                                //        //    {
                                //        //        if (label[j] == false)
                                //        //        {
                                //        //            flag++;
                                //        //        }
                                //        //    }
                                //        //}
                                //    }
                                //}
                                #endregion
                                count += 1;
                                vppcut = (files[0].Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10);
                                Globals.Tool[vppcount].path = files[0].FullName;
                                Globals.Tool[vppcount].tbname = files[0].Name.Replace(".vpp", "").Replace(" ", "");
                                Globals.Tool[vppcount].cameranumber = vppcut[1];
                                Globals.Tool[vppcount].pointindex = vppcut[2];
                                Globals.Tool[vppcount].result = SplitLabelResult[0];
                                vppcount += 1;
                                WriteLog(Color.Green, "获取文件：" + files[0].Name);
                            }
                            catch (Exception ex)
                            {
                                toplabel = false;
                                WriteLog(Color.Green, "获取文件信息错误：" + ex.Message);
                            }
                           
                        }
                        //else
                        //{
                        //    Globals.IsTemplate = false;
                        //    _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                        //    NoTemplateCount += 1; Globals.sfcinfo.SignalInfo = "MuBan";
                        //    //重新新建模板
                        //    _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                        //    WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                        //    IniTsb("", null, 0, 0, false);
                        //    return;
                        //}
                        if (count > 0)
                        {
                            IniTsb("Typle3", Globals.Tool, vppcount - count, count, true);
                            count = 0;
                        }
                    }
                    else
                    {
                        toplabel = false;
                    }
                    #endregion

                    #region 加载一个面
                    if (Directory.Exists(jizhongpath + BoxName + "\\Typle1"))
                    {
                        bool vpphereflag = false;
                        if (Directory.Exists(jizhongpath + BoxName + "\\Typle1\\"))
                        {
                            dir = new DirectoryInfo(jizhongpath + BoxName + "\\Typle1\\");
                            #region 循环遍历文件夹下的vpp文件
                            if (!vpphereflag)
                            {
                                //List<string> datas = new List<string>();
                                //int len = 0;
                                //for (int i = 0; i < SplitLabelName.Length; i++)
                                //{
                                //    if (label[i] == false && SplitLabelName[i].Contains("USN"))
                                //    {
                                //        string str = SplitLabelName[i].Trim('@').Trim(' ').Replace("/n/r","");
                                //        datas.Add(str);
                                //        len += str.Length;
                                //        WriteLog(Color.Green, str);
                                //    }
                                //}
                                int labellen = 0;
                                for (int i = 0; i < SplitLabelName.Length-1; i++)
                                {
                                    if (SplitLabelName[i].Replace("@", "").Trim(' ').Replace("\r\n", "")!="" && label[i] == false)
                                    {
                                        if (labellen>0)
                                        {
                                            labellen += 1;
                                        }
                                        labellen += SplitLabelName[i].Replace("@", "").Trim(' ').Replace("\r\n", "").Length;
                                    }
                                    WriteLog(Color.Green, SplitLabelName[i].Replace("@", "").Trim(' ').Replace("\r\n", "")+" "+ label[i].ToString());
                                }
                                labellen += 8;
                                //WriteLog(Color.Green, len.ToString()+" "+datas.Count.ToString());
                                //for (int i = 0; i < datas.Count; i++)
                                //{
                                //    WriteLog(Color.Green, datas[i]);
                                //}
                                WriteLog(Color.Green, labellen.ToString());
                                foreach (FileInfo file in dir.GetFiles("*.vpp"))
                                {
                                    int flag = 0;
                                    if (labellen == file.Name.Length)
                                    {
                                        for (int j = 0; j < SplitLabelName.Length-1; j++)
                                        {
                                            if (label[j] == false && SplitLabelName[j].Replace("@", "").Trim(' ').Replace("\r\n", "") != "" && file.Name.Contains(SplitLabelName[j].Replace("@", "").Trim(' ').Replace("\r\n", "")))
                                            {
                                                //label[j] = true; 
                                                flag++;
                                            }
                                        }
                                        if (flag == (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10)[0].Split('@').Count())
                                        {
                                            WriteLog(Color.Green, flag.ToString()+" "+ (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10)[0].Split('@').Count());
                                            vpphereflag = true;
                                        }
                                        else
                                        {
                                            WriteLog(Color.Green, flag.ToString() + " " + (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10)[0].Split('@').Count());
                                            vpphereflag = false;
                                        }
                                        if (vpphereflag == true)
                                        {
                                            for (int j = 0; j < SplitLabelName.Length-1; j++)
                                            {
                                                if (label[j] == false)
                                                {
                                                    label[j] = true; 
                                                }
                                            }
                                            #region 判断文件夹下的有无sfc给出的检测料号
                                            templatename += "_";
                                            templatename += "Typle1";
                                            vpphereflag = true;
                                            count += 1;
                                            vppcut = (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10);
                                            Globals.Tool[vppcount].path = file.FullName;
                                            Globals.Tool[vppcount].tbname = file.Name.Replace(".vpp", "").Replace(" ", "");
                                            Globals.Tool[vppcount].cameranumber = vppcut[1];
                                            Globals.Tool[vppcount].pointindex = vppcut[2];
                                            Globals.Tool[vppcount].result = SplitLabelResult[0];
                                            vppcount += 1;
                                            WriteLog(Color.Green, "获取文件：" + file.Name);
                                            break;
                                            #endregion
                                        }
                                    }
                                    //int num = SplitLabelName.Where(a => a.Contains("SL")).Count();
                                    //int flag = 0;
                                    //for (int j = 0; j < SplitLabelName.Length; j++)
                                    //{
                                    //    if (file.Name.Contains(SplitLabelName[j].Trim('@').Trim(' ').Replace("/n/r", "")) && file.Name.Length == 10*num+(num-1)+8+len+datas.Count)
                                    //    {
                                    //        label[j] = true;
                                    //        vpphereflag = true;
                                    //    }
                                    //    else if(SplitLabelName[j].Contains("@")|| SplitLabelName[j].Contains("SL"))
                                    //    {
                                    //        if (label[j] == false)
                                    //        {
                                    //            flag++;
                                    //        }
                                    //    }
                                    //}
                                }
                            }
                            #endregion

                        }
                        //else
                        //{
                        //    Globals.IsTemplate = false;
                        //    _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                        //    NoTemplateCount += 1; Globals.sfcinfo.SignalInfo = "MuBan";
                        //    //重新新建模板
                        //    _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                        //    WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                        //    IniTsb("", null, 0, 0, false);
                        //    return;
                        //}
                        if (count > 0)
                        {
                            IniTsb("Typle1", Globals.Tool, vppcount - count, count, true);
                            count = 0;
                        }
                    }
                    //else
                    //{
                    //    Globals.IsTemplate = false;
                    //    _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                    //    NoTemplateCount += 1; Globals.sfcinfo.SignalInfo = "MuBan";
                    //    //重新新建模板
                    //    _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                    //    WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                    //    WriteLog(Color.Green, "Typle1文件夹不存在！" + " " + "SN:" + sn + " " + templatename);
                    //    IniTsb("", null, 0, 0, false);
                    //    return;
                    //}
                    #endregion
                    #region 加载第二个面
                    if (Directory.Exists(jizhongpath + BoxName + "\\Typle2"))
                    {
                        bool vpphereflag = false;
                        if (Directory.Exists(jizhongpath + BoxName + "\\Typle2\\"))
                        {
                            dir = new DirectoryInfo(jizhongpath + BoxName + "\\Typle2\\");
                            #region 循环遍历文件夹下的vpp文件
                            if (!vpphereflag)
                            {
                                //List<string> datas = new List<string>();
                                //int len = 0;
                                //for (int i = 0; i < SplitLabelName.Length; i++)
                                //{
                                //    if (label[i] == false && SplitLabelName[i].Contains("USN"))
                                //    {
                                //        string str = SplitLabelName[i].Trim('@').Trim(' ').Replace("/n/r","");
                                //        datas.Add(str);
                                //        len += str.Length;
                                //        WriteLog(Color.Green, str);
                                //    }
                                //}
                                int labellen = 0;
                                for (int i = 0; i < SplitLabelName.Length - 1; i++)
                                {
                                    if (SplitLabelName[i].Replace("@", "").Trim(' ').Replace("\r\n", "") != "" && label[i] == false)
                                    {
                                        if (labellen > 0)
                                        {
                                            labellen += 1;
                                        }
                                        labellen += SplitLabelName[i].Replace("@", "").Trim(' ').Replace("\r\n", "").Length;
                                    }
                                    WriteLog(Color.Green, SplitLabelName[i].Replace("@", "").Trim(' ').Replace("\r\n", "") + " " + label[i].ToString());
                                }
                                labellen += 8;
                                //WriteLog(Color.Green, len.ToString()+" "+datas.Count.ToString());
                                //for (int i = 0; i < datas.Count; i++)
                                //{
                                //    WriteLog(Color.Green, datas[i]);
                                //}
                                WriteLog(Color.Green, labellen.ToString());
                                foreach (FileInfo file in dir.GetFiles("*.vpp"))
                                {
                                    int flag = 0;
                                    if (labellen == file.Name.Length)
                                    {
                                        for (int j = 0; j < SplitLabelName.Length - 1; j++)
                                        {
                                            if (label[j] == false && SplitLabelName[j].Replace("@", "").Trim(' ').Replace("\r\n", "") != "" && file.Name.Contains(SplitLabelName[j].Replace("@", "").Trim(' ').Replace("\r\n", "")))
                                            {
                                                //label[j] = true; 
                                                flag++;
                                            }
                                        }
                                        if (flag == (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10)[0].Split('@').Count())
                                        {
                                            WriteLog(Color.Green, flag.ToString() + " " + (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10)[0].Split('@').Count());
                                            vpphereflag = true;
                                        }
                                        else
                                        {
                                            WriteLog(Color.Green, flag.ToString() + " " + (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10)[0].Split('@').Count());
                                            vpphereflag = false;
                                        }
                                        if (vpphereflag == true)
                                        {
                                            for (int j = 0; j < SplitLabelName.Length - 1; j++)
                                            {
                                                if (label[j] == false)
                                                {
                                                    label[j] = true;
                                                }
                                            }
                                            #region 判断文件夹下的有无sfc给出的检测料号
                                            templatename += "_";
                                            templatename += "Typle1";
                                            vpphereflag = true;
                                            count += 1;
                                            vppcut = (file.Name.Replace(".vpp", "").Replace(" ", "")).Split("_".ToCharArray(), 10);
                                            Globals.Tool[vppcount].path = file.FullName;
                                            Globals.Tool[vppcount].tbname = file.Name.Replace(".vpp", "").Replace(" ", "");
                                            Globals.Tool[vppcount].cameranumber = vppcut[1];
                                            Globals.Tool[vppcount].pointindex = vppcut[2];
                                            Globals.Tool[vppcount].result = SplitLabelResult[0];
                                            vppcount += 1;
                                            WriteLog(Color.Green, "获取文件：" + file.Name);
                                            break;
                                            #endregion
                                        }
                                    }
                                    //int num = SplitLabelName.Where(a => a.Contains("SL")).Count();
                                    //int flag = 0;
                                    //for (int j = 0; j < SplitLabelName.Length; j++)
                                    //{
                                    //    if (file.Name.Contains(SplitLabelName[j].Trim('@').Trim(' ').Replace("/n/r", "")) && file.Name.Length == 10*num+(num-1)+8+len+datas.Count)
                                    //    {
                                    //        label[j] = true;
                                    //        vpphereflag = true;
                                    //    }
                                    //    else if(SplitLabelName[j].Contains("@")|| SplitLabelName[j].Contains("SL"))
                                    //    {
                                    //        if (label[j] == false)
                                    //        {
                                    //            flag++;
                                    //        }
                                    //    }
                                    //}
                                }
                            }
                            #endregion

                        }
                        //else
                        //{
                        //    Globals.IsTemplate = false;
                        //    _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                        //    NoTemplateCount += 1; Globals.sfcinfo.SignalInfo = "MuBan";
                        //    //重新新建模板
                        //    _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                        //    WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                        //    IniTsb("", null, 0, 0, false);
                        //    return;
                        //}
                        if (count > 0)
                        {
                            IniTsb("Typle2", Globals.Tool, vppcount - count, count, true);
                            count = 0;
                        }
                    }
                    //else
                    //{
                    //    Globals.IsTemplate = false;
                    //    _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                    //    NoTemplateCount += 1; Globals.sfcinfo.SignalInfo = "MuBan";
                    //    //重新新建模板
                    //    _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                    //    WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK" + "\r\n");
                    //    WriteLog(Color.Green, "Typle1文件夹不存在！" + " " + "SN:" + sn + " " + templatename);
                    //    IniTsb("", null, 0, 0, false);
                    //    return;
                    //}
                    #endregion
                }
                else
                {
                    boxflag = false;
                }
                #endregion
                #region 判断有无模板
                Globals.template = "";
                for (int i = 0; i < SplitLabelName.Length - 1; i++)
                {
                    if (!label[i])
                    {
                        
                        labelflag = false;
                        Globals.sfcinfo.SignalInfo = "MuBan";
                        WriteLog(Color.Red, SplitLabelName[i]+"Label模板不全");
                        Globals.sfcinfo.SignalInfo = "MuBan";
                        // break;
                        if (Globals.template == "")
                        {
                            Globals.template += SplitLabelName[i].Replace("@","");
                        }
                        else
                        {
                            Globals.template += "@"+SplitLabelName[i].Replace("@", "");
                        }

                    }
                    label[i] = false;//2023/10/07
                }
                if (labelflag)
                {
                    if (!toplabel)
                    {
                        for (int i = 0; i < SplitLabelName.Length - 1; i++)
                        {
                            Globals.sfcinfo.SignalInfo = "MuBan";
                            WriteLog(Color.Red, SplitLabelName[i] + "Label模板不全");
                            Globals.sfcinfo.SignalInfo = "MuBan";
                            // break;
                            if (Globals.template == "")
                            {
                                Globals.template += SplitLabelName[i].Replace("@", "");
                            }
                            else
                            {
                                Globals.template += "@" + SplitLabelName[i].Replace("@", "");
                            }
                        }
                        labelflag = false;
                    }
                }
                for (int i = 0; i < SplitPictureName.Length - 1; i++)
                {

                    if (!picture[i])
                    {
                        pictureflag = false; Globals.sfcinfo.SignalInfo = "MuBan";
                        WriteLog(Color.Red, SplitPictureName[i]+"图标模板不全");
                        Globals.sfcinfo.SignalInfo = "MuBan";
                        //break;
                    }

                }
                name = SelectTemplateName(templatename);
                Globals.TemplateNmae = name;
                if (Globals.sfcinfo.SignalInfo == "OK")
                {
                    if (boxflag & labelflag)//& pictureflag)
                    {
                        WriteLog(Color.Green, "boxflag:" + boxflag.ToString() + "labelflag" + labelflag.ToString());
                        if (name != "NoTemplate")
                        {
                            _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                            WriteLog(Color.Green, "模板名称：" + Globals.TemplateNmae);
                            WriteLog(Color.Green, "开始加载所有vpp" + " 个数：" + vppcount.ToString());
                            try
                            {
                                #region 修改7.2
                                //for (int i = 0; i < vppcount; i++)
                                //{
                                //    Globals.Tool[i].tool = CogSerializer.LoadObjectFromFile(Globals.Tool[i].path) as CogToolBlock;
                                //    //WriteLog(Color.Green, "加载VPP：" + Globals.Tool[i].tbname);
                                //}
                                #endregion
                                int i = 0;
                                while (i< vppcount)
                                {
                                    System.Threading.Tasks.Task a = new System.Threading.Tasks.Task(() => {
                                        Globals.Tool[i].tool = CogSerializer.LoadObjectFromFile(Globals.Tool[i].path) as CogToolBlock;
                                        WriteLog(Color.Green, "加载VPP：" + Globals.Tool[i].tbname);
                                    });
                                    a.Start();
                                    a.Wait();
                                    i++;
                                }
                            }
                            catch (Exception ex)
                            {
                                WriteLog(Color.Red, ex.Message);
                                Environment.Exit(1);
                            }
                            WriteLog(Color.Green, "加载VPP结束");
                            _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "normal" + ";" + Globals.TemplateNmae /*+ "_OK"*/ );
                            WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "normal" + ";" + Globals.TemplateNmae /*+ "_OK" */);

                        }
                        else
                        {
                            
                            Globals.IsTemplate = false;
                            _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                            NoTemplateCount += 1; Globals.sfcinfo.SignalInfo = "MuBan";
                            //重新新建模板
                            _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK");
                            WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK");
                            WriteLog(Color.Green, "找不到对应的模板名称！" + " " + "SN:" + sn + " " + templatename);
                        }
                    }
                    else
                    {
                        WriteLog(Color.Green, "boxflag:" + boxflag.ToString() + "labelflag" + labelflag.ToString());
                        Globals.IsTemplate = false;
                        _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                        NoTemplateCount += 1;
                        //重新新建模板
                        _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "normal" + ";" + "Template_Carton_Typle1_OK" );
                        WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "normal" + ";" + "Template_Carton_Typle1_OK");
                        WriteLog(Color.Green, "模板不全！" + " " + "SN:" + sn + " " + templatename);
                        Globals.sfcinfo.SignalInfo = "MuBan";
                    }
                }
                else
                {
                    //if (labelflag)//& pictureflag)
                    if (labelflag & pictureflag & comprintlabelflag)//2023/08/28新加
                    {
                        WriteLog(Color.Green, "labelflag:" + labelflag.ToString() + "pictureflag" + pictureflag.ToString() + "comprintlabelflag" + comprintlabelflag.ToString());
                        if (name != "NoTemplate")
                        {
                            WriteLog(Color.Green, "开始加载所有vpp" + " 个数：" + vppcount.ToString());

                            try
                            {
                                for (int i = 0; i < vppcount; i++)
                                {
                                    Globals.Tool[i].tool = CogSerializer.LoadObjectFromFile(Globals.Tool[i].path) as CogToolBlock;
                                    //WriteLog(Color.Green, "加载VPP：" + Globals.Tool[i].tbname);
                                }
                            }
                            catch (Exception ex)
                            {
                                WriteLog(Color.Red, ex.Message);
                                Environment.Exit(1);
                            }
                            WriteLog(Color.Green, "加载VPP结束");
                            _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "normal" + ";" + Globals.TemplateNmae );
                            WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "normal" + ";" + Globals.TemplateNmae );

                        }
                        else
                        {
                            Globals.IsTemplate = false;
                            _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                            NoTemplateCount += 1; Globals.sfcinfo.SignalInfo = "MuBan";
                            //重新新建模板
                            _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "normal" + ";" + "Template_Carton_Typle1_OK");
                            WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "normal" + ";" + "Template_Carton_Typle1_OK" );
                            WriteLog(Color.Green, "找不到对应的模板名称！" + " " + "SN:" + sn + " " + templatename);
                            socket.SendData(sn+"-NG");
                        }
                    }
                    else
                    {
                        WriteLog(Color.Green, "labelflag:" + labelflag.ToString() + "pictureflag" + pictureflag.ToString() + "comprintlabelflag" + comprintlabelflag.ToString());
                        Globals.IsTemplate = false;
                        _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                        NoTemplateCount += 1;
                        //重新新建模板
                        _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "normal" + ";" + "Template_Carton_Typle1_OK");
                        WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "normal" + ";" + "Template_Carton_Typle1_OK");
                        WriteLog(Color.Green, "模板不全！" + " " + "SN:" + sn + " " + templatename);
                        Globals.sfcinfo.SignalInfo = "MuBan";
                        socket.SendData(sn + "-NG");
                    }
                }
                #endregion
            }
            catch (Exception e)
            {

                IniTsb("", null, 0, 0, false);
                _frmDisplay.LabelDisplay(Color.Green, "", 14);
                Globals.IsTemplate = false;
                _frmDisplay.ResultDisplay(Color.Green, templatename, 8);
                NoTemplateCount += 1;
                //重新新建模板
                //_tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + "unavailable_OK");
                _tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "normal" + ";" + "Template_Carton_Typle1_OK");
                WriteLog(Color.Green, "发送信号:" + "p_readystart" + ";" + "" + ";" + "normal" + ";" + "Template_Carton_Typle1_OK");
                WriteLog(Color.Green, "模板不全！" + " " + "SN:" + sn + " " + templatename);
                WriteLog(Color.Green, "异常：" + e.Message);
                Globals.sfcinfo.SignalInfo = "MuBan";
                socket.SendData(sn + "-NG");
            }
        }
        #endregion
        #region 更新Display
        private void Display()
        {
            try
            {
                // displaycount = 4;
                switch (displaycount)
                {
                    case 1:
                        Globals._displaycount.Column = "1";
                        Globals._displaycount.Row = "1";
                        break;
                    case 2:
                        Globals._displaycount.Column = "1";
                        Globals._displaycount.Row = "2";
                        break;
                    case 3:
                        Globals._displaycount.Column = "1";
                        Globals._displaycount.Row = "3";
                        break;
                    case 4:
                        Globals._displaycount.Column = "2";
                        Globals._displaycount.Row = "2";
                        break;
                    case 5:
                        Globals._displaycount.Column = "2";
                        Globals._displaycount.Row = "3";
                        break;
                    case 6:
                        Globals._displaycount.Column = "2";
                        Globals._displaycount.Row = "3";
                        break;
                    case 7:
                        Globals._displaycount.Column = "2";
                        Globals._displaycount.Row = "4";
                        break;
                    case 8:
                        Globals._displaycount.Column = "2";
                        Globals._displaycount.Row = "4";
                        break;
                    case 9:
                        Globals._displaycount.Column = "3";
                        Globals._displaycount.Row = "3";
                        break;
                    case 10:
                        Globals._displaycount.Column = "3";
                        Globals._displaycount.Row = "4";
                        break;
                    case 11:
                        Globals._displaycount.Column = "3";
                        Globals._displaycount.Row = "4";
                        break;
                    case 12:
                        Globals._displaycount.Column = "3";
                        Globals._displaycount.Row = "4";
                        break;
                    case 13:
                        Globals._displaycount.Column = "4";
                        Globals._displaycount.Row = "4";
                        break;
                    case 14:
                        Globals._displaycount.Column = "4";
                        Globals._displaycount.Row = "4";
                        break;
                    case 15:
                        Globals._displaycount.Column = "4";
                        Globals._displaycount.Row = "4";
                        break;
                }
                _frmDisplay.InitDisplay();
                displaycount = 0;

            }
            catch
            {
                displaycount = 0;
            }
        }
        #endregion
        #region 模糊查询模板文件名
        private string SelectTemplateName(string templatename)
        {
            string path = Globals.AppNameDir + "\\Data\\产品名称.txt";
            List<string> list = TextFileRW.Read(path);
            List<string> lastlist = TextFileRW.Read(path);
            string[] splitstr1 = new string[30];
            string[] splitstr2 = new string[30];
            splitstr2 = templatename.Split("_".ToCharArray(), 20);
            for (int i = 0; i < splitstr2.Length; i++)
            {
                foreach (string str in list)
                {
                    splitstr1 = str.Split("_".ToCharArray(), 20);
                    if (!str.Contains(splitstr2[i]) || splitstr1.Length != splitstr2.Length)
                    {
                        lastlist.Remove(str);
                    }
                }
            }


            if (lastlist.Count == 1)
            {
                WriteLog(Color.Green, "templatename:" + templatename + "SearchName:" + lastlist[0]);
                return lastlist[0];
            }
            else if(lastlist.Count > 1)
            {
                try
                {
                    if (lastlist.Where(a => a.Length == templatename.Length).Count() == 1)
                    {
                        WriteLog(Color.Green, "templatename:" + templatename + "SearchName:" + lastlist.Where(a => a.Length == templatename.Length).First());
                        return lastlist.Where(a => a.Length == templatename.Length).First();
                    }
                    else
                    {
                        Globals.sfcinfo.SignalInfo = "MuBan";
                        WriteLog(Color.Green, "找不到对应的模板名称！" + templatename + " " + "SN:" + sn);
                        return "NoTemplate";
                    }
                }
                catch (Exception)
                {
                    Globals.sfcinfo.SignalInfo = "MuBan";
                    WriteLog(Color.Green, "找不到对应的模板名称！" + templatename + " " + "SN:" + sn);
                    return "NoTemplate";
                }
               
            }
            else
            {
               
                Globals.sfcinfo.SignalInfo = "MuBan";
                WriteLog(Color.Green, "找不到对应的模板名称！" + templatename + " " + "SN:" + sn);
                return "NoTemplate";


            }
        }
        #endregion

        #region 读取Dat文件
        public void ReadInfoFromFile(string filePath, ref List<string[]> list)
        {
            try
            {
                //List<string[]> list = new List<string[]>();
                // 打开文件时 一定要注意编码 也许你的那个文件并不是GBK编码的
                using (StreamReader sr = new StreamReader(filePath, Encoding.GetEncoding("GBK")))
                {
                    while (!sr.EndOfStream) //读到结尾退出
                    {
                        string temp = sr.ReadLine();
                        //将每一行拆分，分隔符就是char 数组中的字符
                        string[] strArray = temp.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        //将拆分好的string[] 存入list
                        list.Add(strArray);
                    }
                }
            }
            catch (Exception Ex)
            {
                list = null;
                //StrExInfo = filePath + "读取失败" + "\n" + Ex.Message;
            }
        }
        #endregion
        #region 更新TSB
        private void IniTsb(string tsbname, Globals.CogToolBlockDeal[] mytool, int startcount, int finishcount, bool flag)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string, Globals.CogToolBlockDeal[], int, int, bool>(IniTsb), new object[] { tsbname, mytool, startcount, finishcount, flag });
                return;
            }
            if (flag)
            {
                ToolStripMenuItem tb = new ToolStripMenuItem();
                tb.Text = tsbname;
                for (int i = 0; i < finishcount; i++)
                {
                    tb.DropDownItems.Add(mytool[i + startcount].tbname);
                    tb.DropDownItems[i].Tag = i + startcount;
                    tb.DropDownItems[i].Click += new EventHandler(OpenVpp);
                }
                this.tsbVpp.DropDownItems.Add(tb);

            }
            else
            {
                this.tsbVpp.DropDownItems.Clear();
            }
        }
        private void OpenVpp(object sender, EventArgs e)
        {
            try
            {
                ToolStripMenuItem item = (ToolStripMenuItem)sender;
                int index = (int)item.Tag;
                Globals.CogToolBlockDeal tool = new Globals.CogToolBlockDeal();
                tool.cameranumber = Globals.Tool[index].cameranumber;
                tool.Inspect = Globals.Tool[index].Inspect;
                tool.path = Globals.Tool[index].path;
                tool.pointindex = Globals.Tool[index].pointindex;
                tool.result = Globals.Tool[index].result;
                tool.tbname = Globals.Tool[index].tbname;
                tool.tool = Cognex.VisionPro.CogSerializer.LoadObjectFromFile(tool.path) as CogToolBlock;
                //if (tool.tbname != vproParam_one[index].tbname)
                //{
                //    MessageBox.Show(tool.tbname+" "+ vproParam_one[index].tbname+ " "+ index.ToString());
                //}
                //else
                //{
                //    MessageBox.Show(tool.tbname + " " + vproParam_one[index].tbname + " " + index.ToString());
                //}
                tool.tool.Inputs["InputImage"].Value = vproParam_one[index].myimage;
                //ToolOpen(Globals.Tool[index]);
                ToolOpen(tool);
            }
            catch
            {
            }
        }
        #endregion
        #region 通讯处理

        private bool CheckServerOn(IServer server)
        {
            return server.IsServerOn;
        }
        private void StopClient()
        {
            try
            {
                this.tsb9001.BackColor = Color.Red;
                this.tsb1024.BackColor = Color.Red;
                this.tsonline.BackColor = Color.Red;
                Globals.IsOnLine = false;
                _tcpMotionServer.DataReceived -= _tcpMotionServer_DataReceived;
                _tcpMotionServer.Dispose();
                _tcpMotionServer = null;

                if (m_barcodeThread != null)
                    m_barcodeThread.Abort();
                if (m_barcodeSocket != null)
                {
                    m_barcodeSocket.Close();
                }
                WriteLog(Color.Red, "断开联机");


            }
            catch (Exception ex)
            {
                Log.WriteLog("停止通信出现错误：" + ex.Message);
                WriteLog(Color.Red, "停止通信出现错误：" + ex.Message);



            }
            finally
            {
                ShowOnline(false);
                // Change to listen mode
            }

        }
        private void ShowOnline(bool s)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<bool>(ShowOnline), new object[] { s });
                return;
            }
            this.tsbOnline.Checked = s;
        }
        #endregion



        # region 视觉配置菜单

        private void ToolOpen(Globals.CogToolBlockDeal cogtol)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action<Globals.CogToolBlockDeal>(ToolOpen), new object[] { cogtol });
                    return;
                }
                Cursor.Current = Cursors.WaitCursor;
                if (_frmToolblock != null)
                {
                    if (ExistsMdiChildrenInstance(this._frmToolblock.Name))
                    {
                        this._frmToolblock.Close();
                        this._frmToolblock.Dispose();
                    }
                }
                FormChildToolBlockEdit frmToolblock = new FormChildToolBlockEdit(cogtol);
                this._frmToolblock = frmToolblock;
                this._frmToolblock.MdiParent = this;
                this._frmToolblock.Dock = DockStyle.Fill;
                this._frmToolblock.Show();
                Cursor.Current = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                Log.WriteLog("打开视觉配置菜单出现错误：" + ex.Message);

            }
        }
        private void OpenCameraTool(Globals.CogCamerakDeal cameratool)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                if (_frmToolblock != null)
                {
                    if (ExistsMdiChildrenInstance(this._frmToolblock.Name))
                    {
                        this._frmToolblock.Close();
                        this._frmToolblock.Dispose();
                    }
                }
                FormCamera frmcamera = new FormCamera(cameratool);
                this._frmcamera = frmcamera;
                this._frmcamera.MdiParent = this;
                this._frmcamera.Dock = DockStyle.Fill;
                this._frmcamera.Show();
                Cursor.Current = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                Log.WriteLog("打开相机配置菜单出现错误：" + ex.Message);

            }
        }
        # endregion
        # region 查看图像器菜单
        private void tsbRun_Click(object sender, EventArgs e)
        {

            try
            {
                string fileName = string.Empty;
                string filepath = string.Empty;
                if (Ini.Config.selectimageindex == "1")
                    filepath = Ini.Config.ImagePathOK;
                else
                    filepath = Ini.Config.ImagePathNG;
                string path = filepath + "\\" + DateTime.Now.ToString("yyyyMMdd");
                if (!Directory.Exists(path))
                {
                    MessageBox.Show("无当天图像文件夹！");
                    return;
                }
                DirectoryInfo theFolder = new DirectoryInfo(path);
                FileInfo[] theFolderName = theFolder.GetFiles();
                fileName = theFolderName.Last().ToString();
                if (fileName == "")
                {
                    MessageBox.Show("无图像！");
                    return;
                }
                System.Diagnostics.Process process = new System.Diagnostics.Process();//建立新的系统进程,图片查看器

                //设置文件名，此处为图片的真实路径+文件名
                process.StartInfo.FileName = theFolder + "\\" + fileName;
                //此为关键部分。设置进程运行参数，此时为最大化窗口显示图片
                process.StartInfo.Arguments = "rundll32.exe C://WINDOWS//system32//shimgvw.dll,ImageView_Fullscreen";
                //此项为是否使用Shell执行程序，因系统默认为true，此项也可不设，但若设置必须为true
                process.StartInfo.UseShellExecute = true;
                //此处可以更改进程所打开窗体的显示样式，可以不设
                process.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
                process.Start();
                process.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("查看图像出现错误！");
                Log.WriteLog("查看图像出现错误！" + ex.Message);

            }
        }
        # endregion
        # region 更新状态栏
        public void UpdateStatusMsg(string text)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new ShowMsg(UpdateStatusMsg), new object[] { text });
            }
            else
            {
                this.slTime.Text = text;
            }
        }
        # endregion
        # region 检测子窗体是否存在
        private bool ExistsMdiChildrenInstance(string mdiChildrenClassName)
        {
            foreach (Form childForm in this.MdiChildren)
            {
                if (mdiChildrenClassName == childForm.Name)
                {
                    //childForm.Activate();
                    return true;
                }
            }

            return false;
        }
        # endregion
        # region 检测注册信息


        private void timer1_Tick(object sender, EventArgs e)
        {

        }




        # endregion
        # region 窗体关闭

        private void FormMainFrame_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("确定退出应用软件吗？", "退出确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly))
            {
                this.FormClosing -= new FormClosingEventHandler(this.FormMainFrame_FormClosing);
                if (_frmDisplay != null)
                    _frmDisplay.Dispose();
                if (_frmSetting != null)
                    _frmSetting.Dispose();
                if (_frmToolblock != null)
                    _frmToolblock.Dispose();
                _ini.Config.TotalCount = TotalCount.ToString();
                _ini.Config.OKCount = OKCount.ToString();
                _ini.Config.FailCount = FailCount.ToString();
                _ini.Config.ByPassCount = ByPassCount.ToString();
                _ini.Config.OOBCount = OOBCount.ToString();
                _ini.Config.NoTemplateCount = NoTemplateCount.ToString();
                _ini.WriteConfigSection();
            }
            else
            {
                e.Cancel = true;
            }


        }
        # endregion
        # region 窗体第一次显示

        private void FormMainFrame_Shown(object sender, EventArgs e)
        {

            if (_ini.Communication.DefaultOnline == "1")
            {
                tsbOnline.Checked = true;
            }
            else
            {
                tsbOnline.Checked = false;
            }
            //StopClient();
        }

        # endregion

        #region 打开结果文件
        private void tsbHistoryRecords_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(Globals.AppNameDir + "ResultFile");
        }
        #endregion
        #region 视觉配置

        private void VPP1_Click(object sender, EventArgs e)
        {
            OpenCameraTool(Globals.Cameras[0]);
        }

        private void VPP2_Click(object sender, EventArgs e)
        {
            OpenCameraTool(Globals.Cameras[1]);
        }
        private void vPP3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenCameraTool(Globals.Cameras[2]);
        }
        private void vpp4ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenCameraTool(Globals.Cameras[3]);
        }
        #endregion

        #region Displaymessage and Log
        private void WriteLog(Color color, string message)
        {
            _frmDisplay.MessageShow(color, message);
            Log.WriteLog(message);

        }
        #endregion
        /// <summary>
        /// 复位操作
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            m_readBarcodeQueue.Enqueue("1S20L90022MZR90QD0P1");
            if (_tcpMotionServer.client != null)
            {

                //_tcpMotionServer.Send(_tcpMotionServer.client, "p_readystart" + ";" + "" + ";" + "bypass" + ";" + Globals.TemplateNmae + "\r\n");
            }

            m_readBarcodeQueue.Clear();
            mydata.Clear();
            _frmDisplay.ClearMesage(Color.Green, "");
            _frmDisplay.LabelDisplay(Color.Green, "",16);
            // myimagequeue.LabelDisplay
        }



        private void tsbEditTemplate_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                string FilePaths = string.Empty;
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    FilePaths = openFileDialog1.FileName;
                }
                Globals.Tool[100].path = FilePaths;
                Globals.Tool[100].tool = CogSerializer.LoadObjectFromFile(FilePaths) as CogToolBlock;
                ToolOpen(Globals.Tool[100]);
                Cursor.Current = Cursors.Arrow;
            }
            catch
            {
            }
        }

        private void tsbNewTemplate_Click(object sender, EventArgs e)
        {

            Cursor.Current = Cursors.WaitCursor;
            FormNewTemplate frmNewTemplate = new FormNewTemplate();
            frmNewTemplate.MdiParent = this;
            frmNewTemplate.Dock = DockStyle.Fill;
            frmNewTemplate.Show();
            Cursor.Current = Cursors.Arrow;
        }

        private void tsbVpp_ButtonClick(object sender, EventArgs e)
        {
            
        }

        
    }
}
