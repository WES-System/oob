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
    public partial class FormChangePassword : Form
    {
        string _user;
        public string User
        {
            get { return _user; }
            set { _user = value; }
        }

        private string _password;
        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        public FormChangePassword()
        {
            InitializeComponent();
        }

        public FormChangePassword(string user)
        {
            InitializeComponent();
            this._user = user;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool CheckOldPassword()
        {
            LoginWork.DoLogin(_user, txtOldPW.Text);

            if (LoginWork.Logged) //check the logged flag
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        /// <summary>
        /// Saving the user's registration data 
        /// The registration data presents the structure - UserData
        /// </summary>
        private void SaveDataUser()
        {
            //UserData user = new UserData();
            //user.Name = tbName.Text;
            //user.Nikname = tbNikName.Text;
            //user.Password = LoginWork.HashString(tbPassword.Text);

            //if (LoginWork.Save(user))
            //{
            //    MessageBox.Show(this, "Data were save");
            //    this.DialogResult = DialogResult.OK;
            //}
            //else
            //{
            //    MessageBox.Show(this, "This nik name: " + user.Nikname + " is exist. Please, choose another nik name");
            //    this.DialogResult = DialogResult.Cancel;
            //}
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!CheckOldPassword())
            {
                lblMsg.Text = "旧密码错误";
                txtOldPW.Focus();
                txtOldPW.SelectAll();
                return;
            }
            if ((txtNewPW.Text != txtConfirmPW.Text) || (txtNewPW.Text.Trim().Length == 0))
            {
                lblMsg.Text = "新密码与确认密码不相同或为空";
                txtNewPW.Focus();
                txtNewPW.SelectAll();
                return;
            }
            LoginWork.Save(_user, txtConfirmPW.Text);
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }

        private void FormChangePassword_Load(object sender, EventArgs e)
        {
            this.Text = "更改密码 ——" + _user;
        }
    }
}
