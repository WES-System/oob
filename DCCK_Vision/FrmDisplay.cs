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
using System.Collections;
using System.Threading;
using Cognex.VisionPro.Display;
namespace DCCK_Vision
{
    public partial class FrmDisplay : Form
    {
        private FormMainFrame _mainparent;

        private CogRecordDisplay[] mydisplay;

        DataSet SndataSF;
        public FrmDisplay(FormMainFrame mdiParent)
        {
            InitializeComponent();
            // InitDatagridview();
            InitDisplay();
            _mainparent = mdiParent;
        }



        # region 显示结果
        public void ResultDisplay(Color c, string text, int i)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<Color, string, int>(ResultDisplay), new object[] { c, text, i });
                return;
            }
            # region 各个Textbox颜色
            switch (i)
            {
                case 1:
                    // txtTotalNumber.BackColor = c;
                    txtTotalNumber.Text = text;
                    break;
                case 2:
                    //txtOKNumber.BackColor = c;
                    txtOKNumber.Text = text;
                    break;
                case 3:
                    //txtNGNumber.BackColor = c;
                    txtNGNumber.Text = text;
                    break;
                case 4:
                    //txtPercent.BackColor = c;
                    txtPercent.Text = text;
                    break;
                case 5:
                    //txtPercent.BackColor = c;
                    txtByPassCount.Text = text;
                    break;
                case 6:
                    //txtPercent.BackColor = c;
                    txtOOBCount.Text = text;
                    break;
                case 7:
                    //txtPercent.BackColor = c;
                    txtNoTemplate.Text = text;
                    break;
                case 8:
                    //txtPercent.BackColor = c;
                    txtModel.Text = text;
                    break;
                case 9:
                    // lbbypass.Text = text;
                    break;
            }
            # endregion

        }
        # endregion

        #region 日志显示
        public void MessageShow(Color c, string text)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<Color, string>(MessageShow), new object[] { c, text });
                return;
            }
            this.lstMessageShow.ForeColor = c;
            this.lstMessageShow.Items.Add(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff: ") + " " + text);
            this.lstMessageShow.TopIndex = this.lstMessageShow.Items.Count - 1;
        }
        public void ClearMesage(Color c, string text)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<Color, string>(ClearMesage), new object[] { c, text });
                return;
            }
            this.lstMessageShow.Items.Clear();
            //this.listBox1.Items.Clear();
        }
        #endregion

        # region 显示触发结果
        public void LabelDisplay(Color c, string text, int i)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<Color, string, int>(LabelDisplay), new object[] { c, text, i });
                return;
            }

            # region 各个Textbox颜色
            switch (i)
            {
                case 1:
                    textBox1.BackColor = c;
                    textBox1.Text = text;
                    break;
                case 2:
                    textBox2.BackColor = c;
                    textBox2.Text = text;
                    break;
                case 3:
                    textBox3.BackColor = c;
                    textBox3.Text = text;
                    break;
                case 4:
                    textBox4.BackColor = c;
                    textBox4.Text = text;
                    break;
                case 5:
                    textBox5.BackColor = c;
                    textBox5.Text = text;
                    break;
                case 6:
                    textBox6.BackColor = c;
                    textBox6.Text = text;
                    break;
                case 7:
                    textBox7.BackColor = c;
                    textBox7.Text = text;
                    break;
                case 8:
                    textBox8.BackColor = c;
                    textBox8.Text = text;
                    break;
                case 9:
                    textBox9.BackColor = c;
                    textBox9.Text = text;
                    break;
                case 10:
                    textBox10.BackColor = c;
                    textBox10.Text = text;
                    break;
                case 11:
                    textBox11.BackColor = c;
                    textBox11.Text = text;
                    break;
                case 12:
                    textBox12.BackColor = c;
                    textBox12.Text = text;
                    break;
                case 13:
                    txtErrorList.AppendText(text + "\r\n");
                    break;
                case 14:
                    txtErrorList.Clear();
                    break;
                case 15:
                    SNHuanCun.AppendText(text + "\r\n");
                    break;
                case 16:
                    SNHuanCun.Clear();
                    break;
                default:
                    break;
            }
            # endregion
        }
        # endregion





        #region 显示图片
        public void ImageShow(int index, ICogImage myimage, ICogRecord myrecord)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action<int, ICogImage, ICogRecord>(ImageShow), new object[] { index, myimage, myrecord });
                    return;
                }
                switch (index)
                {
                    case 0:
                        cogRecordDisplay1.Image = null;
                        cogRecordDisplay1.InteractiveGraphics.Clear();
                        cogRecordDisplay1.StaticGraphics.Clear();
                        cogRecordDisplay1.Image = myimage;
                       cogRecordDisplay1.Record = myrecord;
                        cogRecordDisplay1.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay1.Image != null)
                        //{
                        //    cogRecordDisplay1.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //    Globals.image_Save = false;
                        //}
                        break;
                    case 1:
                        cogRecordDisplay2.Image = null;
                        cogRecordDisplay2.InteractiveGraphics.Clear();
                        cogRecordDisplay2.StaticGraphics.Clear();
                        cogRecordDisplay2.Image = myimage;
                       cogRecordDisplay2.Record = myrecord;
                        cogRecordDisplay2.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay2.Image != null)
                        //{
                        //    cogRecordDisplay2.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 2:
                        cogRecordDisplay3.Image = null;
                        cogRecordDisplay3.InteractiveGraphics.Clear();
                        cogRecordDisplay3.StaticGraphics.Clear();
                        cogRecordDisplay3.Image = myimage;
                        cogRecordDisplay3.Record = myrecord;
                        cogRecordDisplay3.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay3.Image != null)
                        //{
                        //    cogRecordDisplay3.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 3:
                        cogRecordDisplay4.Image = null;
                        cogRecordDisplay4.InteractiveGraphics.Clear();
                        cogRecordDisplay4.StaticGraphics.Clear();
                        cogRecordDisplay4.Image = myimage;
                        cogRecordDisplay4.Record = myrecord;
                        cogRecordDisplay4.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay4.Image != null)
                        //{
                        //    cogRecordDisplay4.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 4:
                        cogRecordDisplay5.Image = null;
                        cogRecordDisplay5.InteractiveGraphics.Clear();
                        cogRecordDisplay5.StaticGraphics.Clear();
                        cogRecordDisplay5.Image = myimage;
                        cogRecordDisplay5.Record = myrecord;
                        cogRecordDisplay5.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay5.Image != null)
                        //{
                        //    cogRecordDisplay5.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 5:
                        cogRecordDisplay6.Image = null;
                        cogRecordDisplay6.InteractiveGraphics.Clear();
                        cogRecordDisplay6.StaticGraphics.Clear();
                        cogRecordDisplay6.Image = myimage;
                         cogRecordDisplay6.Record = myrecord;
                        cogRecordDisplay6.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay6.Image != null)
                        //{
                        //    cogRecordDisplay6.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 6:
                        cogRecordDisplay7.Image = null;
                        cogRecordDisplay7.InteractiveGraphics.Clear();
                        cogRecordDisplay7.StaticGraphics.Clear();
                        cogRecordDisplay7.Image = myimage;
                         cogRecordDisplay7.Record = myrecord;
                        cogRecordDisplay7.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay7.Image != null)
                        //{
                        //    cogRecordDisplay7.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 7:
                        cogRecordDisplay8.Image = null;
                        cogRecordDisplay8.InteractiveGraphics.Clear();
                        cogRecordDisplay8.StaticGraphics.Clear();
                        cogRecordDisplay8.Image = myimage;
                        cogRecordDisplay8.Record = myrecord;
                        cogRecordDisplay8.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay8.Image != null)
                        //{
                        //    cogRecordDisplay8.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 8:
                        cogRecordDisplay9.Image = null;
                        cogRecordDisplay9.InteractiveGraphics.Clear();
                        cogRecordDisplay9.StaticGraphics.Clear();
                        cogRecordDisplay9.Image = myimage;
                        cogRecordDisplay9.Record = myrecord;
                        cogRecordDisplay9.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay9.Image != null)
                        //{
                        //    cogRecordDisplay9.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 9:
                        cogRecordDisplay10.Image = null;
                        cogRecordDisplay10.InteractiveGraphics.Clear();
                        cogRecordDisplay10.StaticGraphics.Clear();
                        cogRecordDisplay10.Image = myimage;
                        cogRecordDisplay10.Record = myrecord;
                        cogRecordDisplay10.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay10.Image != null)
                        //{
                        //    cogRecordDisplay10.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 10:
                        cogRecordDisplay11.Image = null;
                        cogRecordDisplay11.InteractiveGraphics.Clear();
                        cogRecordDisplay11.StaticGraphics.Clear();
                        cogRecordDisplay11.Image = myimage;
                         cogRecordDisplay11.Record = myrecord;
                        cogRecordDisplay11.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay11.Image != null)
                        //{
                        //    cogRecordDisplay11.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 11:
                        cogRecordDisplay12.Image = null;
                        cogRecordDisplay12.InteractiveGraphics.Clear();
                        cogRecordDisplay12.StaticGraphics.Clear();
                        cogRecordDisplay12.Image = myimage;
                        cogRecordDisplay12.Record = myrecord;
                        cogRecordDisplay12.Fit();
                        //if (Globals.image_Save == true && cogRecordDisplay12.Image != null)
                        //{
                        //    cogRecordDisplay12.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                }

            }
            catch (Exception e)
            {

                MessageShow(Color.Red, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff:") + "  " + "图片显示出现问题：" + e.Message);
            }
        }
        public void NewSaveRecordImage(string path, string name, string templatename, string sn, int i)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action<string, string, string,string,int>(NewSaveRecordImage), new object[] { path, name, templatename,sn,i });
                    return;
                }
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
                
                
                switch (i)
                {
                    case 0:
                        string filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        string fullName = path + templatename + "\\" + name + "\\" + filename;
                        Bitmap image = cogRecordDisplay1.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;
                       
                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay1.Image != null)
                        //{
                        //    cogRecordDisplay1.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //    Globals.image_Save = false;
                        //}
                        break;
                    case 1:
                        filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        fullName = path + templatename + "\\" + name + "\\" + filename;
                        image = cogRecordDisplay2.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;

                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay2.Image != null)
                        //{
                        //    cogRecordDisplay2.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 2:
                        filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        fullName = path + templatename + "\\" + name + "\\" + filename;
                        image = cogRecordDisplay3.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;

                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay3.Image != null)
                        //{
                        //    cogRecordDisplay3.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 3:
                        filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        fullName = path + templatename + "\\" + name + "\\" + filename;
                        image = cogRecordDisplay4.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;

                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay4.Image != null)
                        //{
                        //    cogRecordDisplay4.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 4:
                        filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        fullName = path + templatename + "\\" + name + "\\" + filename;
                        image = cogRecordDisplay5.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;

                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay5.Image != null)
                        //{
                        //    cogRecordDisplay5.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 5:
                        filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        fullName = path + templatename + "\\" + name + "\\" + filename;
                        image = cogRecordDisplay6.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;

                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay6.Image != null)
                        //{
                        //    cogRecordDisplay6.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 6:
                        filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        fullName = path + templatename + "\\" + name + "\\" + filename;
                        image = cogRecordDisplay7.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;

                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay7.Image != null)
                        //{
                        //    cogRecordDisplay7.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 7:
                        filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        fullName = path + templatename + "\\" + name + "\\" + filename;
                        image = cogRecordDisplay8.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;

                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay8.Image != null)
                        //{
                        //    cogRecordDisplay8.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 8:
                        filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        fullName = path + templatename + "\\" + name + "\\" + filename;
                        image = cogRecordDisplay9.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;

                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay9.Image != null)
                        //{
                        //    cogRecordDisplay9.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 9:
                        filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        fullName = path + templatename + "\\" + name + "\\" + filename;
                        image = cogRecordDisplay10.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;

                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay10.Image != null)
                        //{
                        //    cogRecordDisplay10.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 10:
                        filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        fullName = path + templatename + "\\" + name + "\\" + filename;
                        image = cogRecordDisplay11.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;

                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay11.Image != null)
                        //{
                        //    cogRecordDisplay11.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                    case 11:
                        filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                        fullName = path + templatename + "\\" + name + "\\" + filename;
                        image = cogRecordDisplay12.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;

                        image.Save(fullName);
                        //if (Globals.image_Save == true && cogRecordDisplay12.Image != null)
                        //{
                        //    cogRecordDisplay12.CreateContentBitmap(CogDisplayContentBitmapConstants.Display).Save(Globals.path_All);
                        //}
                        break;
                }

                //string filename = sn + "_" + i.ToString() + "_" + random.Next(0, 1000).ToString() + ".jpg";
                //Bitmap image = display.CreateContentBitmap(Cognex.VisionPro.Display.CogDisplayContentBitmapConstants.Display) as Bitmap;
                //string fullName = path + templatename + "\\" + name + "\\" + filename;
                //image.Save(fullName);
            }
            catch (Exception)
            {

            }
           
        }
        #endregion
        #region 显示Region&Label


        public void ClearRegionlabel()
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(ClearRegionlabel), new object[] { });
                    return;
                }
                for (int index = 0; index < Convert.ToInt16(Globals._displaycount.Column) * Convert.ToInt16(Globals._displaycount.Row); index++)
                {
                    mydisplay[index].Image = null;
                    mydisplay[index].InteractiveGraphics.Clear();
                    mydisplay[index].StaticGraphics.Clear();
                    mydisplay[index].DrawingEnabled = true;
                }
            }
            catch
            {
            }
        }
        #endregion
        #region 显示OKNG图片
        public void OKNGImageShow(bool flag, string path)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action<bool, string>(OKNGImageShow), new object[] { flag, path });
                    return;
                }
                this.pictureBox1.Image = Image.FromFile(path);
                this.pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch
            {
            }
        }
        #endregion
        #region 更新Dataview
        //private void InitDatagridview()
        //{
        //    //dataGridView1.Rows.Clear();
        //    //dataGridView1.Columns.Clear();
        //    for (int i = 0; i < 4; i++)
        //    {
        //        DataGridViewTextBoxColumn dt = new DataGridViewTextBoxColumn();
        //        string str = "";
        //        switch (i)
        //        {
        //            case 0:
        //                str = "相机X坐标";
        //                break;
        //            case 1:
        //                str = "相机Y坐标";
        //                break;
        //            case 2:
        //                str = "平台X坐标";
        //                break;
        //            case 3:
        //                str = "平台Y坐标";
        //                break;
        //            default:
        //                str = (i + 1).ToString();
        //                break;
        //        }
        //        dt.HeaderText = str;
        //        dt.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        //        dt.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        //        //dataGridView1.Columns.Add(dt);
        //    }
        //    //dataGridView1.Rows.Add(8);
        //    // dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        //    for (int i = 0; i < 9; i++)
        //    {
        //       // dataGridView1.Rows[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        //        string strname = "";
        //        switch (i)
        //        {
        //            case 110:
        //                strname = "输入名称";
        //                break;
        //            case 111:
        //                strname = "输出名称";
        //                break;
        //            default:
        //                strname = (i + 1).ToString();
        //                break;
        //        }
        //        //dataGridView1.Rows[i].HeaderCell.Value = strname;
        //        //dataGridView1.Rows[i].Height = (dataGridView1.Height) / 9;
        //    }
        //    //EcxelToDataGridView(Globals.AppNameDir + "IO配置表\\PCI7230的IO表.xlsx", dataGridView2);
        //    //for (int i = 0; i < dataGridView2.RowCount - 1; i++)
        //    //{
        //    //    for (int j = 0; j < dataGridView2.ColumnCount; j++)
        //    //    {
        //    //        dataGridView1[j, i].Value = dataGridView2[j, i].Value.ToString();
        //    //        dataGridView1[j, i].ReadOnly = true;
        //    //        dataGridView1[j, i].Style.WrapMode = DataGridViewTriState.True;
        //    //    }
        //    //}
        //}

        #endregion
        #region 更新Display
        public void InitDisplay()
        {
            //if (this.InvokeRequired)
            //{
            //    this.Invoke(new IniDisplay(InitDisplay), new object[] { });
            //    return;
            //}
            //this.tableLayoutPanel1.Controls.Clear();
            //int m_CogUIrow =Convert.ToInt16 ( Globals._displaycount.Column);
            //int m_CogUIcol = Convert.ToInt16(Globals._displaycount.Row);
            //m_cogDisplayUI = new CogDisplayUI[m_CogUIrow * m_CogUIcol];
            //mydisplay = new CogRecordDisplay[m_CogUIrow * m_CogUIcol];
            //TableLayoutPanel demoLayoutPanel = new TableLayoutPanel();
            //demoLayoutPanel.Dock = DockStyle.Fill;
            //this.tableLayoutPanel1.Controls.Add(demoLayoutPanel, 0, 0);
            //DynamicLayout(demoLayoutPanel, m_CogUIrow, m_CogUIcol);
            //for (int i = 0; i < m_CogUIrow; i++)
            //{
            //    for (int j = 0; j < m_CogUIcol; j++)
            //    {
            //        mydisplay[i * m_CogUIcol + j] = new CogRecordDisplay();
            //        mydisplay[i * m_CogUIcol + j].Dock = DockStyle.Fill;
            //        mydisplay[i * m_CogUIcol + j].Click += new EventHandler(mydisplayclick);
            //        demoLayoutPanel.Controls.Add(mydisplay[i * m_CogUIcol + j]);
            //        demoLayoutPanel.SetRow(mydisplay[i * m_CogUIcol + j], i);
            //        demoLayoutPanel.SetColumn(mydisplay[i * m_CogUIcol + j], j);
            //    }
            //}
        }
        private void mydisplayclick(object sender, EventArgs e)
        {
            try
            {

            }
            catch
            {
            }
        }
        private void DynamicLayout(TableLayoutPanel layoutPanel, int row, int col)
        {
            layoutPanel.RowCount = row;    //设置分成几行  
            for (int i = 0; i < row; i++)
            {
                layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            }
            layoutPanel.ColumnCount = col;    //设置分成几列  
            for (int i = 0; i < col; i++)
            {
                layoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            }
        }
        #endregion
        #region 显示结果listview
        public void ListViewShow(string sn, string template, string inspect, string sfcresult, string visionresult, string flag)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string, string, string, string, string, string>(ListViewShow), new object[] { sn, template, inspect, sfcresult, visionresult, flag });
                return;
            }
            ListViewItem NBListViewItem = new ListViewItem();
            //NBListViewItem.Text =DateTime.Now.ToString();
            NBListViewItem.Text = sn;
            NBListViewItem.SubItems.Add(template);
            NBListViewItem.SubItems.Add(inspect);
            NBListViewItem.SubItems.Add(sfcresult);
            NBListViewItem.SubItems.Add(visionresult);
            NBListViewItem.SubItems.Add(flag);
            txtResultFile.Items.Add(NBListViewItem);
            txtResultFile.EndUpdate();
            ImageList il = new ImageList();
            il.ImageSize = new Size(1, 35);
            txtResultFile.SmallImageList = il;
            //for (int i = 0; i < 5; i++)
            //{
            //    txtResultFile.Items[index - 1].SubItems[i].Font = new Font("宋体", 10);
            //}
        }
        public void ListViewClear()
        {

            if (this.InvokeRequired)
            {
                this.Invoke(new Action(ListViewClear), new object[] { });
                return;
            }
            txtResultFile.Items.Clear();
            txtSFC.Items.Clear();
        }
        #endregion
        #region 显示sfclistview
        public void ListViewShowsfc(string upn, string variable, string result)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string, string, string>(ListViewShowsfc), new object[] { upn, variable, result });
                return;
            }
            ListViewItem NBListViewItem = new ListViewItem();
            //NBListViewItem.Text =DateTime.Now.ToString();
            NBListViewItem.Text = upn;
            NBListViewItem.SubItems.Add(variable);
            NBListViewItem.SubItems.Add(result);
            txtSFC.Items.Add(NBListViewItem);
            txtSFC.EndUpdate();
            ImageList il = new ImageList();
            il.ImageSize = new Size(1, 35);
            txtResultFile.SmallImageList = il;
            //for (int i = 0; i < 5; i++)
            //{
            //    txtResultFile.Items[index - 1].SubItems[i].Font = new Font("宋体", 10);
            //}
        }
        #endregion
        public void ShouDongShowsfc(string upn, string variable, string result)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string, string, string>(ShouDongShowsfc), new object[] { upn, variable, result });
                return;
            }
            ListViewItem NBListViewItem = new ListViewItem();
            //NBListViewItem.Text =DateTime.Now.ToString();
            NBListViewItem.Text = upn;
            NBListViewItem.SubItems.Add(variable);
            NBListViewItem.SubItems.Add(result);
            CXSF.Items.Add(NBListViewItem);
            CXSF.EndUpdate();
            //ImageList il = new ImageList();
            //il.ImageSize = new Size(1, 35);
            //txtResultFile.SmallImageList = il;
            //for (int i = 0; i < 5; i++)
            //{
            //    txtResultFile.Items[index - 1].SubItems[i].Font = new Font("宋体", 10);
            //}
        }

        private void btnClearNumber_Click(object sender, EventArgs e)
        {
            _mainparent.TotalCount = 0;
            _mainparent.OKCount = 0;
            _mainparent.FailCount = 0;
            _mainparent.ByPassCount = 0;
            _mainparent.OOBCount = 0;
            _mainparent.NoTemplateCount = 0;
            ResultDisplay(Color.Green, "", 1);
            ResultDisplay(Color.Green, "", 2);
            ResultDisplay(Color.Green, "", 3);
            ResultDisplay(Color.Green, "", 4);
            ResultDisplay(Color.Green, "", 5);
            ResultDisplay(Color.Green, "", 6);
            ResultDisplay(Color.Green, "", 7);
            ResultDisplay(Color.Green, "", 8);
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtResultFile_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (DateTime.Now.ToString("HH:mm") == "08:30")
            {
                _mainparent.TotalCount = 0;
                _mainparent.OKCount = 0;
                _mainparent.FailCount = 0;
                _mainparent.ByPassCount = 0;
                _mainparent.OOBCount = 0;
                _mainparent.NoTemplateCount = 0;
                ResultDisplay(Color.Green, "", 1);
                ResultDisplay(Color.Green, "", 2);
                ResultDisplay(Color.Green, "", 3);
                ResultDisplay(Color.Green, "", 4);
                ResultDisplay(Color.Green, "", 5);
                ResultDisplay(Color.Green, "", 6);
                ResultDisplay(Color.Green, "", 7);
                ResultDisplay(Color.Green, "", 8);
            }
            if (DateTime.Now.ToString("HH:mm") == "20:30")
            {
                _mainparent.TotalCount = 0;
                _mainparent.OKCount = 0;
                _mainparent.FailCount = 0;
                _mainparent.ByPassCount = 0;
                _mainparent.OOBCount = 0;
                _mainparent.NoTemplateCount = 0;
                ResultDisplay(Color.Green, "", 1);
                ResultDisplay(Color.Green, "", 2);
                ResultDisplay(Color.Green, "", 3);
                ResultDisplay(Color.Green, "", 4);
                ResultDisplay(Color.Green, "", 5);
                ResultDisplay(Color.Green, "", 6);
                ResultDisplay(Color.Green, "", 7);
                ResultDisplay(Color.Green, "", 8);
            }



        }

        private void button1_Click(object sender, EventArgs e)
        {
            Thread snt = new Thread(Bottonzm);
            snt.IsBackground = true;
            snt.Start();
            
        
        }
        private void Bottonzm()
        {
            try
            {
                if (CXSN.Text.Length > 5)
                {
                    //SndataSF = (m_sfClient.GetDynamicData("LABCMP", "USN", CXSN.Text.Trim()));
                    //SFChaXun(CXSN.Text.Trim());
                    string SN = CXSN.Text.Trim();
                    CXSF.Items.Clear();
                    SndataSF = _mainparent.SFChaXun(SN);
                    for (int i = 0; i < SndataSF.Tables[0].Rows.Count; i++)
                    {
                        ShouDongShowsfc(SN, SndataSF.Tables[0].Rows[i][1].ToString(), SndataSF.Tables[0].Rows[i][2].ToString());
                    }
                    ShouDongShowsfc("机种名称", Globals.templatename12, "");
                    button1.BackColor = Color.Green;
                }
            }
            catch (Exception ex)
            {
                Log.WriteLog(ex.ToString());
                button1.BackColor = Color.Red;
                ShouDongShowsfc("查询错误", "查询错误", "查询错误");
            }
        }

    }
}
