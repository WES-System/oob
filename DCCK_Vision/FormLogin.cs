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

namespace DCCK_Vision
{
    public partial class FormLogin : Form
    {


        private int _countLogFailed;

        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            LoginWork.Initialization();
            this.cbUser.SelectedIndex = 0;
            _countLogFailed = 0;
            //DisplayBox(Globals.AppNameDir + "\\Data\\部品番号.txt", comboBox1);
            DisplayBox(Globals.AppNameDir + "\\Data\\产品名称.txt", cbTyple);
            btnOK_Click(null, null);
            //DisplayBox(Globals.AppNameDir + "\\Data\\站别.txt", comboBox3);
            //DisplayBox(Globals.AppNameDir + "\\Data\\线别.txt", comboBox4);
            //DisplayBox(Globals.AppNameDir + "\\Data\\班别.txt", comboBox5);
            //DisplayBox(Globals.AppNameDir + "\\Data\\单载具数量.txt", comboBox6);
            //comboBox2.Text = "";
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
        private void llChangePW_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormChangePassword frm = new FormChangePassword(this.GetUser());

            if (DialogResult.OK == frm.ShowDialog(this))
            {
             
            }
            else
            {
                
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private string GetUser()
        {
            string user;
            if (cbUser.SelectedIndex == 0)
            {
                user = "Operator";
            }
            else
            {
                user = "Administrator";
            }
            return user;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

            
            
                string user = GetUser();
                LoginWork.DoLogin("Operator", txtPassword.Text);

                if (LoginWork.Logged || ((user == "Operator") && txtPassword.Text == "")) //check the logged flag
                {
                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    this.Close();
                   Globals.ProInfor.chanplx = this.cbTyple.Text;
                    //Globals.ProInfor.bupingfanhao = comboBox1.Text;
                    //Globals.ProInfor.chanplx = comboBox2.Text;
                    //Globals.ProInfor.ID = comboBox3.Text;
                }
                else
                {
                    _countLogFailed++;
                    lblMsg.Text = "密码输入错误： " + _countLogFailed.ToString() + " 次";
                    this.txtPassword.Focus();
                    this.txtPassword.SelectAll();
                }
          
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                btnOK_Click(null, null);
            }
        }

        private void cbUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.txtPassword.Focus();
        }

        private void FormLogin_Shown(object sender, EventArgs e)
        {
            this.TopMost = true;
            Thread.Sleep(100);
            this.TopMost = false;
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //FrmCombox frm = new FrmCombox("部品番号设置", Globals.AppNameDir + "\\Data\\部品番号.txt");
            //frm.ShowDialog();
            //DisplayBox(Globals.AppNameDir + "\\Data\\部品番号.txt", comboBox1);
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //FrmCombox frm = new FrmCombox("批号设置", Globals.AppNameDir + "\\Data\\批号.txt");
            //frm.ShowDialog();
            //DisplayBox(Globals.AppNameDir + "\\Data\\批号.txt", comboBox2);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            //DisplayBox(Globals.AppNameDir + "Data\\" + this.comboBox2.Text + "\\" + "ID.txt", comboBox3);
        }

    }
}
