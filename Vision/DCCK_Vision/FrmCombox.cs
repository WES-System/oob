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
    public partial class FrmCombox : Form
    {
        string boxpath;
        public FrmCombox(string name, string path)
        {
            InitializeComponent();
            this.Text = name;
            boxpath = path;
            DisplayBox(boxpath, this.comboBox1);

        }
        private void DisplayBox(string path, ComboBox box)
        {
            List<string> list = TextFileRW.Read(path);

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

        private void button1_Click(object sender, EventArgs e)
        {
            string str = this.comboBox1.Text;
            bool s = false;
            foreach (string str1 in this.comboBox1.Items)
            {
                if (str == str1)
                {
                    s = true;
                    break;
                }
            }
            if (s)
            {
                MessageBox.Show("已存在，无需添加！");
            }
            else if (str == "")
            {
                MessageBox.Show("空值无法添加！");
            }
            else
            {
                this.comboBox1.Items.Add(str);
                this.comboBox1.SelectedIndex = this.comboBox1.Items.Count - 1;
                WriteBoxtext();
                MessageBox.Show("成功添加！");

            }
        }
        private void WriteBoxtext()
        {
            string data = string.Empty;
            foreach (string str1 in this.comboBox1.Items)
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
            TextFileRW.Write(boxpath, data);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (this.comboBox1.Text != "" && this.comboBox1.Items.Count > 0)
            {

                this.comboBox1.Items.Remove(this.comboBox1.SelectedItem);
                WriteBoxtext();
                if (this.comboBox1.Items.Count > 0)
                    this.comboBox1.SelectedIndex = 0;
                else
                    this.comboBox1.Text = "";
                MessageBox.Show("成功删除！");
            }
            else
            {

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.comboBox1.Items.Clear();
            WriteBoxtext();
            this.comboBox1.Text = "";
            MessageBox.Show("成功全部删除！");
        }
    }
}
