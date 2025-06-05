using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DCCK_Vision;
using Cognex.VisionPro;
using Cognex.VisionPro.ToolBlock;
using System.IO;

using Cognex.VisionPro.ImageFile;
using Cognex.VisionPro.ImageProcessing;
namespace DCCK_Vision
{
    public partial class FormChildToolBlockEdit : Form
    {
        bool IsSimulate = true;
        int ImageIndex = 0;
        private string[] ImageFilePaths=new string [200];
        private string path;
        private CogToolBlock toolblock;
        int cameraindex;
        ICogImage TestImage;
        public FormChildToolBlockEdit(Globals .CogToolBlockDeal  cogtool)
        {
            InitializeComponent();
            path = cogtool.path;
            toolblock = cogtool.tool;
            cameraindex =Convert.ToInt16 ( cogtool.cameranumber);
            this.txtVppPath .Text  = path;
        }
        public  FormChildToolBlockEdit()
        {
            InitializeComponent();
        }
        private void FormChildToolBlockEdit_Load(object sender, EventArgs e)
        {
            this.cogToolBlockEditV21.Subject=toolblock ;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(Path .GetDirectoryName(path)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
            }
            CogSerializer.SaveObjectToFile(this.cogToolBlockEditV21.Subject, path, typeof(System.Runtime.Serialization.Formatters.Binary.BinaryFormatter), CogSerializationOptionsConstants.Minimum);
            MessageBox.Show("保存成功！");
        }

        //另存为
        private void btnSaveAS_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "视觉文件（*.vpp）|*.vpp|所有文件（*.*）|*.*";
            sfd.FilterIndex = 1;
            //保存对话框是否记忆上次打开的目录 
            sfd.RestoreDirectory = true;
            //点了保存按钮进入 
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string localFilePath = sfd.FileName.ToString(); //获得文件路径 
                CogSerializer.SaveObjectToFile(this.cogToolBlockEditV21.Subject, localFilePath);
                MessageBox.Show("另存成功！");
            }
        }
        private void FormChildToolBlockEdit_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.cogToolBlockEditV21.Subject = null;
            toolblock.Dispose();
        }
        private CogImage8Grey GetImage(string imagepath)
        {
            if (!System.IO.File.Exists(imagepath))
                return null;
            CogImageFile ImageFile1 = new CogImageFile();
            CogImage8Grey Image;
            ImageFile1.Open(imagepath, CogImageFileModeConstants.Read);
            CogImageConvertTool myimageconvert = new CogImageConvertTool();
            myimageconvert.InputImage =ImageFile1[0];
            myimageconvert.Run();
            Image = (CogImage8Grey)myimageconvert.OutputImage;
            ImageFile1.Close();
            return Image;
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
        private void cbOpenImage_CheckedChanged(object sender, EventArgs e)
        {
            if (cbOpenImage.Checked)
            {
                IsSimulate = true;
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    ImageFilePaths = openFileDialog1.FileNames;
                }
               // TestImage =  OpenImage ();
                cbOpenImage.Text = "仿真取像中";
            }
            else
            {
               // Globals.Cameras[cameraindex].tool.Run();
                //TestImage = Globals.Cameras[cameraindex].tool.OutputImage;
                IsSimulate = false;
                cbOpenImage.Text = "相机取像中";
            }
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            if (!IsSimulate)
            {
                Globals.Cameras[cameraindex].tool.Run();
                TestImage = Globals.Cameras[cameraindex].tool.OutputImage;
            }
            else
            {
                if (ImageFilePaths.Length == 0)
                {
                    MessageBox.Show("请选择文件");
                    return;
                }
                if (ImageIndex < ImageFilePaths.Length)
                {
                    TestImage = GetImage(ImageFilePaths[ImageIndex]);
                    if (TestImage == null)
                        return;
                }
               // TestImage = OpenImage();
                toolblock.Inputs["InputImage"].Value = TestImage;
                ImageIndex++;
                if (ImageIndex >= ImageFilePaths.Length)
                    ImageIndex = 0;//启动循环
            }
            toolblock.Run();
        }

       
    }
}
