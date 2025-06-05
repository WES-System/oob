using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Cognex.VisionPro;
using Cognex.VisionPro.ToolBlock;
using System.IO;
using Cognex.VisionPro.ImageFile;
using Cognex.VisionPro.ImageProcessing;
using Cognex.VisionPro.CalibFix;
namespace DCCK_Vision
{
    public partial class FormNewTemplate : Form
    {

    
        bool[] _label = new bool[50];

        bool[] _plabelfalg = new bool[50];
  
        private CogToolBlock tb;
        CogImage8Grey myimage;
     
     

        public FormNewTemplate()
        {
            InitializeComponent();
        }


        private void FormNewTemplate_Load(object sender, EventArgs e)
        {
            DisplayBox(Globals.AppNameDir + "\\Data\\Label名称.txt", cbLabelName );
            DisplayBox(Globals.AppNameDir + "\\Data\\建模种类.txt", cbTyple);
            DisplayBox(Globals.AppNameDir + "\\Data\\LabelTyple.txt", cbLabelTyple);
            DisplayBox(Globals.AppNameDir + "\\Data\\箱子料号.txt", cbBoxName);
            string path = string.Empty;
            path = Application.StartupPath + "\\products\\comtemplate\\" + "ComTemplate.vpp";
            if (File.Exists(path))
            {
                tb = CogSerializer.LoadObjectFromFile(path) as CogToolBlock;
                this.cogToolBlockEditV21.Subject = tb;
            }
            else
            {

                MessageBox.Show("路径不存在！");
            }
        }
        public void SMessageShow(string text)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(SMessageShow), new object[] {text });
                return;
            }
            //this.listBox1.ForeColor = c;
            this.listBox1.Items.Add(text);
            this.listBox1.TopIndex = this.listBox1.Items.Count - 1;
        }
        private void DisplayBox(string path, ComboBox box)
        {
            List<string> list = TextFileRW.Read(path);
            box.Items.Clear();
            if (list.Count > 0)
            {
                foreach (string str in list)
                    box.Items.Add(str);
            }

            if (box.Items.Count > 0)
                box.SelectedIndex = 0;
            else
                box.Text = "";
        }

        private void DisplayLastBox(string path, ComboBox box)
        {
            List<string> list = TextFileRW.Read(path);
            box.Items.Clear();
            if (list.Count > 0)
            {
                box.Items.Add(list[list.Count - 1]);
                box.Text = list[list.Count - 1];
            }
        }
        private void WriteBoxtext(string name,string path)
        {
            List<string> list = TextFileRW.Read(path);
            string data = string.Empty;
            foreach (string str1 in list)
            {
                if (data == "")
                {
                    data = str1;
                }
                else
                {
                    data += "*" + str1;
                }
            }
            TextFileRW.Write(path, data);
        }
        private void WriteBoxtext(List<string> list)
        {
            string data = string.Empty;
            foreach (string str1 in list)
            {
                if (data == "")
                {
                    data = str1;
                }
                else
                {
                    data += "*" + str1;
                }
            }
            TextFileRW.Write(Globals.AppNameDir + "Data\\产品类型.txt", data);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }
        private CogImage8Grey OpenImage()
        {
            try
            {
                string ImageFilePaths = string.Empty;
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    ImageFilePaths = openFileDialog1.FileName;
                }
                CogImageFileTool ImageFile = new CogImageFileTool();
                CogImage8Grey Image;
                ImageFile.Operator.Open(ImageFilePaths, CogImageFileModeConstants.Read);
                ImageFile.Run();
                CogImageConvertTool myimageconvert = new CogImageConvertTool();
                myimageconvert.InputImage = ImageFile.OutputImage;
                myimageconvert.Run();
                Image = (CogImage8Grey)myimageconvert.OutputImage;
                ImageFile.Dispose();
                return Image;
            }
            catch
            {
                return null;
            }
        }
        private void SaveImage(string path,string name)
        {

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            else
            {
                if (File.Exists(path + "\\" + name))
                {
                    if (MessageBox.Show("已存在图形文件，是否覆盖?", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.Cancel)
                    {
                        return;
                    }
                    else
                    {
                        File.Delete(path + "\\" + name);
                    }
                }
            }
            CogImageFileTool cogImageFile = new CogImageFileTool();
            cogImageFile.InputImage = cogRecordDisplay1.Image;
            cogImageFile.Operator.Open(path + "\\" + name, CogImageFileModeConstants.Write);
            cogImageFile.Run();
            cogImageFile.Dispose();
        }
        private void SaveDat(string path,string name)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            else
            {
                if (File.Exists(path + "\\"+name))
                {
                    if (MessageBox.Show("已存在数据文件，是否覆盖?", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Error) == DialogResult.Cancel)
                    {
                        return;
                    }
                    else
                    {
                        File.Delete(path + "\\" + name);
                    }
                }
            }
           
            List<string[]> list = CreateList();
            WriteInfoToFile(path + "\\" + name, list);
        }
        private List<string[]> CreateList()
        {
            List<string[]> list = new List<string[]>();
            
            string[] strArray = new string[] {cbLabelSn.Text, cbCameraIndex.Text,cbPhotopPosition .Text};
            list.Add(strArray);
            return list;
        }
        public void WriteInfoToFile(string strFilePath, List<string[]> list)
        {
            // 打开文件时 一定要注意编码 也许你的那个文件并不是GBK编码的
            using (StreamWriter sw = new StreamWriter(strFilePath, false, Encoding.GetEncoding("GBK")))
            {
                //一个string[] 是一行 ，一行中以tab键分隔
                foreach (string[] strArray in list)
                {
                    string line = string.Empty;
                    foreach (string temp in strArray)
                    {
                        if (!string.IsNullOrEmpty(temp))
                        {
                            line += temp + ",";
                        }
                    }
                    sw.WriteLine(line);
                }
            }
        }
        private void SaveVpp(string path,string name)
        {
          //  ((CogFixtureTool)this.tb.Tools["CogFixtureTool1"]).RunParams.FixturedSpaceName = name;
            txtVppPath.Text = path + "\\" + name;
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            CogSerializer.SaveObjectToFile(tb, path+"\\"+name);
        }
        private void btnTakePicture_Click(object sender, EventArgs e)
        {
            //switch (PictureFlag)
            //{
            //    case 0:
            //        Globals.Cameras[Convert.ToInt16(cbCameraIndex.Text)].tool.Run();
            //        myimage = (CogImage8Grey)Globals.Cameras[Convert.ToInt16(cbCameraIndex.Text)].tool.OutputImage;
            //        cogRecordDisplay1.Image = myimage;
            //        cogRecordDisplay1.Fit();
            //        //myimage=
            //        break;
            //    case 1:
            //       myimage= OpenImage();
            //        if (myimage != null)
            //        {
            //            cogRecordDisplay1.Image = myimage;
            //            cogRecordDisplay1.Fit();

            //        }
            //        break;
            //}
           
        }
        private void btnRun_Click(object sender, EventArgs e)
        {
            try
            {
                if (myimage != null)
                {
                    tb.Inputs["InputImage"].Value = myimage;
                    tb.Run();
                }
                else
                {
                    SMessageShow("图片为空，请重新取图！");
                }


            }
            catch
            {
                SMessageShow("运行视觉文件出现错误，请检查！");
            }
        }
        private void btnSaveData_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                string path = string.Empty ;
                string vppname = string.Empty;
                System.IO.StreamWriter sw = null;
                if (cbTyple.Text != "")//建模种类
                {
                    if (cbBoxName.Text != "")//箱子料号
                    {
                        if (cbLabelName.Text != "")//ｌａｂｅｌ名称
                        {
                            switch (cbTyple.Text)
                            {
                                case "Label":
                                case "JIAODAI":
                                        path = Application.StartupPath + "\\Products\\" + cbBoxName.Text + "\\" + cbLabelName.Text;
                                    break;
                                default:
                                    path = Application.StartupPath + "\\Products\\" + cbBoxName.Text + "\\"+cbTyple .Text +"\\" + cbLabelName.Text;
                                          
                                    break;
                            }
                            if (cbLabelSn.Text != "")//Ｌａｂｅｌ料号
                            {
                                if (cbCameraIndex.Text != "" & cbPhotopPosition.Text != "" & textBox1.Text != "")
                                {
                                    if (cbTemplateMode.Text == "固定位置建模")
                                    {
                                        if (cbLabelTyple.Text != "")//cbLabelTyple
                                        {
                                            vppname = cbLabelTyple.Text + "@PrintLabel" + "_" + cbCameraIndex.Text + "_" + cbPhotopPosition.Text;
                                        }
                                        else
                                        {
                                            SMessageShow("固定位置建模必须选择LabelTyple!");
                                            return;
                                        }

                                    }
                                    else
                                    {
                                        if (cbLabelName.Text == "JIAODAI")
                                        {
                                            vppname = "JIAODAI" + "_" + cbCameraIndex.Text + "_" + cbPhotopPosition.Text;
                                        }
                                        else if (cbLabelName.Text == "TUBIAO")
                                        {
                                            vppname = cbLabelSn.Text + "_" + cbCameraIndex.Text + "_" + cbPhotopPosition.Text;

                                        }
                                        else
                                        {
                                            vppname =cbLabelTyple.Text+"@"+ cbLabelSn.Text + "_" + cbCameraIndex.Text + "_" + cbPhotopPosition.Text;
                                        }
                                    }
                                    SaveVpp(path, vppname + ".vpp");
                                    SMessageShow(vppname + "模板生成成功");
                                    string ExposurePath = Application.StartupPath + "\\Parameter\\" + cbBoxName.Text;
                                    if (Directory.Exists(ExposurePath))
                                    {
                                        if (File.Exists(ExposurePath + "\\" + "Exposure.txt"))
                                        {
                                            string laststr = cbCameraIndex.Text + "_" + cbPhotopPosition.Text + "_" + textBox1.Text;
                                            bool s = false;
                                            string txtdata = "";
                                            List<string> list = TextFileRW.Read(ExposurePath + "\\" + "Exposure.txt");
                                            foreach (string str in list)
                                            {
                                                if (txtdata == "")
                                                {
                                                    txtdata = str;
                                                }
                                                else
                                                {
                                                    txtdata += "*" + str;
                                                }

                                            }
                                            foreach (string str in list)
                                            {
                                                if (str == laststr)
                                                {
                                                    s = true;
                                                    break;
                                                }

                                            }
                                            if (!s)
                                            {
                                                if (txtdata == "")
                                                {
                                                    txtdata = laststr;
                                                }
                                                else
                                                {
                                                    txtdata += "*" + laststr;
                                                }

                                                WriteBoxtext(ExposurePath + "\\" + "Exposure.txt", txtdata);
                                            }


                                        }
                                        else
                                        {

                                            using (sw = System.IO.File.AppendText(ExposurePath + "\\" + "Exposure.txt"))
                                            {
                                            }
                                            string laststr = cbCameraIndex.Text + "_" + cbPhotopPosition.Text + "_" + textBox1.Text;
                                            bool s = false;
                                            string txtdata = "";
                                            List<string> list = TextFileRW.Read(ExposurePath + "\\" + "Exposure.txt");
                                            foreach (string str in list)
                                            {
                                                if (txtdata == "")
                                                {
                                                    txtdata = str;
                                                }
                                                else
                                                {
                                                    txtdata += "*" + str;
                                                }

                                            }
                                            foreach (string str in list)
                                            {
                                                if (str == laststr)
                                                {
                                                    s = true;
                                                    break;
                                                }

                                            }
                                            if (!s)
                                            {
                                                if (txtdata == "")
                                                {
                                                    txtdata = laststr;
                                                }
                                                else
                                                {
                                                    txtdata += "*" + laststr;
                                                }

                                                WriteBoxtext(ExposurePath + "\\" + "Exposure.txt", txtdata);
                                            }

                                        }
                                    }
                                    else
                                    {
                                        SMessageShow("参数文件夹中机种文件夹不存在！");
                                        MessageBox.Show("参数文件夹中机种文件夹不存在！");
                                    }
                                }
                                else
                                {
                                    SMessageShow("相机序号或拍照位置或曝光值为空！");
                                    return;
                                }
                            }
                            else
                            {
                                SMessageShow("料号为空！");
                                return;
                            }
                        }
                        else
                        {
                            SMessageShow("Label名称为空！");
                        }
                    }
                    else
                    {
                        SMessageShow("箱体料号为空！");
                    }

                }
                else
                {
                    SMessageShow("建模种类为空！");
                }
                tb = CogSerializer.LoadObjectFromFile(Application.StartupPath + "\\Products\\ComTemplate\\ComTemplate.vpp") as CogToolBlock;
                this.cogToolBlockEditV21.Subject = tb;
                cbCameraIndex.SelectedIndex = -1;
                cbPhotopPosition.SelectedIndex = -1;
                cbLabelTyple.SelectedIndex = -1;
                MessageBox.Show("保存成功！");
                Cursor.Current = Cursors.Arrow;

            }
            catch(Exception ex)
            {
                MessageBox.Show("保存失败："+ex.Message );
            }
        }
        private void cbOpenImage_CheckedChanged(object sender, EventArgs e)
        {
            if (cbOpenImage.Checked)
            {
                myimage = OpenImage();
                if (myimage != null)
                {
                    cogRecordDisplay1.Image = myimage;
                    cogRecordDisplay1.Fit();
                }
                cbOpenImage.Text = "仿真取像中";
                SMessageShow("仿真取像中");
            }
            else
            {
                Globals.Cameras[Convert.ToInt16(cbCameraIndex.Text)].tool.Run();
                myimage = (CogImage8Grey)Globals.Cameras[Convert.ToInt16(cbCameraIndex.Text)].tool.OutputImage;
                cogRecordDisplay1.Image = myimage;
                cogRecordDisplay1.Fit();
                cbOpenImage.Text = "相机取像中";
            }
        }
        private void FormNewTemplate_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("确定退出应用软件吗？", "退出确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly))
            {
                this.FormClosing -= new FormClosingEventHandler(this.FormNewTemplate_FormClosing);
            }
            else
            {
                e.Cancel = true;
            }
        }
        private void OpenTemplate_Click(object sender, EventArgs e)
        {
            string COMpath = string.Empty;
            COMpath = Application.StartupPath + "\\products\\comtemplate\\" + "ComTemplate.vpp";
            if (File.Exists(COMpath))
            {
                tb = CogSerializer.LoadObjectFromFile(COMpath) as CogToolBlock;
                this.cogToolBlockEditV21.Subject = tb;
            }
            else
            {

                MessageBox.Show("路径不存在！");
            }
        }

        private void cbTemplateMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            //switch (cbTemplateMode.Text )
            //{
            //    case "纯变量建模":
            //        break;
            //        case "图标建模"
            //        break;
            //        case "固定位置建模":
            //        break;
                    
            //}
        }

        private void cbTyple_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cbLabelName.Items.Clear();
        }

        private void cbLabelName_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbLabelSn.Items.Clear();
            string path = Application.StartupPath+"\\Parameter\\";
            switch (cbTyple.Text)
            {
               
                case "TUBIAO":
                    if (cbBoxName.Text != "")
                    {
                        if (Directory.Exists(path + "\\" + cbBoxName.Text + "\\" + cbTyple.Text))
                        {
                            if (cbLabelName.Text != "")
                            {
                                if (Directory.Exists(path + "\\" + cbBoxName.Text + "\\" + cbTyple.Text + "\\" + cbLabelName.Text))
                                {
                                    if (File.Exists(path + "\\" + cbBoxName.Text + "\\" + cbTyple.Text + "\\" + cbLabelName.Text + "\\" + cbLabelName.Text + ".txt"))
                                    {
                                        DisplayBox(path + "\\" + cbBoxName.Text + "\\" + cbTyple.Text + "\\" + cbLabelName.Text + "\\" + cbLabelName.Text + ".txt", cbLabelSn);
                                    }
                                    else
                                    {
                                        System.IO.StreamWriter sw = null;
                                        using (sw = System.IO.File.AppendText(path + "\\" + cbBoxName.Text + "\\" + cbTyple.Text + "\\" + cbLabelName.Text + "\\" + cbLabelName.Text + ".txt"))
                                        {
                                        }
                                    }
                                }
                                else
                                {
                                    Directory.CreateDirectory(path + "\\" + cbBoxName.Text + "\\" + cbTyple.Text + "\\" + cbLabelName.Text);
                                }
                            }

                        }
                        else
                        {
                            Directory.CreateDirectory(path  + "\\" + cbBoxName.Text+ "\\" + cbTyple.Text);
                        }

                    }
                    break;
                default:
                    if (cbBoxName.Text != "")
                    {
                        if (Directory.Exists(path + cbBoxName.Text))
                        {
                            if (cbLabelName.Text != "")
                            {
                                if (Directory.Exists(path + cbBoxName.Text + "\\" + cbLabelName.Text))
                                {
                                    if (File.Exists(path + cbBoxName.Text + "\\" + cbLabelName.Text + "\\" + cbLabelName.Text + ".txt"))
                                    {
                                        DisplayBox(path + cbBoxName.Text + "\\" + cbLabelName.Text + "\\" + cbLabelName.Text + ".txt", cbLabelSn);
                                    }
                                    else
                                    {
                                        System.IO.StreamWriter sw = null;
                                        using (sw = System.IO.File.AppendText(path + cbBoxName.Text + "\\" + cbLabelName.Text + "\\" + cbLabelName.Text + ".txt"))
                                        {
                                        }
                                    }
                                }
                                else
                                {
                                    Directory.CreateDirectory(path + cbBoxName.Text + "\\" + cbLabelName.Text);
                                }
                            }

                        }
                        else
                        {
                            Directory.CreateDirectory(path + cbBoxName.Text);
                        }

                    }
                    break;
                   
            }
        }

        private void cbLabelSn_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void llChangeLabelTyple_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string path = Application.StartupPath + "\\Data\\";
            FrmCombox frm = new FrmCombox("Label名称设置", path + "\\" + "Label名称.txt");
            frm.ShowDialog();
            DisplayBox( path + "\\" + "Label名称.txt", cbLabelName);
        }

        private void llChangeResult_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            string path = Application.StartupPath + "\\Parameter\\";
            FrmCombox frm;
            if (cbTyple.Text != "")
            {
                if (cbBoxName.Text != "")
                {
                    if (cbLabelName.Text != "")
                    {
                        switch (cbTyple.Text)
                        {
                            case "JIAODAI":
                            case "TUBIAO":
                                frm = new FrmCombox("Label料号设置", path + "\\" + cbBoxName.Text + "\\" + cbTyple.Text + "\\" + cbLabelName.Text + "\\" + cbLabelName.Text + ".txt");
                                frm.ShowDialog();
                                DisplayBox(path  + cbBoxName.Text + "\\" + cbTyple.Text + "\\" + cbLabelName.Text + "\\" + cbLabelName.Text + ".txt", cbLabelSn);
                                break;
                            default:
                                frm = new FrmCombox("Label料号设置", path + "\\" + cbBoxName.Text + "\\" + cbLabelName.Text + "\\" + cbLabelName.Text + ".txt");
                                frm.ShowDialog();
                                DisplayBox(path  + cbBoxName.Text + "\\" + cbLabelName.Text + "\\" + cbLabelName.Text + ".txt", cbLabelSn);
                                break;
                        }
                    }
                    else
                    {
                        SMessageShow("Label名称为空！");
                    }
                }
                else
                {
                    SMessageShow("箱体料号为空！");
                }

            }
            else
            {
                SMessageShow("建模种类为空！");
            }
           
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string path = Application.StartupPath + "\\Data\\";
            FrmCombox frm = new FrmCombox("LabelTyple设置", path + "\\" + "LabelTyple.txt");
            frm.ShowDialog();
            DisplayBox(path + "\\" + "LabelTyple.txt", cbLabelTyple);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string path = Application.StartupPath + "\\Data\\";
            FrmCombox frm = new FrmCombox("产品名称设置", path + "\\" + "产品名称.txt");
            frm.ShowDialog();
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string path = Application.StartupPath + "\\Data\\";
            FrmCombox frm = new FrmCombox("箱子料号设置", path + "\\" + "箱子料号.txt");
            frm.ShowDialog();
            DisplayBox(path + "\\" + "箱子料号.txt", cbBoxName);
        }
        private void CameraLive(CogRecordDisplay record, CogAcqFifoTool tool, CheckBox checkImage)
        {
            record.StaticGraphics.Clear();
            record.InteractiveGraphics.Clear();
            record.Image = null;
            try
            {
                if (checkImage.Checked)
                {
                    if (textBox1.Text != "")
                    {
                        SMessageShow("曝光" + textBox1.Text);
                        tool.Operator.OwnedExposureParams.Exposure = Convert.ToDouble(textBox1.Text);
                    }
                    else
                    {
                        SMessageShow("没有选择曝光，默认曝光20");
                        tool.Operator.OwnedExposureParams.Exposure = 20;
                    }
                    record.StartLiveDisplay(tool.Operator);
                    record.Fit();

                }
                else
                {
                    record.StopLiveDisplay();
                    SMessageShow("实时结束");
                }
                record.Fit();

            }
            catch
            {
                MessageBox.Show("实时取像出现错误，请打开视觉设置查看相机配置是否正确！");
                checkImage.Checked = false;
            }
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCameraIndex.Text != "")
            {
                SMessageShow("第" + cbCameraIndex.Text + "号相机实时开始");
                CameraLive(cogRecordDisplay1, Globals.Cameras[Convert.ToInt16(cbCameraIndex.Text)].tool, checkBox1);
            }
            else
            {
                SMessageShow("没有选择相机，默认" + "第" + cbCameraIndex.Text + "号相机实时开始");
                CameraLive(cogRecordDisplay1, Globals.Cameras[0].tool, checkBox1);

            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
