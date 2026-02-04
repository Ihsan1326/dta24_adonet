namespace SimpleDbGui
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            gridCustomers = new DataGridView();
            grpCustomer = new GroupBox();
            btnShowOrders = new Button();
            btnDelete = new Button();
            btnRevert = new Button();
            btnSave = new Button();
            btnNew = new Button();
            txtID = new TextBox();
            label9 = new Label();
            txtCity = new TextBox();
            label8 = new Label();
            txtZip = new TextBox();
            label7 = new Label();
            txtStreet = new TextBox();
            label6 = new Label();
            txtFirstname = new TextBox();
            label5 = new Label();
            txtName = new TextBox();
            label4 = new Label();
            grpConnection = new GroupBox();
            txtDbName = new TextBox();
            label11 = new Label();
            cbSource = new ComboBox();
            label10 = new Label();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            txtHostname = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnDisconnect = new Button();
            btnConnect = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridCustomers).BeginInit();
            grpCustomer.SuspendLayout();
            grpConnection.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(gridCustomers);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(grpCustomer);
            splitContainer1.Panel2.Controls.Add(grpConnection);
            splitContainer1.Size = new Size(800, 498);
            splitContainer1.SplitterDistance = 495;
            splitContainer1.TabIndex = 0;
            // 
            // gridCustomers
            // 
            gridCustomers.AllowUserToAddRows = false;
            gridCustomers.AllowUserToDeleteRows = false;
            gridCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridCustomers.Location = new Point(12, 12);
            gridCustomers.MultiSelect = false;
            gridCustomers.Name = "gridCustomers";
            gridCustomers.ReadOnly = true;
            gridCustomers.Size = new Size(480, 469);
            gridCustomers.TabIndex = 0;
            gridCustomers.SelectionChanged += gridCustomers_SelectionChanged;
            // 
            // grpCustomer
            // 
            grpCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpCustomer.Controls.Add(btnShowOrders);
            grpCustomer.Controls.Add(btnDelete);
            grpCustomer.Controls.Add(btnRevert);
            grpCustomer.Controls.Add(btnSave);
            grpCustomer.Controls.Add(btnNew);
            grpCustomer.Controls.Add(txtID);
            grpCustomer.Controls.Add(label9);
            grpCustomer.Controls.Add(txtCity);
            grpCustomer.Controls.Add(label8);
            grpCustomer.Controls.Add(txtZip);
            grpCustomer.Controls.Add(label7);
            grpCustomer.Controls.Add(txtStreet);
            grpCustomer.Controls.Add(label6);
            grpCustomer.Controls.Add(txtFirstname);
            grpCustomer.Controls.Add(label5);
            grpCustomer.Controls.Add(txtName);
            grpCustomer.Controls.Add(label4);
            grpCustomer.Location = new Point(3, 218);
            grpCustomer.Name = "grpCustomer";
            grpCustomer.Size = new Size(286, 263);
            grpCustomer.TabIndex = 1;
            grpCustomer.TabStop = false;
            grpCustomer.Text = "Customer Data";
            // 
            // btnShowOrders
            // 
            btnShowOrders.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnShowOrders.Location = new Point(124, 21);
            btnShowOrders.Name = "btnShowOrders";
            btnShowOrders.Size = new Size(156, 23);
            btnShowOrders.TabIndex = 1;
            btnShowOrders.Text = "Show orders";
            btnShowOrders.UseVisualStyleBackColor = true;
            btnShowOrders.Click += btnShowOrders_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDelete.Location = new Point(124, 234);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 21;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRevert
            // 
            btnRevert.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRevert.Location = new Point(205, 205);
            btnRevert.Name = "btnRevert";
            btnRevert.Size = new Size(75, 23);
            btnRevert.TabIndex = 20;
            btnRevert.Text = "Revert";
            btnRevert.UseVisualStyleBackColor = true;
            btnRevert.Click += btnRevert_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(205, 234);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnNew
            // 
            btnNew.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnNew.Location = new Point(6, 234);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(75, 23);
            btnNew.TabIndex = 10;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // txtID
            // 
            txtID.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtID.Enabled = false;
            txtID.Location = new Point(74, 22);
            txtID.Name = "txtID";
            txtID.Size = new Size(44, 23);
            txtID.TabIndex = 0;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 25);
            label9.Name = "label9";
            label9.Size = new Size(18, 15);
            label9.TabIndex = 16;
            label9.Text = "ID";
            // 
            // txtCity
            // 
            txtCity.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCity.Location = new Point(74, 167);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(206, 23);
            txtCity.TabIndex = 6;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 170);
            label8.Name = "label8";
            label8.Size = new Size(28, 15);
            label8.TabIndex = 14;
            label8.Text = "City";
            // 
            // txtZip
            // 
            txtZip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtZip.Location = new Point(74, 138);
            txtZip.Name = "txtZip";
            txtZip.Size = new Size(206, 23);
            txtZip.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 141);
            label7.Name = "label7";
            label7.Size = new Size(55, 15);
            label7.TabIndex = 12;
            label7.Text = "Zip Code";
            // 
            // txtStreet
            // 
            txtStreet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtStreet.Location = new Point(74, 109);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(206, 23);
            txtStreet.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 112);
            label6.Name = "label6";
            label6.Size = new Size(37, 15);
            label6.TabIndex = 10;
            label6.Text = "Street";
            // 
            // txtFirstname
            // 
            txtFirstname.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFirstname.Location = new Point(74, 80);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(206, 23);
            txtFirstname.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 83);
            label5.Name = "label5";
            label5.Size = new Size(59, 15);
            label5.TabIndex = 8;
            label5.Text = "Firstname";
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.Location = new Point(74, 51);
            txtName.Name = "txtName";
            txtName.Size = new Size(206, 23);
            txtName.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 54);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 6;
            label4.Text = "Name";
            // 
            // grpConnection
            // 
            grpConnection.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpConnection.Controls.Add(txtDbName);
            grpConnection.Controls.Add(label11);
            grpConnection.Controls.Add(cbSource);
            grpConnection.Controls.Add(label10);
            grpConnection.Controls.Add(txtPassword);
            grpConnection.Controls.Add(txtUsername);
            grpConnection.Controls.Add(txtHostname);
            grpConnection.Controls.Add(label3);
            grpConnection.Controls.Add(label2);
            grpConnection.Controls.Add(label1);
            grpConnection.Controls.Add(btnDisconnect);
            grpConnection.Controls.Add(btnConnect);
            grpConnection.Location = new Point(3, 12);
            grpConnection.Name = "grpConnection";
            grpConnection.Size = new Size(286, 201);
            grpConnection.TabIndex = 0;
            grpConnection.TabStop = false;
            grpConnection.Text = "Connection";
            // 
            // txtDbName
            // 
            txtDbName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDbName.Location = new Point(74, 56);
            txtDbName.Name = "txtDbName";
            txtDbName.Size = new Size(206, 23);
            txtDbName.TabIndex = 9;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 59);
            label11.Name = "label11";
            label11.Size = new Size(55, 15);
            label11.TabIndex = 10;
            label11.Text = "Database";
            // 
            // cbSource
            // 
            cbSource.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cbSource.Location = new Point(74, 27);
            cbSource.Name = "cbSource";
            cbSource.Size = new Size(206, 23);
            cbSource.TabIndex = 0;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 30);
            label10.Name = "label10";
            label10.Size = new Size(43, 15);
            label10.TabIndex = 8;
            label10.Text = "Source";
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Location = new Point(74, 143);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(206, 23);
            txtPassword.TabIndex = 3;
            // 
            // txtUsername
            // 
            txtUsername.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.Location = new Point(74, 114);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(206, 23);
            txtUsername.TabIndex = 2;
            // 
            // txtHostname
            // 
            txtHostname.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHostname.Location = new Point(74, 85);
            txtHostname.Name = "txtHostname";
            txtHostname.Size = new Size(206, 23);
            txtHostname.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 146);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 4;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 117);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 3;
            label2.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 88);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 2;
            label1.Text = "Hostname";
            // 
            // btnDisconnect
            // 
            btnDisconnect.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDisconnect.Location = new Point(124, 172);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(75, 23);
            btnDisconnect.TabIndex = 1;
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // btnConnect
            // 
            btnConnect.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConnect.Location = new Point(205, 172);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(75, 23);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 498);
            Controls.Add(splitContainer1);
            Name = "MainForm";
            Text = "MainForm";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridCustomers).EndInit();
            grpCustomer.ResumeLayout(false);
            grpCustomer.PerformLayout();
            grpConnection.ResumeLayout(false);
            grpConnection.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private GroupBox grpConnection;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private TextBox txtHostname;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnDisconnect;
        private Button btnConnect;
        private GroupBox grpCustomer;
        private TextBox txtName;
        private Label label4;
        private Button btnDelete;
        private Button btnRevert;
        private Button btnSave;
        private Button btnNew;
        private TextBox txtID;
        private Label label9;
        private TextBox txtCity;
        private Label label8;
        private TextBox txtZip;
        private Label label7;
        private TextBox txtStreet;
        private Label label6;
        private TextBox txtFirstname;
        private Label label5;
        private DataGridView gridCustomers;
        private Button btnShowOrders;
        private ComboBox cbSource;
        private Label label10;
        private TextBox txtDbName;
        private Label label11;
    }
}