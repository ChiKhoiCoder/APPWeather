namespace appWeather
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblttp = new System.Windows.Forms.Label();
            this.txtttp = new System.Windows.Forms.TextBox();
            this.txttp = new System.Windows.Forms.TextBox();
            this.txtmt = new System.Windows.Forms.TextBox();
            this.txtnd = new System.Windows.Forms.TextBox();
            this.txtg = new System.Windows.Forms.TextBox();
            this.txtda = new System.Windows.Forms.TextBox();
            this.btnxem = new System.Windows.Forms.Button();
            this.lbltp = new System.Windows.Forms.Label();
            this.lblnd = new System.Windows.Forms.Label();
            this.lblmt = new System.Windows.Forms.Label();
            this.lblda = new System.Windows.Forms.Label();
            this.lblg = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblttp
            // 
            this.lblttp.AutoSize = true;
            this.lblttp.Location = new System.Drawing.Point(94, 61);
            this.lblttp.Name = "lblttp";
            this.lblttp.Size = new System.Drawing.Size(128, 16);
            this.lblttp.TabIndex = 0;
            this.lblttp.Text = "Nhập Tê Thành Phố";
            // 
            // txtttp
            // 
            this.txtttp.Location = new System.Drawing.Point(271, 42);
            this.txtttp.Multiline = true;
            this.txtttp.Name = "txtttp";
            this.txtttp.Size = new System.Drawing.Size(296, 47);
            this.txtttp.TabIndex = 1;
            // 
            // txttp
            // 
            this.txttp.Location = new System.Drawing.Point(311, 154);
            this.txttp.Multiline = true;
            this.txttp.Name = "txttp";
            this.txttp.Size = new System.Drawing.Size(222, 37);
            this.txttp.TabIndex = 2;
            // 
            // txtmt
            // 
            this.txtmt.Location = new System.Drawing.Point(311, 268);
            this.txtmt.Multiline = true;
            this.txtmt.Name = "txtmt";
            this.txtmt.Size = new System.Drawing.Size(222, 32);
            this.txtmt.TabIndex = 3;
            // 
            // txtnd
            // 
            this.txtnd.Location = new System.Drawing.Point(311, 219);
            this.txtnd.Multiline = true;
            this.txtnd.Name = "txtnd";
            this.txtnd.Size = new System.Drawing.Size(222, 32);
            this.txtnd.TabIndex = 4;
            // 
            // txtg
            // 
            this.txtg.Location = new System.Drawing.Point(311, 380);
            this.txtg.Multiline = true;
            this.txtg.Name = "txtg";
            this.txtg.Size = new System.Drawing.Size(222, 33);
            this.txtg.TabIndex = 5;
            // 
            // txtda
            // 
            this.txtda.Location = new System.Drawing.Point(311, 329);
            this.txtda.Multiline = true;
            this.txtda.Name = "txtda";
            this.txtda.Size = new System.Drawing.Size(222, 35);
            this.txtda.TabIndex = 6;
            // 
            // btnxem
            // 
            this.btnxem.Location = new System.Drawing.Point(653, 42);
            this.btnxem.Name = "btnxem";
            this.btnxem.Size = new System.Drawing.Size(117, 35);
            this.btnxem.TabIndex = 7;
            this.btnxem.Text = "Click";
            this.btnxem.UseVisualStyleBackColor = true;
            this.btnxem.Click += new System.EventHandler(this.btnxem_Click);
            // 
            // lbltp
            // 
            this.lbltp.AutoSize = true;
            this.lbltp.Location = new System.Drawing.Point(106, 175);
            this.lbltp.Name = "lbltp";
            this.lbltp.Size = new System.Drawing.Size(72, 16);
            this.lbltp.TabIndex = 8;
            this.lbltp.Text = "Thành Phố";
            // 
            // lblnd
            // 
            this.lblnd.AutoSize = true;
            this.lblnd.Location = new System.Drawing.Point(106, 235);
            this.lblnd.Name = "lblnd";
            this.lblnd.Size = new System.Drawing.Size(58, 16);
            this.lblnd.TabIndex = 9;
            this.lblnd.Text = "Nhiệt Độ";
            // 
            // lblmt
            // 
            this.lblmt.AutoSize = true;
            this.lblmt.Location = new System.Drawing.Point(106, 284);
            this.lblmt.Name = "lblmt";
            this.lblmt.Size = new System.Drawing.Size(46, 16);
            this.lblmt.TabIndex = 10;
            this.lblmt.Text = "Mô Tả";
            // 
            // lblda
            // 
            this.lblda.AutoSize = true;
            this.lblda.Location = new System.Drawing.Point(106, 332);
            this.lblda.Name = "lblda";
            this.lblda.Size = new System.Drawing.Size(47, 16);
            this.lblda.TabIndex = 11;
            this.lblda.Text = "Độ Ẩm";
            // 
            // lblg
            // 
            this.lblg.AutoSize = true;
            this.lblg.Location = new System.Drawing.Point(106, 383);
            this.lblg.Name = "lblg";
            this.lblg.Size = new System.Drawing.Size(28, 16);
            this.lblg.TabIndex = 12;
            this.lblg.Text = "Gió";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblg);
            this.Controls.Add(this.lblda);
            this.Controls.Add(this.lblmt);
            this.Controls.Add(this.lblnd);
            this.Controls.Add(this.lbltp);
            this.Controls.Add(this.btnxem);
            this.Controls.Add(this.txtda);
            this.Controls.Add(this.txtg);
            this.Controls.Add(this.txtnd);
            this.Controls.Add(this.txtmt);
            this.Controls.Add(this.txttp);
            this.Controls.Add(this.txtttp);
            this.Controls.Add(this.lblttp);
            this.Name = "Form1";
            this.Text = "Xem Thời Tiết";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblttp;
        private System.Windows.Forms.TextBox txtttp;
        private System.Windows.Forms.TextBox txttp;
        private System.Windows.Forms.TextBox txtmt;
        private System.Windows.Forms.TextBox txtnd;
        private System.Windows.Forms.TextBox txtg;
        private System.Windows.Forms.TextBox txtda;
        private System.Windows.Forms.Button btnxem;
        private System.Windows.Forms.Label lbltp;
        private System.Windows.Forms.Label lblnd;
        private System.Windows.Forms.Label lblmt;
        private System.Windows.Forms.Label lblda;
        private System.Windows.Forms.Label lblg;
    }
}

