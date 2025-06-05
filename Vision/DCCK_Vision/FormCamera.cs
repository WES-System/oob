using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Cognex.VisionPro;
using System.IO;
namespace DCCK_Vision
{
    public partial class FormCamera : Form
    {
        private string path;
        private CogAcqFifoTool myfifo;
        public FormCamera()
        {
            InitializeComponent();
        }
        public FormCamera(Globals.CogCamerakDeal  cameratool)
        {

            InitializeComponent();
            myfifo = cameratool.tool;
            path = cameratool.path;
            this.txtVppPath.Text = path;
        }
           
        private void Form1_Load(object sender, EventArgs e)
        {
            this.cogAcqFifoEditV21.Subject = myfifo;
        }

        private void FormCamera_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.cogAcqFifoEditV21.Subject = null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(Path.GetDirectoryName(path)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
            }
            CogSerializer.SaveObjectToFile(this.cogAcqFifoEditV21.Subject, path);
            MessageBox.Show("保存成功！");
        }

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
                CogSerializer.SaveObjectToFile(this.cogAcqFifoEditV21.Subject, localFilePath);
                MessageBox.Show("另存成功！");
            }
        }
    }
}
