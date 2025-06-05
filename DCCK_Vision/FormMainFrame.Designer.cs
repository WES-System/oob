namespace DCCK_Vision
{
    partial class FormMainFrame
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
                Cognex.VisionPro.CogFrameGrabbers frameGrabbers = new Cognex.VisionPro.CogFrameGrabbers();
                foreach (Cognex.VisionPro.ICogFrameGrabber fg in frameGrabbers)
                {
                    fg.Disconnect(false);
                }
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMainFrame));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbMain = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbOpenVpp = new System.Windows.Forms.ToolStripSplitButton();
            this.VPP1 = new System.Windows.Forms.ToolStripMenuItem();
            this.VPP2 = new System.Windows.Forms.ToolStripMenuItem();
            this.vPP3ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbVpp = new System.Windows.Forms.ToolStripSplitButton();
            this.tsbEditTemplate = new System.Windows.Forms.ToolStripButton();
            this.tsbNewTemplate = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbSetting = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.tsbComboPrivilege = new System.Windows.Forms.ToolStripComboBox();
            this.tsbExit = new System.Windows.Forms.ToolStripButton();
            this.tsbOnline = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.slTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.slCT = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsb9001 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsb1024 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsonline = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.vpp4ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.MediumTurquoise;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbMain,
            this.toolStripSeparator1,
            this.tsbOpenVpp,
            this.toolStripSeparator2,
            this.tsbVpp,
            this.tsbEditTemplate,
            this.tsbNewTemplate,
            this.toolStripSeparator5,
            this.toolStripSeparator4,
            this.tsbSetting,
            this.toolStripSeparator3,
            this.toolStripLabel1,
            this.tsbComboPrivilege,
            this.tsbExit,
            this.tsbOnline,
            this.toolStripButton1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.toolStrip1.Size = new System.Drawing.Size(1444, 108);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbMain
            // 
            this.tsbMain.Image = ((System.Drawing.Image)(resources.GetObject("tsbMain.Image")));
            this.tsbMain.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbMain.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbMain.Name = "tsbMain";
            this.tsbMain.Size = new System.Drawing.Size(68, 103);
            this.tsbMain.Text = "主界面";
            this.tsbMain.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbMain.ToolTipText = "显示主界面";
            this.tsbMain.Click += new System.EventHandler(this.tsbMain_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 108);
            // 
            // tsbOpenVpp
            // 
            this.tsbOpenVpp.DropDownButtonWidth = 20;
            this.tsbOpenVpp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.VPP1,
            this.VPP2,
            this.vPP3ToolStripMenuItem,
            this.vpp4ToolStripMenuItem});
            this.tsbOpenVpp.Image = ((System.Drawing.Image)(resources.GetObject("tsbOpenVpp.Image")));
            this.tsbOpenVpp.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbOpenVpp.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbOpenVpp.Name = "tsbOpenVpp";
            this.tsbOpenVpp.Size = new System.Drawing.Size(107, 103);
            this.tsbOpenVpp.Text = "相机配置";
            this.tsbOpenVpp.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // VPP1
            // 
            this.VPP1.Name = "VPP1";
            this.VPP1.Size = new System.Drawing.Size(270, 34);
            this.VPP1.Text = "相机0";
            this.VPP1.Click += new System.EventHandler(this.VPP1_Click);
            // 
            // VPP2
            // 
            this.VPP2.Name = "VPP2";
            this.VPP2.Size = new System.Drawing.Size(270, 34);
            this.VPP2.Text = "相机1";
            this.VPP2.Click += new System.EventHandler(this.VPP2_Click);
            // 
            // vPP3ToolStripMenuItem
            // 
            this.vPP3ToolStripMenuItem.Name = "vPP3ToolStripMenuItem";
            this.vPP3ToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.vPP3ToolStripMenuItem.Text = "相机2";
            this.vPP3ToolStripMenuItem.Click += new System.EventHandler(this.vPP3ToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 108);
            // 
            // tsbVpp
            // 
            this.tsbVpp.DropDownButtonWidth = 50;
            this.tsbVpp.Image = ((System.Drawing.Image)(resources.GetObject("tsbVpp.Image")));
            this.tsbVpp.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbVpp.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbVpp.Name = "tsbVpp";
            this.tsbVpp.Size = new System.Drawing.Size(137, 103);
            this.tsbVpp.Text = "视觉配置";
            this.tsbVpp.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbVpp.ButtonClick += new System.EventHandler(this.tsbVpp_ButtonClick);
            // 
            // tsbEditTemplate
            // 
            this.tsbEditTemplate.Image = ((System.Drawing.Image)(resources.GetObject("tsbEditTemplate.Image")));
            this.tsbEditTemplate.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbEditTemplate.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbEditTemplate.Name = "tsbEditTemplate";
            this.tsbEditTemplate.Size = new System.Drawing.Size(86, 103);
            this.tsbEditTemplate.Text = "编辑模板";
            this.tsbEditTemplate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbEditTemplate.Click += new System.EventHandler(this.tsbEditTemplate_Click);
            // 
            // tsbNewTemplate
            // 
            this.tsbNewTemplate.Image = ((System.Drawing.Image)(resources.GetObject("tsbNewTemplate.Image")));
            this.tsbNewTemplate.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbNewTemplate.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbNewTemplate.Name = "tsbNewTemplate";
            this.tsbNewTemplate.Size = new System.Drawing.Size(86, 103);
            this.tsbNewTemplate.Text = "新建模板";
            this.tsbNewTemplate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbNewTemplate.Click += new System.EventHandler(this.tsbNewTemplate_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 108);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 108);
            // 
            // tsbSetting
            // 
            this.tsbSetting.Image = ((System.Drawing.Image)(resources.GetObject("tsbSetting.Image")));
            this.tsbSetting.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbSetting.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbSetting.Name = "tsbSetting";
            this.tsbSetting.Size = new System.Drawing.Size(52, 103);
            this.tsbSetting.Text = "设定";
            this.tsbSetting.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbSetting.ToolTipText = "设定程序参数";
            this.tsbSetting.Click += new System.EventHandler(this.tsbSetting_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 108);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(64, 103);
            this.toolStripLabel1.Text = "登录者";
            // 
            // tsbComboPrivilege
            // 
            this.tsbComboPrivilege.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tsbComboPrivilege.Items.AddRange(new object[] {
            "操作员",
            "管理员"});
            this.tsbComboPrivilege.Name = "tsbComboPrivilege";
            this.tsbComboPrivilege.Size = new System.Drawing.Size(180, 108);
            this.tsbComboPrivilege.SelectedIndexChanged += new System.EventHandler(this.tsbComboPrivilege_SelectedIndexChanged);
            // 
            // tsbExit
            // 
            this.tsbExit.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbExit.Image = ((System.Drawing.Image)(resources.GetObject("tsbExit.Image")));
            this.tsbExit.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbExit.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbExit.Name = "tsbExit";
            this.tsbExit.Size = new System.Drawing.Size(52, 103);
            this.tsbExit.Text = "退出";
            this.tsbExit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbExit.ToolTipText = "退出程序";
            this.tsbExit.Click += new System.EventHandler(this.tsbExit_Click);
            // 
            // tsbOnline
            // 
            this.tsbOnline.CheckOnClick = true;
            this.tsbOnline.Image = ((System.Drawing.Image)(resources.GetObject("tsbOnline.Image")));
            this.tsbOnline.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbOnline.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbOnline.Name = "tsbOnline";
            this.tsbOnline.Size = new System.Drawing.Size(52, 103);
            this.tsbOnline.Text = "联机";
            this.tsbOnline.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbOnline.ToolTipText = "是否进行联机";
            this.tsbOnline.CheckedChanged += new System.EventHandler(this.tsbOnline_CheckedChanged);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.BackColor = System.Drawing.Color.Yellow;
            this.toolStripButton1.Font = new System.Drawing.Font("Microsoft YaHei UI", 15F);
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(116, 103);
            this.toolStripButton1.Text = "复位";
            this.toolStripButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.slTime,
            this.slCT,
            this.toolStripStatusLabel1,
            this.tsb9001,
            this.tsb1024,
            this.tsonline});
            this.statusStrip1.Location = new System.Drawing.Point(0, 1020);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(2, 0, 21, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1444, 30);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // slTime
            // 
            this.slTime.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.slTime.Name = "slTime";
            this.slTime.Size = new System.Drawing.Size(0, 23);
            this.slTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // slCT
            // 
            this.slCT.Name = "slCT";
            this.slCT.Size = new System.Drawing.Size(82, 23);
            this.slCT.Text = "运行时间";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(865, 23);
            this.toolStripStatusLabel1.Text = "                                                                                 " +
    "                                                                                " +
    "          ";
            // 
            // tsb9001
            // 
            this.tsb9001.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsb9001.Name = "tsb9001";
            this.tsb9001.Size = new System.Drawing.Size(50, 23);
            this.tsb9001.Text = "9001";
            this.tsb9001.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // tsb1024
            // 
            this.tsb1024.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsb1024.Name = "tsb1024";
            this.tsb1024.Size = new System.Drawing.Size(50, 23);
            this.tsb1024.Text = "1024";
            // 
            // tsonline
            // 
            this.tsonline.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsonline.Name = "tsonline";
            this.tsonline.Size = new System.Drawing.Size(71, 23);
            this.tsonline.Text = "OnLine";
            // 
            // toolStrip2
            // 
            this.toolStrip2.BackColor = System.Drawing.Color.MediumTurquoise;
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip2.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            this.toolStrip2.Location = new System.Drawing.Point(0, 108);
            this.toolStrip2.Name = "toolStrip2";
            this.toolStrip2.Padding = new System.Windows.Forms.Padding(0, 0, 3, 0);
            this.toolStrip2.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.toolStrip2.Size = new System.Drawing.Size(1444, 0);
            this.toolStrip2.TabIndex = 5;
            this.toolStrip2.Text = "toolStrip2";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // vpp4ToolStripMenuItem
            // 
            this.vpp4ToolStripMenuItem.Name = "vpp4ToolStripMenuItem";
            this.vpp4ToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.vpp4ToolStripMenuItem.Text = "相机3";
            this.vpp4ToolStripMenuItem.Click += new System.EventHandler(this.vpp4ToolStripMenuItem_Click);
            // 
            // FormMainFrame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1444, 1050);
            this.Controls.Add(this.toolStrip2);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormMainFrame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMainFrame_FormClosing);
            this.Load += new System.EventHandler(this.FormMainFrame_Load);
            this.Shown += new System.EventHandler(this.FormMainFrame_Shown);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbExit;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tsbSetting;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton tsbOnline;
        private System.Windows.Forms.ToolStripComboBox tsbComboPrivilege;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripButton tsbMain;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel slTime;
        private System.Windows.Forms.ToolStripSplitButton tsbOpenVpp;
        private System.Windows.Forms.ToolStripMenuItem VPP1;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem VPP2;
        private System.Windows.Forms.ToolStripMenuItem vPP3ToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton tsbEditTemplate;
        private System.Windows.Forms.ToolStripButton tsbNewTemplate;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripSplitButton tsbVpp;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripStatusLabel slCT;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel tsb9001;
        private System.Windows.Forms.ToolStripStatusLabel tsb1024;
        private System.Windows.Forms.ToolStripStatusLabel tsonline;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem vpp4ToolStripMenuItem;
    }
}

