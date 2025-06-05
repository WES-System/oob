using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DCCK_Vision;

namespace DCCK_Vision
{
    public partial class FormCheckPW : Form
    {
        private bool _pwMatch;

        public bool PwMatch
        {
            get { return _pwMatch; }
            set { _pwMatch = value; }
        }

        public FormCheckPW()
        {
            InitializeComponent();
        }

        private void txtPW_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                btnOK_Click(null, null);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
         LoginWork.DoLogin("Administrator", txtPW.Text);
            if (LoginWork.Logged ) //check the logged flag
            {
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                this.Close();
            }
            else
            {
                lblMsg.Text = "密码输入错误 ";// +_countLogFailed.ToString() + " 次";
                this.txtPW.Focus();
                this.txtPW.SelectAll();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
