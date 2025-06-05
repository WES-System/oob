using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DCCK_Vision;
using System.IO;
using Cognex.VisionPro;
using Cognex.VisionPro.ToolBlock;
using Cognex.VisionPro.ToolGroup;
using Cognex.VisionPro.CalibFix;
using System.Threading;
namespace DCCK_Vision
{
    public partial class FormChildSetting : Form
    {
        #region field
        string model = string.Empty;
      

        private FormMainFrame _mdiParent;
        private IniFile _iniFile;
        private IniFile _iniFile2;

        #endregion




        public FormChildSetting(FormMainFrame mdiParent,IniFile iniFile,IniFile iniFile2 )
        {
            InitializeComponent();
            this._mdiParent = mdiParent;
            this._iniFile = iniFile;
            this._iniFile2 = iniFile2;
            InitUI();
        }

        public void LoadForm()
        {
           
            this.tabControl1.SelectedIndex = 0;
            //ini config section
            if (_iniFile.Config.LogEnable != "0")
                { this.chkLogEnable.Checked = true; }
            else
                { this.chkLogEnable.Checked = false; }
            if (_iniFile.Config.ByPass != "0")
            { this.cbByPass.Checked = true; }

            if (_iniFile.Config.SaveImage != "0")
                { this.chkSaveImage.Checked = true; }
            else
                { this.chkSaveImage.Checked = false; }
            if (_iniFile.Config.SaveOKImage != "0")
            { this.cbSaveOKImage .Checked = true; }
            else
            { this.cbSaveOKImage.Checked = false; }
            if (_iniFile.Config.SaveNGImage != "0")
            { this.cbSaveNGImage.Checked = true; }
            else
            { this.cbSaveNGImage.Checked = false; }
            

            if (_iniFile.Config.okflag == "1")
            {
                cbok.Checked = true;
            }
            else
            {
                cbok.Checked = false;
            }
            if (_iniFile.Config.ismessagebox == "1")
            {
                checkBox1.Checked = true;
            }
            else
            {
                checkBox1.Checked = false;
            }
            this.txtIP.Text = _iniFile.Ethernet.MotionIP;
            this.txtPort.Text = _iniFile.Ethernet.MotionPort;
            this.txtIP2.Text = _iniFile.Ethernet.OPIP ;
            this.txtPort2.Text = _iniFile.Ethernet.OPPort;
            this.txttime.Text = _iniFile.Config.time;
            this.txtImageName.Text = _iniFile.Config.picture;
            #region parameter
            this.comboRecordIndex.Text = _iniFile.Config.RecordIndex;
            this.comboRecordIndex2.Text = _iniFile.Config.RecordIndex2;
            this.txtPath.Text = _iniFile.Config.ImagePathOK;
            this.NGpath.Text = _iniFile.Config.ImagePathNG;
            this.TuBiaoPath.Text = _iniFile.Config.ImagePathTuBiao;
            #endregion
          
           
        }

        private void FormChildSetting_Load(object sender, EventArgs e)
        {
           //
        }

        private void InitUI()
        {
            #region  ini RecordeIndex
            if (comboRecordIndex.Items.Count != 0)
                comboRecordIndex.Items.Clear();
            comboRecordIndex2.Items.Clear();
          
            for (int i = 0; i < 8; i++)
            {
                comboRecordIndex.Items.Add(i);
                comboRecordIndex2.Items.Add(i);
              
            }
            #endregion
        }

        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            Brush textBrush;

            // Get the item from the collection.
            TabPage tabPage = tabControl1.TabPages[e.Index];

            // Get the real bounds for the tab rectangle.
            Rectangle tabBounds = tabControl1.GetTabRect(e.Index);

            if (e.State == DrawItemState.Selected)
            {

                // Draw a different background color, and don't paint a focus rectangle.
                textBrush = new SolidBrush(Color.Red);
                g.FillRectangle(Brushes.Gray, e.Bounds);
            }
            else
            {
                textBrush = new System.Drawing.SolidBrush(e.ForeColor);
                e.DrawBackground();
            }

            // Use our own font.
            Font tabFont = new Font("Arial", (float)20.0, FontStyle.Bold, GraphicsUnit.Pixel);

            // Draw string. Center the text.
            StringFormat stringFlags = new StringFormat();
            stringFlags.Alignment = StringAlignment.Center;
            stringFlags.LineAlignment = StringAlignment.Center;
            g.DrawString(tabPage.Text, tabFont, textBrush, tabBounds, new StringFormat(stringFlags));
        }

