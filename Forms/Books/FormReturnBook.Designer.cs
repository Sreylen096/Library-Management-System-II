namespace ProjectLibrary.Forms.Book
{
    partial class FormReturnBook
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormReturnBook));
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges1 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges2 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges3 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtStaffName = new Guna.UI2.WinForms.Guna2TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cboStaffID = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtMemberName = new Guna.UI2.WinForms.Guna2TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboMemberID = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dpReturnDate = new Bunifu.UI.WinForms.BunifuDatePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.txtReturnID = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.bunifuGroupBox1 = new Bunifu.UI.WinForms.BunifuGroupBox();
            this.txtBorrowID = new Guna.UI2.WinForms.Guna2TextBox();
            this.cboBookTitle = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbRipped = new Guna.UI.WinForms.GunaCheckBox();
            this.txtFineAmount = new Guna.UI2.WinForms.Guna2TextBox();
            this.dpReturnDetailDueDate = new Bunifu.UI.WinForms.BunifuDatePicker();
            this.txtBookCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnDeleteDetail = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            this.btnUpdateDetail = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            this.btnBorrowDetailInsert = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            this.dpBorrowDate = new Bunifu.UI.WinForms.BunifuDatePicker();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgvReturnBook = new Guna.UI2.WinForms.Guna2DataGridView();
            this.BorrowID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BookCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BookTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BorrowDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ripped = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FineAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtReturnSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ptbForm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.panelCenter.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.bunifuGroupBox1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturnBook)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Text = "សងសៀវភៅ";
            // 
            // ptbForm
            // 
            this.ptbForm.ImageFlip = Guna.UI2.WinForms.Enums.FlipOrientation.Normal;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.ImageFlip = Guna.UI2.WinForms.Enums.FlipOrientation.Normal;
            this.guna2PictureBox1.Size = new System.Drawing.Size(874, 60);
            // 
            // btnInsert
            // 
            this.btnInsert.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnInsert.BackgroundImage")));
            this.btnInsert.OnDisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnInsert.OnDisabledState.BorderRadius = 15;
            this.btnInsert.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnInsert.OnDisabledState.BorderThickness = 1;
            this.btnInsert.OnDisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnInsert.OnDisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnInsert.OnDisabledState.IconLeftImage = null;
            this.btnInsert.OnDisabledState.IconRightImage = null;
            this.btnInsert.onHoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnInsert.onHoverState.BorderRadius = 15;
            this.btnInsert.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnInsert.onHoverState.BorderThickness = 1;
            this.btnInsert.onHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnInsert.onHoverState.ForeColor = System.Drawing.Color.White;
            this.btnInsert.onHoverState.IconLeftImage = null;
            this.btnInsert.onHoverState.IconRightImage = null;
            this.btnInsert.OnIdleState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnInsert.OnIdleState.BorderRadius = 15;
            this.btnInsert.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnInsert.OnIdleState.BorderThickness = 1;
            this.btnInsert.OnIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnInsert.OnIdleState.ForeColor = System.Drawing.Color.White;
            this.btnInsert.OnIdleState.IconLeftImage = null;
            this.btnInsert.OnIdleState.IconRightImage = null;
            this.btnInsert.OnPressedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(55)))));
            this.btnInsert.OnPressedState.BorderRadius = 15;
            this.btnInsert.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnInsert.OnPressedState.BorderThickness = 1;
            this.btnInsert.OnPressedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnInsert.OnPressedState.ForeColor = System.Drawing.Color.White;
            this.btnInsert.OnPressedState.IconLeftImage = null;
            this.btnInsert.OnPressedState.IconRightImage = null;
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnUpdate.BackgroundImage")));
            this.btnUpdate.OnDisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnUpdate.OnDisabledState.BorderRadius = 15;
            this.btnUpdate.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnUpdate.OnDisabledState.BorderThickness = 1;
            this.btnUpdate.OnDisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnUpdate.OnDisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnUpdate.OnDisabledState.IconLeftImage = null;
            this.btnUpdate.OnDisabledState.IconRightImage = null;
            this.btnUpdate.onHoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnUpdate.onHoverState.BorderRadius = 15;
            this.btnUpdate.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnUpdate.onHoverState.BorderThickness = 1;
            this.btnUpdate.onHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnUpdate.onHoverState.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.onHoverState.IconLeftImage = null;
            this.btnUpdate.onHoverState.IconRightImage = null;
            this.btnUpdate.OnIdleState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnUpdate.OnIdleState.BorderRadius = 15;
            this.btnUpdate.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnUpdate.OnIdleState.BorderThickness = 1;
            this.btnUpdate.OnIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnUpdate.OnIdleState.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.OnIdleState.IconLeftImage = null;
            this.btnUpdate.OnIdleState.IconRightImage = null;
            this.btnUpdate.OnPressedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(55)))));
            this.btnUpdate.OnPressedState.BorderRadius = 15;
            this.btnUpdate.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnUpdate.OnPressedState.BorderThickness = 1;
            this.btnUpdate.OnPressedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnUpdate.OnPressedState.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.OnPressedState.IconLeftImage = null;
            this.btnUpdate.OnPressedState.IconRightImage = null;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDelete.BackgroundImage")));
            this.btnDelete.Location = new System.Drawing.Point(784, 20);
            this.btnDelete.OnDisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnDelete.OnDisabledState.BorderRadius = 15;
            this.btnDelete.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnDelete.OnDisabledState.BorderThickness = 1;
            this.btnDelete.OnDisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnDelete.OnDisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnDelete.OnDisabledState.IconLeftImage = null;
            this.btnDelete.OnDisabledState.IconRightImage = null;
            this.btnDelete.onHoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnDelete.onHoverState.BorderRadius = 15;
            this.btnDelete.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnDelete.onHoverState.BorderThickness = 1;
            this.btnDelete.onHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnDelete.onHoverState.ForeColor = System.Drawing.Color.White;
            this.btnDelete.onHoverState.IconLeftImage = null;
            this.btnDelete.onHoverState.IconRightImage = null;
            this.btnDelete.OnIdleState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDelete.OnIdleState.BorderRadius = 15;
            this.btnDelete.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnDelete.OnIdleState.BorderThickness = 1;
            this.btnDelete.OnIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnDelete.OnIdleState.ForeColor = System.Drawing.Color.White;
            this.btnDelete.OnIdleState.IconLeftImage = null;
            this.btnDelete.OnIdleState.IconRightImage = null;
            this.btnDelete.OnPressedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(55)))));
            this.btnDelete.OnPressedState.BorderRadius = 15;
            this.btnDelete.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnDelete.OnPressedState.BorderThickness = 1;
            this.btnDelete.OnPressedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnDelete.OnPressedState.ForeColor = System.Drawing.Color.White;
            this.btnDelete.OnPressedState.IconLeftImage = null;
            this.btnDelete.OnPressedState.IconRightImage = null;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCancel.BackgroundImage")));
            this.btnCancel.OnDisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnCancel.OnDisabledState.BorderRadius = 15;
            this.btnCancel.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnCancel.OnDisabledState.BorderThickness = 1;
            this.btnCancel.OnDisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnCancel.OnDisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnCancel.OnDisabledState.IconLeftImage = null;
            this.btnCancel.OnDisabledState.IconRightImage = null;
            this.btnCancel.onHoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnCancel.onHoverState.BorderRadius = 15;
            this.btnCancel.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnCancel.onHoverState.BorderThickness = 1;
            this.btnCancel.onHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnCancel.onHoverState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(118)))), ((int)(((byte)(118)))));
            this.btnCancel.onHoverState.IconLeftImage = null;
            this.btnCancel.onHoverState.IconRightImage = null;
            this.btnCancel.OnIdleState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnCancel.OnIdleState.BorderRadius = 15;
            this.btnCancel.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnCancel.OnIdleState.BorderThickness = 1;
            this.btnCancel.OnIdleState.FillColor = System.Drawing.Color.Transparent;
            this.btnCancel.OnIdleState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(118)))), ((int)(((byte)(118)))));
            this.btnCancel.OnIdleState.IconLeftImage = null;
            this.btnCancel.OnIdleState.IconRightImage = null;
            this.btnCancel.OnPressedState.BorderColor = System.Drawing.Color.Transparent;
            this.btnCancel.OnPressedState.BorderRadius = 15;
            this.btnCancel.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnCancel.OnPressedState.BorderThickness = 1;
            this.btnCancel.OnPressedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnCancel.OnPressedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(118)))), ((int)(((byte)(118)))));
            this.btnCancel.OnPressedState.IconLeftImage = null;
            this.btnCancel.OnPressedState.IconRightImage = null;
            // 
            // panelCenter
            // 
            this.panelCenter.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panelCenter.BackgroundImage")));
            this.panelCenter.Controls.Add(this.panel3);
            this.panelCenter.Controls.Add(this.panel2);
            this.panelCenter.Controls.Add(this.panel1);
            this.panelCenter.Size = new System.Drawing.Size(914, 593);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtStaffName);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.cboStaffID);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtMemberName);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cboMemberID);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dpReturnDate);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtReturnID);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(20, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(876, 150);
            this.panel1.TabIndex = 2;
            // 
            // txtStaffName
            // 
            this.txtStaffName.BorderRadius = 5;
            this.txtStaffName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtStaffName.DefaultText = "";
            this.txtStaffName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtStaffName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtStaffName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtStaffName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtStaffName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtStaffName.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStaffName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtStaffName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtStaffName.Location = new System.Drawing.Point(604, 108);
            this.txtStaffName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtStaffName.Name = "txtStaffName";
            this.txtStaffName.PasswordChar = '\0';
            this.txtStaffName.PlaceholderText = "ឈ្មោះបុគ្គលិក";
            this.txtStaffName.SelectedText = "";
            this.txtStaffName.Size = new System.Drawing.Size(265, 37);
            this.txtStaffName.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label6.Location = new System.Drawing.Point(600, 80);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(115, 29);
            this.label6.TabIndex = 10;
            this.label6.Text = "ឈ្មោះបុគ្គលិក";
            // 
            // cboStaffID
            // 
            this.cboStaffID.BackColor = System.Drawing.Color.Transparent;
            this.cboStaffID.BorderRadius = 5;
            this.cboStaffID.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboStaffID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStaffID.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.cboStaffID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.cboStaffID.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStaffID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cboStaffID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.cboStaffID.IntegralHeight = false;
            this.cboStaffID.ItemHeight = 30;
            this.cboStaffID.Location = new System.Drawing.Point(306, 108);
            this.cboStaffID.MaxDropDownItems = 4;
            this.cboStaffID.Name = "cboStaffID";
            this.cboStaffID.Size = new System.Drawing.Size(265, 36);
            this.cboStaffID.TabIndex = 9;
            this.cboStaffID.SelectedIndexChanged += new System.EventHandler(this.cboStaffID_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label5.Location = new System.Drawing.Point(303, 80);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 29);
            this.label5.TabIndex = 8;
            this.label5.Text = "លេខកូដបុគ្គលិក";
            // 
            // txtMemberName
            // 
            this.txtMemberName.BorderRadius = 5;
            this.txtMemberName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMemberName.DefaultText = "";
            this.txtMemberName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtMemberName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtMemberName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMemberName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMemberName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtMemberName.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMemberName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtMemberName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtMemberName.Location = new System.Drawing.Point(7, 107);
            this.txtMemberName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMemberName.Name = "txtMemberName";
            this.txtMemberName.PasswordChar = '\0';
            this.txtMemberName.PlaceholderText = "ឈ្មោះសមាជិក";
            this.txtMemberName.SelectedText = "";
            this.txtMemberName.Size = new System.Drawing.Size(265, 37);
            this.txtMemberName.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label4.Location = new System.Drawing.Point(6, 80);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 29);
            this.label4.TabIndex = 6;
            this.label4.Text = "ឈ្មោះសមាជិក";
            // 
            // cboMemberID
            // 
            this.cboMemberID.BackColor = System.Drawing.Color.Transparent;
            this.cboMemberID.BorderRadius = 5;
            this.cboMemberID.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboMemberID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMemberID.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.cboMemberID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.cboMemberID.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboMemberID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cboMemberID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.cboMemberID.IntegralHeight = false;
            this.cboMemberID.ItemHeight = 30;
            this.cboMemberID.Location = new System.Drawing.Point(604, 33);
            this.cboMemberID.MaxDropDownItems = 4;
            this.cboMemberID.Name = "cboMemberID";
            this.cboMemberID.Size = new System.Drawing.Size(265, 36);
            this.cboMemberID.TabIndex = 5;
            this.cboMemberID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboMemberID_KeyDown);
            this.cboMemberID.Leave += new System.EventHandler(this.cboMemberID_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label3.Location = new System.Drawing.Point(600, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 29);
            this.label3.TabIndex = 4;
            this.label3.Text = "លេខកូដសមាជិក";
            // 
            // dpReturnDate
            // 
            this.dpReturnDate.BackColor = System.Drawing.Color.Transparent;
            this.dpReturnDate.BorderRadius = 5;
            this.dpReturnDate.CalendarFont = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dpReturnDate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.dpReturnDate.Color = System.Drawing.Color.Silver;
            this.dpReturnDate.DateBorderThickness = Bunifu.UI.WinForms.BunifuDatePicker.BorderThickness.Thin;
            this.dpReturnDate.DateTextAlign = Bunifu.UI.WinForms.BunifuDatePicker.TextAlign.Left;
            this.dpReturnDate.DisabledColor = System.Drawing.Color.Gray;
            this.dpReturnDate.DisplayWeekNumbers = false;
            this.dpReturnDate.DPHeight = 0;
            this.dpReturnDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dpReturnDate.FillDatePicker = false;
            this.dpReturnDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dpReturnDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.dpReturnDate.Icon = ((System.Drawing.Image)(resources.GetObject("dpReturnDate.Icon")));
            this.dpReturnDate.IconColor = System.Drawing.Color.Gray;
            this.dpReturnDate.IconLocation = Bunifu.UI.WinForms.BunifuDatePicker.Indicator.Right;
            this.dpReturnDate.LeftTextMargin = 5;
            this.dpReturnDate.Location = new System.Drawing.Point(306, 32);
            this.dpReturnDate.MinimumSize = new System.Drawing.Size(4, 37);
            this.dpReturnDate.Name = "dpReturnDate";
            this.dpReturnDate.Size = new System.Drawing.Size(265, 37);
            this.dpReturnDate.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label2.Location = new System.Drawing.Point(303, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "ថ្ងៃសងសៀវភៅ";
            // 
            // txtReturnID
            // 
            this.txtReturnID.BorderRadius = 5;
            this.txtReturnID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtReturnID.DefaultText = "";
            this.txtReturnID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtReturnID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtReturnID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtReturnID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtReturnID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtReturnID.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReturnID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtReturnID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtReturnID.Location = new System.Drawing.Point(7, 32);
            this.txtReturnID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtReturnID.Name = "txtReturnID";
            this.txtReturnID.PasswordChar = '\0';
            this.txtReturnID.PlaceholderText = "លេខកូដសងសៀវភៅ";
            this.txtReturnID.ReadOnly = true;
            this.txtReturnID.SelectedText = "";
            this.txtReturnID.Size = new System.Drawing.Size(265, 37);
            this.txtReturnID.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label1.Location = new System.Drawing.Point(3, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(169, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "លេខកូដសងសៀវភៅ";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.bunifuGroupBox1);
            this.panel2.Location = new System.Drawing.Point(20, 149);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(876, 180);
            this.panel2.TabIndex = 3;
            // 
            // bunifuGroupBox1
            // 
            this.bunifuGroupBox1.BorderColor = System.Drawing.Color.LightGray;
            this.bunifuGroupBox1.BorderRadius = 10;
            this.bunifuGroupBox1.BorderThickness = 1;
            this.bunifuGroupBox1.Controls.Add(this.txtBorrowID);
            this.bunifuGroupBox1.Controls.Add(this.cboBookTitle);
            this.bunifuGroupBox1.Controls.Add(this.cbRipped);
            this.bunifuGroupBox1.Controls.Add(this.txtFineAmount);
            this.bunifuGroupBox1.Controls.Add(this.dpReturnDetailDueDate);
            this.bunifuGroupBox1.Controls.Add(this.txtBookCode);
            this.bunifuGroupBox1.Controls.Add(this.btnDeleteDetail);
            this.bunifuGroupBox1.Controls.Add(this.btnUpdateDetail);
            this.bunifuGroupBox1.Controls.Add(this.btnBorrowDetailInsert);
            this.bunifuGroupBox1.Controls.Add(this.dpBorrowDate);
            this.bunifuGroupBox1.Font = new System.Drawing.Font("Kantumruy Pro SemiBold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuGroupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.bunifuGroupBox1.LabelAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.bunifuGroupBox1.LabelIndent = 10;
            this.bunifuGroupBox1.LineStyle = Bunifu.UI.WinForms.BunifuGroupBox.LineStyles.Solid;
            this.bunifuGroupBox1.Location = new System.Drawing.Point(10, 1);
            this.bunifuGroupBox1.Name = "bunifuGroupBox1";
            this.bunifuGroupBox1.Size = new System.Drawing.Size(856, 175);
            this.bunifuGroupBox1.TabIndex = 1;
            this.bunifuGroupBox1.TabStop = false;
            this.bunifuGroupBox1.Text = "ព័ត៌មានលំអិត";
            // 
            // txtBorrowID
            // 
            this.txtBorrowID.BorderRadius = 5;
            this.txtBorrowID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBorrowID.DefaultText = "";
            this.txtBorrowID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtBorrowID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtBorrowID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBorrowID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBorrowID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtBorrowID.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBorrowID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtBorrowID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtBorrowID.Location = new System.Drawing.Point(16, 26);
            this.txtBorrowID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBorrowID.Name = "txtBorrowID";
            this.txtBorrowID.PasswordChar = '\0';
            this.txtBorrowID.PlaceholderText = "លេខកូដខ្ចីសៀវភៅ";
            this.txtBorrowID.ReadOnly = true;
            this.txtBorrowID.SelectedText = "";
            this.txtBorrowID.Size = new System.Drawing.Size(260, 37);
            this.txtBorrowID.TabIndex = 18;
            // 
            // cboBookTitle
            // 
            this.cboBookTitle.BackColor = System.Drawing.Color.Transparent;
            this.cboBookTitle.BorderRadius = 5;
            this.cboBookTitle.DisplayMember = "Members";
            this.cboBookTitle.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboBookTitle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBookTitle.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.cboBookTitle.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.cboBookTitle.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F);
            this.cboBookTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cboBookTitle.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.cboBookTitle.IntegralHeight = false;
            this.cboBookTitle.ItemHeight = 30;
            this.cboBookTitle.Location = new System.Drawing.Point(16, 80);
            this.cboBookTitle.MaxDropDownItems = 4;
            this.cboBookTitle.Name = "cboBookTitle";
            this.cboBookTitle.Size = new System.Drawing.Size(260, 36);
            this.cboBookTitle.TabIndex = 17;
            // 
            // cbRipped
            // 
            this.cbRipped.BaseColor = System.Drawing.Color.White;
            this.cbRipped.CheckedOffColor = System.Drawing.Color.Gray;
            this.cbRipped.CheckedOnColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.cbRipped.FillColor = System.Drawing.Color.White;
            this.cbRipped.Location = new System.Drawing.Point(16, 133);
            this.cbRipped.Name = "cbRipped";
            this.cbRipped.Size = new System.Drawing.Size(94, 20);
            this.cbRipped.TabIndex = 15;
            this.cbRipped.Text = "រហែក/បាត់";
            // 
            // txtFineAmount
            // 
            this.txtFineAmount.BorderRadius = 5;
            this.txtFineAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFineAmount.DefaultText = "";
            this.txtFineAmount.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtFineAmount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtFineAmount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFineAmount.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtFineAmount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtFineAmount.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFineAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtFineAmount.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtFineAmount.Location = new System.Drawing.Point(585, 79);
            this.txtFineAmount.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtFineAmount.Name = "txtFineAmount";
            this.txtFineAmount.PasswordChar = '\0';
            this.txtFineAmount.PlaceholderText = "ទឹកប្រាក់ផាកពិន័យ";
            this.txtFineAmount.SelectedText = "";
            this.txtFineAmount.Size = new System.Drawing.Size(260, 37);
            this.txtFineAmount.TabIndex = 12;
            // 
            // dpReturnDetailDueDate
            // 
            this.dpReturnDetailDueDate.BackColor = System.Drawing.Color.Transparent;
            this.dpReturnDetailDueDate.BorderRadius = 5;
            this.dpReturnDetailDueDate.CalendarFont = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dpReturnDetailDueDate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.dpReturnDetailDueDate.Color = System.Drawing.Color.Silver;
            this.dpReturnDetailDueDate.DateBorderThickness = Bunifu.UI.WinForms.BunifuDatePicker.BorderThickness.Thin;
            this.dpReturnDetailDueDate.DateTextAlign = Bunifu.UI.WinForms.BunifuDatePicker.TextAlign.Left;
            this.dpReturnDetailDueDate.DisabledColor = System.Drawing.Color.Gray;
            this.dpReturnDetailDueDate.DisplayWeekNumbers = false;
            this.dpReturnDetailDueDate.DPHeight = 0;
            this.dpReturnDetailDueDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dpReturnDetailDueDate.FillDatePicker = false;
            this.dpReturnDetailDueDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dpReturnDetailDueDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.dpReturnDetailDueDate.Icon = ((System.Drawing.Image)(resources.GetObject("dpReturnDetailDueDate.Icon")));
            this.dpReturnDetailDueDate.IconColor = System.Drawing.Color.Gray;
            this.dpReturnDetailDueDate.IconLocation = Bunifu.UI.WinForms.BunifuDatePicker.Indicator.Right;
            this.dpReturnDetailDueDate.LeftTextMargin = 5;
            this.dpReturnDetailDueDate.Location = new System.Drawing.Point(296, 79);
            this.dpReturnDetailDueDate.MinimumSize = new System.Drawing.Size(4, 37);
            this.dpReturnDetailDueDate.Name = "dpReturnDetailDueDate";
            this.dpReturnDetailDueDate.Size = new System.Drawing.Size(265, 37);
            this.dpReturnDetailDueDate.TabIndex = 11;
            // 
            // txtBookCode
            // 
            this.txtBookCode.BorderRadius = 5;
            this.txtBookCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBookCode.DefaultText = "";
            this.txtBookCode.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtBookCode.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtBookCode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBookCode.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBookCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtBookCode.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBookCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtBookCode.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtBookCode.Location = new System.Drawing.Point(585, 26);
            this.txtBookCode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBookCode.Name = "txtBookCode";
            this.txtBookCode.PasswordChar = '\0';
            this.txtBookCode.PlaceholderText = "លេខកូដសៀវភៅ";
            this.txtBookCode.ReadOnly = true;
            this.txtBookCode.SelectedText = "";
            this.txtBookCode.Size = new System.Drawing.Size(260, 37);
            this.txtBookCode.TabIndex = 10;
            // 
            // btnDeleteDetail
            // 
            this.btnDeleteDetail.AllowAnimations = true;
            this.btnDeleteDetail.AllowMouseEffects = true;
            this.btnDeleteDetail.AllowToggling = false;
            this.btnDeleteDetail.AnimationSpeed = 200;
            this.btnDeleteDetail.AutoGenerateColors = false;
            this.btnDeleteDetail.AutoRoundBorders = false;
            this.btnDeleteDetail.AutoSizeLeftIcon = true;
            this.btnDeleteDetail.AutoSizeRightIcon = true;
            this.btnDeleteDetail.BackColor = System.Drawing.Color.Transparent;
            this.btnDeleteDetail.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnDeleteDetail.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDeleteDetail.BackgroundImage")));
            this.btnDeleteDetail.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnDeleteDetail.ButtonText = "លុប";
            this.btnDeleteDetail.ButtonTextMarginLeft = 0;
            this.btnDeleteDetail.ColorContrastOnClick = 45;
            this.btnDeleteDetail.ColorContrastOnHover = 45;
            this.btnDeleteDetail.Cursor = System.Windows.Forms.Cursors.Default;
            borderEdges1.BottomLeft = true;
            borderEdges1.BottomRight = true;
            borderEdges1.TopLeft = true;
            borderEdges1.TopRight = true;
            this.btnDeleteDetail.CustomizableEdges = borderEdges1;
            this.btnDeleteDetail.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnDeleteDetail.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnDeleteDetail.DisabledFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnDeleteDetail.DisabledForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnDeleteDetail.FocusState = Bunifu.UI.WinForms.BunifuButton.BunifuButton.ButtonStates.Pressed;
            this.btnDeleteDetail.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteDetail.ForeColor = System.Drawing.Color.White;
            this.btnDeleteDetail.IconLeftAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDeleteDetail.IconLeftCursor = System.Windows.Forms.Cursors.Default;
            this.btnDeleteDetail.IconLeftPadding = new System.Windows.Forms.Padding(11, 3, 3, 3);
            this.btnDeleteDetail.IconMarginLeft = 11;
            this.btnDeleteDetail.IconPadding = 10;
            this.btnDeleteDetail.IconRightAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDeleteDetail.IconRightCursor = System.Windows.Forms.Cursors.Default;
            this.btnDeleteDetail.IconRightPadding = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.btnDeleteDetail.IconSize = 25;
            this.btnDeleteDetail.IdleBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDeleteDetail.IdleBorderRadius = 15;
            this.btnDeleteDetail.IdleBorderThickness = 1;
            this.btnDeleteDetail.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnDeleteDetail.IdleIconLeftImage = null;
            this.btnDeleteDetail.IdleIconRightImage = null;
            this.btnDeleteDetail.IndicateFocus = false;
            this.btnDeleteDetail.Location = new System.Drawing.Point(747, 128);
            this.btnDeleteDetail.Name = "btnDeleteDetail";
            this.btnDeleteDetail.OnDisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnDeleteDetail.OnDisabledState.BorderRadius = 15;
            this.btnDeleteDetail.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnDeleteDetail.OnDisabledState.BorderThickness = 1;
            this.btnDeleteDetail.OnDisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnDeleteDetail.OnDisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnDeleteDetail.OnDisabledState.IconLeftImage = null;
            this.btnDeleteDetail.OnDisabledState.IconRightImage = null;
            this.btnDeleteDetail.onHoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnDeleteDetail.onHoverState.BorderRadius = 15;
            this.btnDeleteDetail.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnDeleteDetail.onHoverState.BorderThickness = 1;
            this.btnDeleteDetail.onHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(126)))), ((int)(((byte)(90)))));
            this.btnDeleteDetail.onHoverState.ForeColor = System.Drawing.Color.White;
            this.btnDeleteDetail.onHoverState.IconLeftImage = null;
            this.btnDeleteDetail.onHoverState.IconRightImage = null;
            this.btnDeleteDetail.OnIdleState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDeleteDetail.OnIdleState.BorderRadius = 15;
            this.btnDeleteDetail.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnDeleteDetail.OnIdleState.BorderThickness = 1;
            this.btnDeleteDetail.OnIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnDeleteDetail.OnIdleState.ForeColor = System.Drawing.Color.White;
            this.btnDeleteDetail.OnIdleState.IconLeftImage = null;
            this.btnDeleteDetail.OnIdleState.IconRightImage = null;
            this.btnDeleteDetail.OnPressedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnDeleteDetail.OnPressedState.BorderRadius = 15;
            this.btnDeleteDetail.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnDeleteDetail.OnPressedState.BorderThickness = 1;
            this.btnDeleteDetail.OnPressedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnDeleteDetail.OnPressedState.ForeColor = System.Drawing.Color.White;
            this.btnDeleteDetail.OnPressedState.IconLeftImage = null;
            this.btnDeleteDetail.OnPressedState.IconRightImage = null;
            this.btnDeleteDetail.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteDetail.TabIndex = 9;
            this.btnDeleteDetail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDeleteDetail.TextAlignment = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnDeleteDetail.TextMarginLeft = 0;
            this.btnDeleteDetail.TextPadding = new System.Windows.Forms.Padding(0);
            this.btnDeleteDetail.UseDefaultRadiusAndThickness = true;
            this.btnDeleteDetail.Click += new System.EventHandler(this.btnDeleteDetail_Click);
            // 
            // btnUpdateDetail
            // 
            this.btnUpdateDetail.AllowAnimations = true;
            this.btnUpdateDetail.AllowMouseEffects = true;
            this.btnUpdateDetail.AllowToggling = false;
            this.btnUpdateDetail.AnimationSpeed = 200;
            this.btnUpdateDetail.AutoGenerateColors = false;
            this.btnUpdateDetail.AutoRoundBorders = false;
            this.btnUpdateDetail.AutoSizeLeftIcon = true;
            this.btnUpdateDetail.AutoSizeRightIcon = true;
            this.btnUpdateDetail.BackColor = System.Drawing.Color.Transparent;
            this.btnUpdateDetail.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnUpdateDetail.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnUpdateDetail.BackgroundImage")));
            this.btnUpdateDetail.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnUpdateDetail.ButtonText = "កែប្រែ";
            this.btnUpdateDetail.ButtonTextMarginLeft = 0;
            this.btnUpdateDetail.ColorContrastOnClick = 45;
            this.btnUpdateDetail.ColorContrastOnHover = 45;
            this.btnUpdateDetail.Cursor = System.Windows.Forms.Cursors.Default;
            borderEdges2.BottomLeft = true;
            borderEdges2.BottomRight = true;
            borderEdges2.TopLeft = true;
            borderEdges2.TopRight = true;
            this.btnUpdateDetail.CustomizableEdges = borderEdges2;
            this.btnUpdateDetail.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnUpdateDetail.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnUpdateDetail.DisabledFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnUpdateDetail.DisabledForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnUpdateDetail.FocusState = Bunifu.UI.WinForms.BunifuButton.BunifuButton.ButtonStates.Pressed;
            this.btnUpdateDetail.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateDetail.ForeColor = System.Drawing.Color.White;
            this.btnUpdateDetail.IconLeftAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUpdateDetail.IconLeftCursor = System.Windows.Forms.Cursors.Default;
            this.btnUpdateDetail.IconLeftPadding = new System.Windows.Forms.Padding(11, 3, 3, 3);
            this.btnUpdateDetail.IconMarginLeft = 11;
            this.btnUpdateDetail.IconPadding = 10;
            this.btnUpdateDetail.IconRightAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUpdateDetail.IconRightCursor = System.Windows.Forms.Cursors.Default;
            this.btnUpdateDetail.IconRightPadding = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.btnUpdateDetail.IconSize = 25;
            this.btnUpdateDetail.IdleBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnUpdateDetail.IdleBorderRadius = 15;
            this.btnUpdateDetail.IdleBorderThickness = 1;
            this.btnUpdateDetail.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnUpdateDetail.IdleIconLeftImage = null;
            this.btnUpdateDetail.IdleIconRightImage = null;
            this.btnUpdateDetail.IndicateFocus = false;
            this.btnUpdateDetail.Location = new System.Drawing.Point(623, 128);
            this.btnUpdateDetail.Name = "btnUpdateDetail";
            this.btnUpdateDetail.OnDisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnUpdateDetail.OnDisabledState.BorderRadius = 15;
            this.btnUpdateDetail.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnUpdateDetail.OnDisabledState.BorderThickness = 1;
            this.btnUpdateDetail.OnDisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnUpdateDetail.OnDisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnUpdateDetail.OnDisabledState.IconLeftImage = null;
            this.btnUpdateDetail.OnDisabledState.IconRightImage = null;
            this.btnUpdateDetail.onHoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnUpdateDetail.onHoverState.BorderRadius = 15;
            this.btnUpdateDetail.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnUpdateDetail.onHoverState.BorderThickness = 1;
            this.btnUpdateDetail.onHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(126)))), ((int)(((byte)(90)))));
            this.btnUpdateDetail.onHoverState.ForeColor = System.Drawing.Color.White;
            this.btnUpdateDetail.onHoverState.IconLeftImage = null;
            this.btnUpdateDetail.onHoverState.IconRightImage = null;
            this.btnUpdateDetail.OnIdleState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnUpdateDetail.OnIdleState.BorderRadius = 15;
            this.btnUpdateDetail.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnUpdateDetail.OnIdleState.BorderThickness = 1;
            this.btnUpdateDetail.OnIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnUpdateDetail.OnIdleState.ForeColor = System.Drawing.Color.White;
            this.btnUpdateDetail.OnIdleState.IconLeftImage = null;
            this.btnUpdateDetail.OnIdleState.IconRightImage = null;
            this.btnUpdateDetail.OnPressedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnUpdateDetail.OnPressedState.BorderRadius = 15;
            this.btnUpdateDetail.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnUpdateDetail.OnPressedState.BorderThickness = 1;
            this.btnUpdateDetail.OnPressedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnUpdateDetail.OnPressedState.ForeColor = System.Drawing.Color.White;
            this.btnUpdateDetail.OnPressedState.IconLeftImage = null;
            this.btnUpdateDetail.OnPressedState.IconRightImage = null;
            this.btnUpdateDetail.Size = new System.Drawing.Size(100, 35);
            this.btnUpdateDetail.TabIndex = 8;
            this.btnUpdateDetail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUpdateDetail.TextAlignment = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnUpdateDetail.TextMarginLeft = 0;
            this.btnUpdateDetail.TextPadding = new System.Windows.Forms.Padding(0);
            this.btnUpdateDetail.UseDefaultRadiusAndThickness = true;
            this.btnUpdateDetail.Click += new System.EventHandler(this.btnUpdateDetail_Click);
            // 
            // btnBorrowDetailInsert
            // 
            this.btnBorrowDetailInsert.AllowAnimations = true;
            this.btnBorrowDetailInsert.AllowMouseEffects = true;
            this.btnBorrowDetailInsert.AllowToggling = false;
            this.btnBorrowDetailInsert.AnimationSpeed = 200;
            this.btnBorrowDetailInsert.AutoGenerateColors = false;
            this.btnBorrowDetailInsert.AutoRoundBorders = false;
            this.btnBorrowDetailInsert.AutoSizeLeftIcon = true;
            this.btnBorrowDetailInsert.AutoSizeRightIcon = true;
            this.btnBorrowDetailInsert.BackColor = System.Drawing.Color.Transparent;
            this.btnBorrowDetailInsert.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnBorrowDetailInsert.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnBorrowDetailInsert.BackgroundImage")));
            this.btnBorrowDetailInsert.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnBorrowDetailInsert.ButtonText = "បញ្ចូល";
            this.btnBorrowDetailInsert.ButtonTextMarginLeft = 0;
            this.btnBorrowDetailInsert.ColorContrastOnClick = 45;
            this.btnBorrowDetailInsert.ColorContrastOnHover = 45;
            this.btnBorrowDetailInsert.Cursor = System.Windows.Forms.Cursors.Default;
            borderEdges3.BottomLeft = true;
            borderEdges3.BottomRight = true;
            borderEdges3.TopLeft = true;
            borderEdges3.TopRight = true;
            this.btnBorrowDetailInsert.CustomizableEdges = borderEdges3;
            this.btnBorrowDetailInsert.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnBorrowDetailInsert.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnBorrowDetailInsert.DisabledFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnBorrowDetailInsert.DisabledForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnBorrowDetailInsert.FocusState = Bunifu.UI.WinForms.BunifuButton.BunifuButton.ButtonStates.Pressed;
            this.btnBorrowDetailInsert.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrowDetailInsert.ForeColor = System.Drawing.Color.White;
            this.btnBorrowDetailInsert.IconLeftAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrowDetailInsert.IconLeftCursor = System.Windows.Forms.Cursors.Default;
            this.btnBorrowDetailInsert.IconLeftPadding = new System.Windows.Forms.Padding(11, 3, 3, 3);
            this.btnBorrowDetailInsert.IconMarginLeft = 11;
            this.btnBorrowDetailInsert.IconPadding = 10;
            this.btnBorrowDetailInsert.IconRightAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBorrowDetailInsert.IconRightCursor = System.Windows.Forms.Cursors.Default;
            this.btnBorrowDetailInsert.IconRightPadding = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.btnBorrowDetailInsert.IconSize = 25;
            this.btnBorrowDetailInsert.IdleBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnBorrowDetailInsert.IdleBorderRadius = 15;
            this.btnBorrowDetailInsert.IdleBorderThickness = 1;
            this.btnBorrowDetailInsert.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnBorrowDetailInsert.IdleIconLeftImage = null;
            this.btnBorrowDetailInsert.IdleIconRightImage = null;
            this.btnBorrowDetailInsert.IndicateFocus = false;
            this.btnBorrowDetailInsert.Location = new System.Drawing.Point(499, 128);
            this.btnBorrowDetailInsert.Name = "btnBorrowDetailInsert";
            this.btnBorrowDetailInsert.OnDisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnBorrowDetailInsert.OnDisabledState.BorderRadius = 15;
            this.btnBorrowDetailInsert.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnBorrowDetailInsert.OnDisabledState.BorderThickness = 1;
            this.btnBorrowDetailInsert.OnDisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnBorrowDetailInsert.OnDisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnBorrowDetailInsert.OnDisabledState.IconLeftImage = null;
            this.btnBorrowDetailInsert.OnDisabledState.IconRightImage = null;
            this.btnBorrowDetailInsert.onHoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnBorrowDetailInsert.onHoverState.BorderRadius = 15;
            this.btnBorrowDetailInsert.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnBorrowDetailInsert.onHoverState.BorderThickness = 1;
            this.btnBorrowDetailInsert.onHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(126)))), ((int)(((byte)(90)))));
            this.btnBorrowDetailInsert.onHoverState.ForeColor = System.Drawing.Color.White;
            this.btnBorrowDetailInsert.onHoverState.IconLeftImage = null;
            this.btnBorrowDetailInsert.onHoverState.IconRightImage = null;
            this.btnBorrowDetailInsert.OnIdleState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnBorrowDetailInsert.OnIdleState.BorderRadius = 15;
            this.btnBorrowDetailInsert.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnBorrowDetailInsert.OnIdleState.BorderThickness = 1;
            this.btnBorrowDetailInsert.OnIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnBorrowDetailInsert.OnIdleState.ForeColor = System.Drawing.Color.White;
            this.btnBorrowDetailInsert.OnIdleState.IconLeftImage = null;
            this.btnBorrowDetailInsert.OnIdleState.IconRightImage = null;
            this.btnBorrowDetailInsert.OnPressedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnBorrowDetailInsert.OnPressedState.BorderRadius = 15;
            this.btnBorrowDetailInsert.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnBorrowDetailInsert.OnPressedState.BorderThickness = 1;
            this.btnBorrowDetailInsert.OnPressedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnBorrowDetailInsert.OnPressedState.ForeColor = System.Drawing.Color.White;
            this.btnBorrowDetailInsert.OnPressedState.IconLeftImage = null;
            this.btnBorrowDetailInsert.OnPressedState.IconRightImage = null;
            this.btnBorrowDetailInsert.Size = new System.Drawing.Size(100, 35);
            this.btnBorrowDetailInsert.TabIndex = 7;
            this.btnBorrowDetailInsert.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnBorrowDetailInsert.TextAlignment = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnBorrowDetailInsert.TextMarginLeft = 0;
            this.btnBorrowDetailInsert.TextPadding = new System.Windows.Forms.Padding(0);
            this.btnBorrowDetailInsert.UseDefaultRadiusAndThickness = true;
            this.btnBorrowDetailInsert.Click += new System.EventHandler(this.btnReturnDetailInsert_Click);
            // 
            // dpBorrowDate
            // 
            this.dpBorrowDate.BackColor = System.Drawing.Color.Transparent;
            this.dpBorrowDate.BorderRadius = 5;
            this.dpBorrowDate.CalendarFont = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dpBorrowDate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.dpBorrowDate.Color = System.Drawing.Color.Silver;
            this.dpBorrowDate.DateBorderThickness = Bunifu.UI.WinForms.BunifuDatePicker.BorderThickness.Thin;
            this.dpBorrowDate.DateTextAlign = Bunifu.UI.WinForms.BunifuDatePicker.TextAlign.Left;
            this.dpBorrowDate.DisabledColor = System.Drawing.Color.Gray;
            this.dpBorrowDate.DisplayWeekNumbers = false;
            this.dpBorrowDate.DPHeight = 0;
            this.dpBorrowDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dpBorrowDate.FillDatePicker = false;
            this.dpBorrowDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dpBorrowDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.dpBorrowDate.Icon = ((System.Drawing.Image)(resources.GetObject("dpBorrowDate.Icon")));
            this.dpBorrowDate.IconColor = System.Drawing.Color.Gray;
            this.dpBorrowDate.IconLocation = Bunifu.UI.WinForms.BunifuDatePicker.Indicator.Right;
            this.dpBorrowDate.LeftTextMargin = 5;
            this.dpBorrowDate.Location = new System.Drawing.Point(297, 26);
            this.dpBorrowDate.MinimumSize = new System.Drawing.Size(4, 37);
            this.dpBorrowDate.Name = "dpBorrowDate";
            this.dpBorrowDate.Size = new System.Drawing.Size(265, 37);
            this.dpBorrowDate.TabIndex = 4;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dgvReturnBook);
            this.panel3.Controls.Add(this.txtReturnSearch);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Location = new System.Drawing.Point(20, 330);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(876, 200);
            this.panel3.TabIndex = 4;
            // 
            // dgvReturnBook
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvReturnBook.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Kantumruy Pro", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReturnBook.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvReturnBook.ColumnHeadersHeight = 40;
            this.dgvReturnBook.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvReturnBook.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.BorrowID,
            this.BookCode,
            this.BookTitle,
            this.BorrowDate,
            this.DueDate,
            this.Ripped,
            this.FineAmount});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Kantumruy Pro", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvReturnBook.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvReturnBook.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReturnBook.Location = new System.Drawing.Point(14, 61);
            this.dgvReturnBook.Name = "dgvReturnBook";
            this.dgvReturnBook.RowHeadersVisible = false;
            this.dgvReturnBook.RowHeadersWidth = 51;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvReturnBook.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvReturnBook.Size = new System.Drawing.Size(849, 135);
            this.dgvReturnBook.TabIndex = 10;
            this.dgvReturnBook.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvReturnBook.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvReturnBook.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvReturnBook.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvReturnBook.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvReturnBook.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvReturnBook.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReturnBook.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.dgvReturnBook.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvReturnBook.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Kantumruy Pro", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReturnBook.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvReturnBook.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvReturnBook.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvReturnBook.ThemeStyle.ReadOnly = false;
            this.dgvReturnBook.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvReturnBook.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvReturnBook.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Kantumruy Pro", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReturnBook.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvReturnBook.ThemeStyle.RowsStyle.Height = 22;
            this.dgvReturnBook.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReturnBook.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvReturnBook.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReturnBook_CellClick);
            // 
            // BorrowID
            // 
            this.BorrowID.HeaderText = "លេខកូដខ្ចីសៀវភៅ";
            this.BorrowID.MinimumWidth = 6;
            this.BorrowID.Name = "BorrowID";
            // 
            // BookCode
            // 
            this.BookCode.HeaderText = "លេខកូដសៀវភៅ";
            this.BookCode.MinimumWidth = 6;
            this.BookCode.Name = "BookCode";
            // 
            // BookTitle
            // 
            this.BookTitle.HeaderText = "ចំណងជើងសៀវភៅ";
            this.BookTitle.MinimumWidth = 6;
            this.BookTitle.Name = "BookTitle";
            // 
            // BorrowDate
            // 
            this.BorrowDate.HeaderText = "ថ្ងៃខ្ចីសៀវភៅ";
            this.BorrowDate.MinimumWidth = 6;
            this.BorrowDate.Name = "BorrowDate";
            // 
            // DueDate
            // 
            this.DueDate.HeaderText = "ថ្ងៃសងសៀវភៅ";
            this.DueDate.MinimumWidth = 6;
            this.DueDate.Name = "DueDate";
            // 
            // Ripped
            // 
            this.Ripped.HeaderText = "រហែក/បាត់";
            this.Ripped.MinimumWidth = 6;
            this.Ripped.Name = "Ripped";
            // 
            // FineAmount
            // 
            this.FineAmount.HeaderText = "ទឹកប្រាក់ផាកពិន័យ";
            this.FineAmount.MinimumWidth = 6;
            this.FineAmount.Name = "FineAmount";
            // 
            // txtReturnSearch
            // 
            this.txtReturnSearch.BorderRadius = 5;
            this.txtReturnSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtReturnSearch.DefaultText = "";
            this.txtReturnSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtReturnSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtReturnSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtReturnSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtReturnSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtReturnSearch.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReturnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtReturnSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtReturnSearch.Location = new System.Drawing.Point(253, 10);
            this.txtReturnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtReturnSearch.Name = "txtReturnSearch";
            this.txtReturnSearch.PasswordChar = '\0';
            this.txtReturnSearch.PlaceholderText = "លេខកូដសងសៀវភៅ";
            this.txtReturnSearch.SelectedText = "";
            this.txtReturnSearch.Size = new System.Drawing.Size(343, 37);
            this.txtReturnSearch.TabIndex = 9;
            this.txtReturnSearch.TextChanged += new System.EventHandler(this.txtReturnSearch_TextChanged);
            this.txtReturnSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtReturnSearch_KeyDown);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label11.Location = new System.Drawing.Point(10, 17);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(246, 29);
            this.label11.TabIndex = 8;
            this.label11.Text = "ស្វែងរក (លេខកូដសងសៀវភៅ)";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label7.Location = new System.Drawing.Point(10, 15);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 29);
            this.label7.TabIndex = 7;
            // 
            // FormReturnBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(914, 693);
            this.MaximumSize = new System.Drawing.Size(932, 740);
            this.MinimumSize = new System.Drawing.Size(932, 718);
            this.Name = "FormReturnBook";
            this.Text = "FormReturnBook";
            this.Load += new System.EventHandler(this.FormReturnBook_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ptbForm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.panelCenter.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.bunifuGroupBox1.ResumeLayout(false);
            this.bunifuGroupBox1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturnBook)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2TextBox txtStaffName;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2ComboBox cboStaffID;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2TextBox txtMemberName;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2ComboBox cboMemberID;
        private System.Windows.Forms.Label label3;
        private Bunifu.UI.WinForms.BunifuDatePicker dpReturnDate;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox txtReturnID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private Bunifu.UI.WinForms.BunifuGroupBox bunifuGroupBox1;
        private Guna.UI2.WinForms.Guna2TextBox txtBookCode;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton btnDeleteDetail;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton btnUpdateDetail;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton btnBorrowDetailInsert;
        private Bunifu.UI.WinForms.BunifuDatePicker dpBorrowDate;
        private Bunifu.UI.WinForms.BunifuDatePicker dpReturnDetailDueDate;
        private Guna.UI2.WinForms.Guna2TextBox txtFineAmount;
        private Guna.UI.WinForms.GunaCheckBox cbRipped;
        private System.Windows.Forms.Panel panel3;
        private Guna.UI2.WinForms.Guna2DataGridView dgvReturnBook;
        private Guna.UI2.WinForms.Guna2TextBox txtReturnSearch;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label7;
        private Guna.UI2.WinForms.Guna2ComboBox cboBookTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn BorrowID;
        private System.Windows.Forms.DataGridViewTextBoxColumn BookCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn BookTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn BorrowDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn DueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ripped;
        private System.Windows.Forms.DataGridViewTextBoxColumn FineAmount;
        private Guna.UI2.WinForms.Guna2TextBox txtBorrowID;
    }
}