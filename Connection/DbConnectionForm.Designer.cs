namespace BLogicPOS7SupportTool.Connection
{
    partial class DbConnectionForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlPassword = new System.Windows.Forms.Panel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.pnlUsername = new System.Windows.Forms.Panel();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.pnlMerchantDb = new System.Windows.Forms.Panel();
            this.txtMerchantDb = new System.Windows.Forms.TextBox();
            this.lblMerchantDb = new System.Windows.Forms.Label();
            this.pnlPosDb = new System.Windows.Forms.Panel();
            this.txtPosDb = new System.Windows.Forms.TextBox();
            this.lblPosDb = new System.Windows.Forms.Label();
            this.pnlServer = new System.Windows.Forms.Panel();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.lblServer = new System.Windows.Forms.Label();
            this.pnlSeparator = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblClose = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlContainer.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlPassword.SuspendLayout();
            this.pnlUsername.SuspendLayout();
            this.pnlMerchantDb.SuspendLayout();
            this.pnlPosDb.SuspendLayout();
            this.pnlServer.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContainer
            // 
            this.pnlContainer.BackColor = System.Drawing.Color.White;
            this.pnlContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlContainer.Controls.Add(this.pnlBody);
            this.pnlContainer.Controls.Add(this.pnlSeparator);
            this.pnlContainer.Controls.Add(this.pnlTop);
            this.pnlContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(480, 500);
            this.pnlContainer.TabIndex = 0;
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.White;
            this.pnlBody.Controls.Add(this.btnConnect);
            this.pnlBody.Controls.Add(this.btnCancel);
            this.pnlBody.Controls.Add(this.pnlPassword);
            this.pnlBody.Controls.Add(this.lblPassword);
            this.pnlBody.Controls.Add(this.pnlUsername);
            this.pnlBody.Controls.Add(this.lblUsername);
            this.pnlBody.Controls.Add(this.pnlMerchantDb);
            this.pnlBody.Controls.Add(this.lblMerchantDb);
            this.pnlBody.Controls.Add(this.pnlPosDb);
            this.pnlBody.Controls.Add(this.lblPosDb);
            this.pnlBody.Controls.Add(this.pnlServer);
            this.pnlBody.Controls.Add(this.lblServer);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 51);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(478, 447);
            this.pnlBody.TabIndex = 2;
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(107)))), ((int)(((byte)(230)))));
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnect.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(107)))), ((int)(((byte)(230)))));
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.Font = new System.Drawing.Font("Roboto", 12F);
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.Location = new System.Drawing.Point(340, 396);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(100, 36);
            this.btnConnect.TabIndex = 6;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(210)))), ((int)(((byte)(210)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Roboto", 12F);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnCancel.Location = new System.Drawing.Point(230, 396);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 36);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // pnlPassword
            // 
            this.pnlPassword.BackColor = System.Drawing.Color.White;
            this.pnlPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPassword.Controls.Add(this.txtPassword);
            this.pnlPassword.Location = new System.Drawing.Point(20, 340);
            this.pnlPassword.Name = "pnlPassword";
            this.pnlPassword.Padding = new System.Windows.Forms.Padding(6);
            this.pnlPassword.Size = new System.Drawing.Size(440, 34);
            this.pnlPassword.TabIndex = 4;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.Font = new System.Drawing.Font("Roboto", 12F);
            this.txtPassword.Location = new System.Drawing.Point(6, 6);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(426, 20);
            this.txtPassword.TabIndex = 0;
            // 
            // lblPassword
            // 
            this.lblPassword.Font = new System.Drawing.Font("Roboto", 11F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblPassword.Location = new System.Drawing.Point(20, 316);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(440, 20);
            this.lblPassword.TabIndex = 7;
            this.lblPassword.Text = "Password";
            // 
            // pnlUsername
            // 
            this.pnlUsername.BackColor = System.Drawing.Color.White;
            this.pnlUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUsername.Controls.Add(this.txtUsername);
            this.pnlUsername.Location = new System.Drawing.Point(20, 266);
            this.pnlUsername.Name = "pnlUsername";
            this.pnlUsername.Padding = new System.Windows.Forms.Padding(6);
            this.pnlUsername.Size = new System.Drawing.Size(440, 34);
            this.pnlUsername.TabIndex = 3;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.White;
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUsername.Font = new System.Drawing.Font("Roboto", 12F);
            this.txtUsername.Location = new System.Drawing.Point(6, 6);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(426, 20);
            this.txtUsername.TabIndex = 0;
            // 
            // lblUsername
            // 
            this.lblUsername.Font = new System.Drawing.Font("Roboto", 11F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblUsername.Location = new System.Drawing.Point(20, 242);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(440, 20);
            this.lblUsername.TabIndex = 8;
            this.lblUsername.Text = "Username  (leave blank for Windows Authentication)";
            // 
            // pnlMerchantDb
            // 
            this.pnlMerchantDb.BackColor = System.Drawing.Color.White;
            this.pnlMerchantDb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMerchantDb.Controls.Add(this.txtMerchantDb);
            this.pnlMerchantDb.Location = new System.Drawing.Point(20, 192);
            this.pnlMerchantDb.Name = "pnlMerchantDb";
            this.pnlMerchantDb.Padding = new System.Windows.Forms.Padding(6);
            this.pnlMerchantDb.Size = new System.Drawing.Size(440, 34);
            this.pnlMerchantDb.TabIndex = 2;
            // 
            // txtMerchantDb
            // 
            this.txtMerchantDb.BackColor = System.Drawing.Color.White;
            this.txtMerchantDb.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMerchantDb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMerchantDb.Font = new System.Drawing.Font("Roboto", 12F);
            this.txtMerchantDb.Location = new System.Drawing.Point(6, 6);
            this.txtMerchantDb.Name = "txtMerchantDb";
            this.txtMerchantDb.Size = new System.Drawing.Size(426, 20);
            this.txtMerchantDb.TabIndex = 0;
            this.txtMerchantDb.Text = "Merchant";
            // 
            // lblMerchantDb
            // 
            this.lblMerchantDb.Font = new System.Drawing.Font("Roboto", 11F);
            this.lblMerchantDb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblMerchantDb.Location = new System.Drawing.Point(20, 168);
            this.lblMerchantDb.Name = "lblMerchantDb";
            this.lblMerchantDb.Size = new System.Drawing.Size(440, 20);
            this.lblMerchantDb.TabIndex = 9;
            this.lblMerchantDb.Text = "Merchant Database";
            // 
            // pnlPosDb
            // 
            this.pnlPosDb.BackColor = System.Drawing.Color.White;
            this.pnlPosDb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPosDb.Controls.Add(this.txtPosDb);
            this.pnlPosDb.Location = new System.Drawing.Point(20, 118);
            this.pnlPosDb.Name = "pnlPosDb";
            this.pnlPosDb.Padding = new System.Windows.Forms.Padding(6);
            this.pnlPosDb.Size = new System.Drawing.Size(440, 34);
            this.pnlPosDb.TabIndex = 1;
            // 
            // txtPosDb
            // 
            this.txtPosDb.BackColor = System.Drawing.Color.White;
            this.txtPosDb.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPosDb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPosDb.Font = new System.Drawing.Font("Roboto", 12F);
            this.txtPosDb.Location = new System.Drawing.Point(6, 6);
            this.txtPosDb.Name = "txtPosDb";
            this.txtPosDb.Size = new System.Drawing.Size(426, 20);
            this.txtPosDb.TabIndex = 0;
            this.txtPosDb.Text = "BLogicPOS7";
            // 
            // lblPosDb
            // 
            this.lblPosDb.Font = new System.Drawing.Font("Roboto", 11F);
            this.lblPosDb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblPosDb.Location = new System.Drawing.Point(20, 94);
            this.lblPosDb.Name = "lblPosDb";
            this.lblPosDb.Size = new System.Drawing.Size(440, 20);
            this.lblPosDb.TabIndex = 10;
            this.lblPosDb.Text = "BLogicPOS7 Database";
            // 
            // pnlServer
            // 
            this.pnlServer.BackColor = System.Drawing.Color.White;
            this.pnlServer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlServer.Controls.Add(this.txtServer);
            this.pnlServer.Location = new System.Drawing.Point(20, 44);
            this.pnlServer.Name = "pnlServer";
            this.pnlServer.Padding = new System.Windows.Forms.Padding(6);
            this.pnlServer.Size = new System.Drawing.Size(440, 34);
            this.pnlServer.TabIndex = 0;
            // 
            // txtServer
            // 
            this.txtServer.BackColor = System.Drawing.Color.White;
            this.txtServer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtServer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtServer.Font = new System.Drawing.Font("Roboto", 12F);
            this.txtServer.Location = new System.Drawing.Point(6, 6);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(426, 20);
            this.txtServer.TabIndex = 0;
            this.txtServer.Text = ".";
            // 
            // lblServer
            // 
            this.lblServer.Font = new System.Drawing.Font("Roboto", 11F);
            this.lblServer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblServer.Location = new System.Drawing.Point(20, 20);
            this.lblServer.Name = "lblServer";
            this.lblServer.Size = new System.Drawing.Size(440, 20);
            this.lblServer.TabIndex = 11;
            this.lblServer.Text = "Server Name";
            // 
            // pnlSeparator
            // 
            this.pnlSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(210)))), ((int)(((byte)(210)))));
            this.pnlSeparator.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSeparator.Location = new System.Drawing.Point(0, 50);
            this.pnlSeparator.Name = "pnlSeparator";
            this.pnlSeparator.Size = new System.Drawing.Size(478, 1);
            this.pnlSeparator.TabIndex = 1;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.lblClose);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(478, 50);
            this.pnlTop.TabIndex = 0;
            // 
            // lblClose
            // 
            this.lblClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblClose.Font = new System.Drawing.Font("Roboto", 13F, System.Drawing.FontStyle.Bold);
            this.lblClose.Location = new System.Drawing.Point(434, 5);
            this.lblClose.Name = "lblClose";
            this.lblClose.Size = new System.Drawing.Size(40, 40);
            this.lblClose.TabIndex = 0;
            this.lblClose.Text = "✕";
            this.lblClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Cursor = System.Windows.Forms.Cursors.SizeAll;
            this.lblTitle.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 13);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(192, 23);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Database Connection";
            // 
            // DbConnectionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(480, 500);
            this.Controls.Add(this.pnlContainer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DbConnectionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Database Connection";
            this.pnlContainer.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            this.pnlPassword.ResumeLayout(false);
            this.pnlPassword.PerformLayout();
            this.pnlUsername.ResumeLayout(false);
            this.pnlUsername.PerformLayout();
            this.pnlMerchantDb.ResumeLayout(false);
            this.pnlMerchantDb.PerformLayout();
            this.pnlPosDb.ResumeLayout(false);
            this.pnlPosDb.PerformLayout();
            this.pnlServer.ResumeLayout(false);
            this.pnlServer.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel  pnlContainer;
        private System.Windows.Forms.Panel  pnlTop;
        private System.Windows.Forms.Panel  pnlSeparator;
        private System.Windows.Forms.Panel  pnlBody;
        private System.Windows.Forms.Label  lblTitle;
        private System.Windows.Forms.Label  lblClose;
        private System.Windows.Forms.Label  lblServer;
        private System.Windows.Forms.Panel  pnlServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label  lblPosDb;
        private System.Windows.Forms.Panel  pnlPosDb;
        private System.Windows.Forms.TextBox txtPosDb;
        private System.Windows.Forms.Label  lblMerchantDb;
        private System.Windows.Forms.Panel  pnlMerchantDb;
        private System.Windows.Forms.TextBox txtMerchantDb;
        private System.Windows.Forms.Label  lblUsername;
        private System.Windows.Forms.Panel  pnlUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label  lblPassword;
        private System.Windows.Forms.Panel  pnlPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnConnect;
    }
}