        private void btnConfigSave_Click(object sender, EventArgs e)
        {
            bool saveImg = this.chkSaveImage.Checked;
            bool saveOKImg = this.cbSaveOKImage .Checked;
            bool saveNGImg = this.cbSaveNGImage .Checked;
            bool logEnabled = this.chkLogEnable.Checked;
            _iniFile.Ethernet.MotionIP = this.txtIP.Text;
            _iniFile.Ethernet.MotionPort = this.txtPort.Text;
            _iniFile.Ethernet.OPIP = this.txtIP2.Text;
            _iniFile.Ethernet.OPPort = this.txtPort2.Text;
            string recordNo = this.comboRecordIndex.Text;
            string recordNo2 = this.comboRecordIndex2.Text;
          
            if (saveImg)
                _iniFile.Config.SaveImage = "1";
            else
                _iniFile.Config.SaveImage = "0";
            if (saveOKImg)
                _iniFile.Config.SaveOKImage = "1";
            else
                _iniFile.Config.SaveOKImage = "0";
            if (saveNGImg)
                _iniFile.Config.SaveNGImage = "1";
            else
                _iniFile.Config.SaveNGImage = "0";
            if (logEnabled)
                _iniFile.Config.LogEnable = "1";
            else
                _iniFile.Config.LogEnable = "0";


            if (cbByPass.Checked)
            {
                _iniFile.Config.ByPass = "1";
            }
            else
            {
                _iniFile.Config.ByPass = "0";
            }
            if (cbok.Checked)
            {
                _iniFile.Config.okflag = "1";
            }
            else
            {
                _iniFile.Config.okflag = "0";
            }
            if (checkBox1.Checked)
            {
                _iniFile.Config.ismessagebox = "1";
            }
            else
            {
                _iniFile.Config.ismessagebox = "0";
            }

            _iniFile.Config.time = this.txttime.Text;
            _iniFile.Config.RecordIndex = recordNo;
            _iniFile.Config.RecordIndex2 = recordNo2;
           
            _iniFile.Config.ImagePathOK = this.txtPath.Text;
            _iniFile.Config.ImagePathNG = this.NGpath.Text;
            _iniFile.Config.ImagePathTuBiao = this.TuBiaoPath.Text;
            _iniFile.Config.picture = this.txtImageName.Text;
            try
            {
                Globals.time = int.Parse(_iniFile.Config.time);
            }
            catch (Exception ex)
            {
                Globals.time = 0;
                MessageBox.Show(ex.Message);
            }
            _iniFile.WriteConfigSection();
            _iniFile.WriteCommunicationSection();
            _iniFile.WriteEtherNetSection();
            MessageBox.Show("保存成功！");
                
          }

        private string RestructString(string text)
        {
            string result = string.Empty;
            byte[] bytes = System.Text.Encoding.ASCII.GetBytes(text);
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                sb.Append((bytes[i]).ToString("x2"));
                sb.Append((bytes[bytes.Length - i - 1]).ToString("x2"));
            }
            result = sb.ToString();


            return result;
        }

        //converts a hex string to a byte array
        private byte[] HexStringToByte(string hex)
        {
            byte[] r = new byte[hex.Length / 2];
            for (int i = 0; i < hex.Length - 1; i += 2)
            {
                byte a = GetHex(hex[i]);
                byte b = GetHex(hex[i + 1]);
                r[i / 2] = (byte)(a * 16 + b);
            }
            return r;
        }

        //converts a single hex character to it's decimal value
        private byte GetHex(char x)
        {
            if (x <= '9' && x >= '0')
            {
                return (byte)(x - '0');
            }
            else if (x <= 'z' && x >= 'a')
            {
                return (byte)(x - 'a' + 10);
            }
            else if (x <= 'Z' && x >= 'A')
            {
                return (byte)(x - 'A' + 10);
            }
            return 0;
        }

        private string GetId(byte[] bytes)
        {
            string result = string.Empty;

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < bytes.Length; i += 2)
            {
                sb.Append(Convert.ToChar(bytes[i]));
                //sb.Append((bytes[bytes.Length - i - 1]).ToString("x2"));
            }
            result = sb.ToString();
            return result;
        }

   
        private void btnSelectPath_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    this.txtPath.Text = fbd.SelectedPath;
                }
            }
        }

        private void btnNG_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    this.NGpath.Text = fbd.SelectedPath;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    this.TuBiaoPath .Text = fbd.SelectedPath;
                }
            }
        }
    }
}
