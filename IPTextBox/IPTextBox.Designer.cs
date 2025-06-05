namespace DCCK_Vision
{
    partial class IPTextBox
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
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Box4 = new System.Windows.Forms.TextBox();
            this.Box3 = new System.Windows.Forms.TextBox();
            this.Box2 = new System.Windows.Forms.TextBox();
            this.Box1 = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Window;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.Box4);
            this.panel1.Controls.Add(this.Box3);
            this.panel1.Controls.Add(this.Box2);
            this.panel1.Controls.Add(this.Box1);
            this.panel1.Location = new System.Drawing.Point(2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(170, 22);
            this.panel1.TabIndex = 0;
            this.panel1.EnabledChanged += new System.EventHandler(this.panel1_EnabledChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(125, 1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(11, 12);
            this.label3.TabIndex = 1;
            this.label3.Text = ".";
            this.label3.EnabledChanged += new System.EventHandler(this.label_EnabledChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(81, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(11, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = ".";
            this.label2.EnabledChanged += new System.EventHandler(this.label_EnabledChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(11, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = ".";
            this.label1.EnabledChanged += new System.EventHandler(this.label_EnabledChanged);
            // 
            // Box4
            // 
            this.Box4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Box4.Location = new System.Drawing.Point(133, 2);
            this.Box4.MaxLength = 3;
            this.Box4.Name = "Box4";
            this.Box4.Size = new System.Drawing.Size(30, 14);
            this.Box4.TabIndex = 0;
            this.Box4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Box4.Enter += new System.EventHandler(this.Box_Enter);
            this.Box4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Box4_KeyPress);
            // 
            // Box3
            // 
            this.Box3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Box3.Location = new System.Drawing.Point(89, 2);
            this.Box3.MaxLength = 3;
            this.Box3.Name = "Box3";
            this.Box3.Size = new System.Drawing.Size(30, 14);
            this.Box3.TabIndex = 0;
            this.Box3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Box3.Enter += new System.EventHandler(this.Box_Enter);
            this.Box3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Box3_KeyPress);
            // 
            // Box2
            // 
            this.Box2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Box2.Location = new System.Drawing.Point(45, 2);
            this.Box2.MaxLength = 3;
            this.Box2.Name = "Box2";
            this.Box2.Size = new System.Drawing.Size(30, 14);
            this.Box2.TabIndex = 0;
            this.Box2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Box2.Enter += new System.EventHandler(this.Box_Enter);
            this.Box2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Box2_KeyPress);
            // 
            // Box1
            // 
            this.Box1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Box1.Location = new System.Drawing.Point(3, 2);
            this.Box1.MaxLength = 3;
            this.Box1.Name = "Box1";
            this.Box1.Size = new System.Drawing.Size(30, 14);
            this.Box1.TabIndex = 0;
            this.Box1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Box1.Enter += new System.EventHandler(this.Box_Enter);
            this.Box1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Box1_KeyPress);
            // 
            // IPTextBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Name = "IPTextBox";
            this.Size = new System.Drawing.Size(172, 26);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox Box4;
        private System.Windows.Forms.TextBox Box3;
        private System.Windows.Forms.TextBox Box2;
        private System.Windows.Forms.TextBox Box1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}
