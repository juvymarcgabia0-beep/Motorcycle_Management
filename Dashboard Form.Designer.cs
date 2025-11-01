namespace Motorcycle_Management
{
    partial class Dashboard_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard_Form));
            this.panel1 = new System.Windows.Forms.Panel();
            this.BtnLogout = new System.Windows.Forms.Button();
            this.BtnCustomer = new System.Windows.Forms.Button();
            this.BtnMotor = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblCusCount = new System.Windows.Forms.Label();
            this.lblTotalCustomer = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblMotoCount = new System.Windows.Forms.Label();
            this.lblTotalMotor = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.RoyalBlue;
            this.panel1.Controls.Add(this.BtnLogout);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(861, 71);
            this.panel1.TabIndex = 0;
            // 
            // BtnLogout
            // 
            this.BtnLogout.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BtnLogout.BackgroundImage")));
            this.BtnLogout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.BtnLogout.Location = new System.Drawing.Point(779, 18);
            this.BtnLogout.Name = "BtnLogout";
            this.BtnLogout.Size = new System.Drawing.Size(48, 37);
            this.BtnLogout.TabIndex = 3;
            this.BtnLogout.UseVisualStyleBackColor = true;
            this.BtnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            // 
            // BtnCustomer
            // 
            this.BtnCustomer.BackColor = System.Drawing.Color.White;
            this.BtnCustomer.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCustomer.Location = new System.Drawing.Point(655, 77);
            this.BtnCustomer.Name = "BtnCustomer";
            this.BtnCustomer.Size = new System.Drawing.Size(116, 40);
            this.BtnCustomer.TabIndex = 2;
            this.BtnCustomer.Text = "Customer";
            this.BtnCustomer.UseVisualStyleBackColor = false;
            this.BtnCustomer.Click += new System.EventHandler(this.BtnCustomer_Click);
            // 
            // BtnMotor
            // 
            this.BtnMotor.BackColor = System.Drawing.Color.White;
            this.BtnMotor.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnMotor.Location = new System.Drawing.Point(516, 77);
            this.BtnMotor.Name = "BtnMotor";
            this.BtnMotor.Size = new System.Drawing.Size(117, 40);
            this.BtnMotor.TabIndex = 1;
            this.BtnMotor.Text = "Motorcycle";
            this.BtnMotor.UseVisualStyleBackColor = false;
            this.BtnMotor.Click += new System.EventHandler(this.BtnMotor_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(19, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(354, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "MOTORCYCLE  MANAGEMENT SYSTEM";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DimGray;
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(12, 149);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(824, 360);
            this.panel2.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Silver;
            this.panel4.Controls.Add(this.lblCusCount);
            this.panel4.Controls.Add(this.lblTotalCustomer);
            this.panel4.Location = new System.Drawing.Point(484, 74);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(248, 157);
            this.panel4.TabIndex = 2;
            // 
            // lblCusCount
            // 
            this.lblCusCount.AutoSize = true;
            this.lblCusCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCusCount.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCusCount.ForeColor = System.Drawing.Color.Blue;
            this.lblCusCount.Location = new System.Drawing.Point(116, 71);
            this.lblCusCount.Name = "lblCusCount";
            this.lblCusCount.Size = new System.Drawing.Size(40, 47);
            this.lblCusCount.TabIndex = 2;
            this.lblCusCount.Text = "0";
            // 
            // lblTotalCustomer
            // 
            this.lblTotalCustomer.AutoSize = true;
            this.lblTotalCustomer.Font = new System.Drawing.Font("Century Gothic", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCustomer.Location = new System.Drawing.Point(67, 19);
            this.lblTotalCustomer.Name = "lblTotalCustomer";
            this.lblTotalCustomer.Size = new System.Drawing.Size(125, 21);
            this.lblTotalCustomer.TabIndex = 0;
            this.lblTotalCustomer.Text = "Total Customer";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Silver;
            this.panel3.Controls.Add(this.lblMotoCount);
            this.panel3.Controls.Add(this.lblTotalMotor);
            this.panel3.Location = new System.Drawing.Point(107, 74);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(248, 157);
            this.panel3.TabIndex = 1;
            // 
            // lblMotoCount
            // 
            this.lblMotoCount.AutoSize = true;
            this.lblMotoCount.BackColor = System.Drawing.Color.Transparent;
            this.lblMotoCount.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMotoCount.ForeColor = System.Drawing.Color.Blue;
            this.lblMotoCount.Location = new System.Drawing.Point(104, 71);
            this.lblMotoCount.Name = "lblMotoCount";
            this.lblMotoCount.Size = new System.Drawing.Size(40, 47);
            this.lblMotoCount.TabIndex = 1;
            this.lblMotoCount.Text = "0";
            // 
            // lblTotalMotor
            // 
            this.lblTotalMotor.AutoSize = true;
            this.lblTotalMotor.Font = new System.Drawing.Font("Century Gothic", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalMotor.Location = new System.Drawing.Point(51, 19);
            this.lblTotalMotor.Name = "lblTotalMotor";
            this.lblTotalMotor.Size = new System.Drawing.Size(138, 21);
            this.lblTotalMotor.TabIndex = 0;
            this.lblTotalMotor.Text = "Total Motorcycle";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Brown;
            this.label2.Location = new System.Drawing.Point(3, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(217, 30);
            this.label2.TabIndex = 2;
            this.label2.Text = "Dashboard Overview";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.LightGray;
            this.panel5.Controls.Add(this.label2);
            this.panel5.Location = new System.Drawing.Point(23, 81);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(220, 43);
            this.panel5.TabIndex = 3;
            // 
            // Dashboard_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(861, 521);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.BtnCustomer);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.BtnMotor);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Dashboard_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard_Form";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BtnMotor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnLogout;
        private System.Windows.Forms.Button BtnCustomer;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblTotalCustomer;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblTotalMotor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCusCount;
        private System.Windows.Forms.Label lblMotoCount;
        private System.Windows.Forms.Panel panel5;
    }
}