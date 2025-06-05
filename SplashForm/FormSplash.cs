using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DCCK_Vision
{
    public partial class FormSplash : Form
    {
        private int count = 0;
        private string _StatusInfo;
        public string StatusInfo
        {
            set
            {
                _StatusInfo = value;
                ChangeStatusText();
            }
            get
            {
                return _StatusInfo;
            }
        }
       
        public void ChangeStatusText()
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new MethodInvoker(this.ChangeStatusText));
                    return;
                }

                lStatusInfo.Text = _StatusInfo;
            }
            catch (Exception e)
            {
                //	do something here...
                lStatusInfo.Text = e.Message;
            }
        }

        public int StatusBarCount
        {
            set
            {
                count = value;
            }
            get
            {
                return count;
            }
        }

        public FormSplash()
        {
            InitializeComponent();
        }

        private void FormSplash_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ShowInTaskbar = false;
            //this.TopMost = true;
           // this.BackgroundImageLayout = ImageLayout.Center;
            this.Width = (int)this.BackgroundImage.PhysicalDimension.Width;
            this.Height = (int)this.BackgroundImage.PhysicalDimension.Height;
            timer1.Enabled = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //this.Refresh();
            //label1.Text = "loading..." + (count++).ToString();
            //label1.Visible = false;
            progressBar1.Visible = true;
            if (progressBar1.Value >= progressBar1.Minimum && progressBar1.Value < progressBar1.Maximum)
            {
                progressBar1.Value = count;
                //count += 4;
                progressBar1.PerformStep();
            }

        }
    }
}
