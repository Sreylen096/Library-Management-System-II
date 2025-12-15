namespace ProjectLibrary.Forms.Book
{
    partial class FormImportBook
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormImportBook));
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges1 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges2 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges borderEdges3 = new Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderEdges();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpImpDate = new Bunifu.UI.WinForms.BunifuDatePicker();
            this.txtTotalAmount = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtStaffName = new Guna.UI2.WinForms.Guna2TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cboStaffID = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSupplierName = new Guna.UI2.WinForms.Guna2TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboSupplierID = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtImpID = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.bunifuGroupBox1 = new Bunifu.UI.WinForms.BunifuGroupBox();
            this.txtBookTitle = new Guna.UI2.WinForms.Guna2TextBox();
            this.cboBookID = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtAmount = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtUnitPrice = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnDeleteDetail = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            this.btnUpdateDetail = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            this.btnImportDetailInsert = new Bunifu.UI.WinForms.BunifuButton.BunifuButton();
            this.txtQuantity = new Guna.UI2.WinForms.Guna2TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgvImportBook = new Guna.UI2.WinForms.Guna2DataGridView();
            this.BookCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BookTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ImportQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtImportSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ptbForm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.panelCenter.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.bunifuGroupBox1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvImportBook)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Text = "នាំចូលសៀវភៅ";
            // 
            // ptbForm
            // 
            this.ptbForm.ImageFlip = Guna.UI2.WinForms.Enums.FlipOrientation.Normal;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.ImageFlip = Guna.UI2.WinForms.Enums.FlipOrientation.Normal;
            this.guna2PictureBox1.Size = new System.Drawing.Size(876, 60);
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
            this.btnDelete.Location = new System.Drawing.Point(786, 20);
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
            this.panelCenter.Size = new System.Drawing.Size(916, 593);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.dtpImpDate);
            this.panel1.Controls.Add(this.txtTotalAmount);
            this.panel1.Controls.Add(this.txtStaffName);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.cboStaffID);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtSupplierName);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cboSupplierID);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtImpID);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(20, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(876, 150);
            this.panel1.TabIndex = 3;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label8.Location = new System.Drawing.Point(6, 80);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 23);
            this.label8.TabIndex = 14;
            this.label8.Text = "ថ្ងៃនាំចូល";
            // 
            // dtpImpDate
            // 
            this.dtpImpDate.BackColor = System.Drawing.Color.Transparent;
            this.dtpImpDate.BorderRadius = 5;
            this.dtpImpDate.CalendarFont = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpImpDate.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.dtpImpDate.Color = System.Drawing.Color.Silver;
            this.dtpImpDate.DateBorderThickness = Bunifu.UI.WinForms.BunifuDatePicker.BorderThickness.Thin;
            this.dtpImpDate.DateTextAlign = Bunifu.UI.WinForms.BunifuDatePicker.TextAlign.Left;
            this.dtpImpDate.DisabledColor = System.Drawing.Color.Gray;
            this.dtpImpDate.DisplayWeekNumbers = false;
            this.dtpImpDate.DPHeight = 0;
            this.dtpImpDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dtpImpDate.FillDatePicker = false;
            this.dtpImpDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpImpDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.dtpImpDate.Icon = ((System.Drawing.Image)(resources.GetObject("dtpImpDate.Icon")));
            this.dtpImpDate.IconColor = System.Drawing.Color.Gray;
            this.dtpImpDate.IconLocation = Bunifu.UI.WinForms.BunifuDatePicker.Indicator.Right;
            this.dtpImpDate.LeftTextMargin = 5;
            this.dtpImpDate.Location = new System.Drawing.Point(7, 106);
            this.dtpImpDate.MinimumSize = new System.Drawing.Size(4, 37);
            this.dtpImpDate.Name = "dtpImpDate";
            this.dtpImpDate.Size = new System.Drawing.Size(265, 37);
            this.dtpImpDate.TabIndex = 13;
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.BorderRadius = 5;
            this.txtTotalAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTotalAmount.DefaultText = "";
            this.txtTotalAmount.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTotalAmount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTotalAmount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTotalAmount.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTotalAmount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtTotalAmount.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtTotalAmount.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtTotalAmount.Location = new System.Drawing.Point(232, 32);
            this.txtTotalAmount.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.PasswordChar = '\0';
            this.txtTotalAmount.PlaceholderText = "តម្លៃសរុប";
            this.txtTotalAmount.SelectedText = "";
            this.txtTotalAmount.Size = new System.Drawing.Size(193, 37);
            this.txtTotalAmount.TabIndex = 12;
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
            this.label6.Size = new System.Drawing.Size(90, 23);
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
            this.cboStaffID.ItemHeight = 30;
            this.cboStaffID.Location = new System.Drawing.Point(306, 108);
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
            this.label5.Size = new System.Drawing.Size(104, 23);
            this.label5.TabIndex = 8;
            this.label5.Text = "លេខកូដបុគ្គលិក";
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.BorderRadius = 5;
            this.txtSupplierName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSupplierName.DefaultText = "";
            this.txtSupplierName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSupplierName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSupplierName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSupplierName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSupplierName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtSupplierName.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtSupplierName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtSupplierName.Location = new System.Drawing.Point(674, 32);
            this.txtSupplierName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.PasswordChar = '\0';
            this.txtSupplierName.PlaceholderText = "ឈ្មោះអ្នកផ្គត់ផ្គង់";
            this.txtSupplierName.SelectedText = "";
            this.txtSupplierName.Size = new System.Drawing.Size(193, 37);
            this.txtSupplierName.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label4.Location = new System.Drawing.Point(670, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 23);
            this.label4.TabIndex = 6;
            this.label4.Text = "ឈ្មោះអ្នកផ្គត់ផ្គង់";
            // 
            // cboSupplierID
            // 
            this.cboSupplierID.BackColor = System.Drawing.Color.Transparent;
            this.cboSupplierID.BorderRadius = 5;
            this.cboSupplierID.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboSupplierID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSupplierID.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.cboSupplierID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.cboSupplierID.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSupplierID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cboSupplierID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.cboSupplierID.ItemHeight = 30;
            this.cboSupplierID.Location = new System.Drawing.Point(452, 33);
            this.cboSupplierID.Name = "cboSupplierID";
            this.cboSupplierID.Size = new System.Drawing.Size(193, 36);
            this.cboSupplierID.TabIndex = 5;
            this.cboSupplierID.SelectedIndexChanged += new System.EventHandler(this.cboSupplierID_SelectedIndexChanged);
            this.cboSupplierID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboSupplierID_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label3.Location = new System.Drawing.Point(448, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "លេខកូដអ្នកផ្គត់ផ្គង់";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label2.Location = new System.Drawing.Point(229, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "តម្លៃសរុប";
            // 
            // txtImpID
            // 
            this.txtImpID.BorderRadius = 5;
            this.txtImpID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtImpID.DefaultText = "";
            this.txtImpID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtImpID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtImpID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtImpID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtImpID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtImpID.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtImpID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtImpID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtImpID.Location = new System.Drawing.Point(7, 32);
            this.txtImpID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtImpID.Name = "txtImpID";
            this.txtImpID.PasswordChar = '\0';
            this.txtImpID.PlaceholderText = "លេខកូដខ្ចីសៀវភៅ";
            this.txtImpID.ReadOnly = true;
            this.txtImpID.SelectedText = "";
            this.txtImpID.Size = new System.Drawing.Size(193, 37);
            this.txtImpID.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label1.Location = new System.Drawing.Point(3, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "លេខកូដនាំចូលសៀវភៅ";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.bunifuGroupBox1);
            this.panel2.Location = new System.Drawing.Point(20, 149);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(876, 180);
            this.panel2.TabIndex = 4;
            // 
            // bunifuGroupBox1
            // 
            this.bunifuGroupBox1.BorderColor = System.Drawing.Color.LightGray;
            this.bunifuGroupBox1.BorderRadius = 10;
            this.bunifuGroupBox1.BorderThickness = 1;
            this.bunifuGroupBox1.Controls.Add(this.txtBookTitle);
            this.bunifuGroupBox1.Controls.Add(this.cboBookID);
            this.bunifuGroupBox1.Controls.Add(this.txtAmount);
            this.bunifuGroupBox1.Controls.Add(this.txtUnitPrice);
            this.bunifuGroupBox1.Controls.Add(this.btnDeleteDetail);
            this.bunifuGroupBox1.Controls.Add(this.btnUpdateDetail);
            this.bunifuGroupBox1.Controls.Add(this.btnImportDetailInsert);
            this.bunifuGroupBox1.Controls.Add(this.txtQuantity);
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
            // txtBookTitle
            // 
            this.txtBookTitle.BorderRadius = 5;
            this.txtBookTitle.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBookTitle.DefaultText = "";
            this.txtBookTitle.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtBookTitle.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtBookTitle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBookTitle.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBookTitle.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtBookTitle.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBookTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtBookTitle.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtBookTitle.Location = new System.Drawing.Point(298, 78);
            this.txtBookTitle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBookTitle.Name = "txtBookTitle";
            this.txtBookTitle.PasswordChar = '\0';
            this.txtBookTitle.PlaceholderText = "ចំណងជើងសៀវភៅ";
            this.txtBookTitle.SelectedText = "";
            this.txtBookTitle.Size = new System.Drawing.Size(538, 37);
            this.txtBookTitle.TabIndex = 17;
            // 
            // cboBookID
            // 
            this.cboBookID.BackColor = System.Drawing.Color.Transparent;
            this.cboBookID.BorderRadius = 5;
            this.cboBookID.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboBookID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBookID.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.cboBookID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.cboBookID.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBookID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cboBookID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.cboBookID.ItemHeight = 30;
            this.cboBookID.Location = new System.Drawing.Point(16, 26);
            this.cboBookID.Name = "cboBookID";
            this.cboBookID.Size = new System.Drawing.Size(260, 36);
            this.cboBookID.TabIndex = 16;
            this.cboBookID.SelectedIndexChanged += new System.EventHandler(this.cboBookID_SelectedIndexChanged);
            this.cboBookID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboBookID_KeyDown);
            // 
            // txtAmount
            // 
            this.txtAmount.BorderRadius = 5;
            this.txtAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAmount.DefaultText = "";
            this.txtAmount.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAmount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAmount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAmount.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAmount.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtAmount.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtAmount.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtAmount.Location = new System.Drawing.Point(16, 78);
            this.txtAmount.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.PasswordChar = '\0';
            this.txtAmount.PlaceholderText = "តម្លៃសរុប";
            this.txtAmount.SelectedText = "";
            this.txtAmount.Size = new System.Drawing.Size(260, 37);
            this.txtAmount.TabIndex = 12;
            // 
            // txtUnitPrice
            // 
            this.txtUnitPrice.BorderRadius = 5;
            this.txtUnitPrice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUnitPrice.DefaultText = "";
            this.txtUnitPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUnitPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUnitPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUnitPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUnitPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtUnitPrice.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUnitPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtUnitPrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtUnitPrice.Location = new System.Drawing.Point(297, 26);
            this.txtUnitPrice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtUnitPrice.Name = "txtUnitPrice";
            this.txtUnitPrice.PasswordChar = '\0';
            this.txtUnitPrice.PlaceholderText = "តម្លៃសៀវភៅមួយក្បាល";
            this.txtUnitPrice.SelectedText = "";
            this.txtUnitPrice.Size = new System.Drawing.Size(260, 37);
            this.txtUnitPrice.TabIndex = 10;
            this.txtUnitPrice.TextChanged += new System.EventHandler(this.txtUnitPrice_TextChanged);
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
            // btnImportDetailInsert
            // 
            this.btnImportDetailInsert.AllowAnimations = true;
            this.btnImportDetailInsert.AllowMouseEffects = true;
            this.btnImportDetailInsert.AllowToggling = false;
            this.btnImportDetailInsert.AnimationSpeed = 200;
            this.btnImportDetailInsert.AutoGenerateColors = false;
            this.btnImportDetailInsert.AutoRoundBorders = false;
            this.btnImportDetailInsert.AutoSizeLeftIcon = true;
            this.btnImportDetailInsert.AutoSizeRightIcon = true;
            this.btnImportDetailInsert.BackColor = System.Drawing.Color.Transparent;
            this.btnImportDetailInsert.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnImportDetailInsert.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnImportDetailInsert.BackgroundImage")));
            this.btnImportDetailInsert.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnImportDetailInsert.ButtonText = "បញ្ចូល";
            this.btnImportDetailInsert.ButtonTextMarginLeft = 0;
            this.btnImportDetailInsert.ColorContrastOnClick = 45;
            this.btnImportDetailInsert.ColorContrastOnHover = 45;
            this.btnImportDetailInsert.Cursor = System.Windows.Forms.Cursors.Default;
            borderEdges3.BottomLeft = true;
            borderEdges3.BottomRight = true;
            borderEdges3.TopLeft = true;
            borderEdges3.TopRight = true;
            this.btnImportDetailInsert.CustomizableEdges = borderEdges3;
            this.btnImportDetailInsert.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnImportDetailInsert.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnImportDetailInsert.DisabledFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnImportDetailInsert.DisabledForecolor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnImportDetailInsert.FocusState = Bunifu.UI.WinForms.BunifuButton.BunifuButton.ButtonStates.Pressed;
            this.btnImportDetailInsert.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImportDetailInsert.ForeColor = System.Drawing.Color.White;
            this.btnImportDetailInsert.IconLeftAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImportDetailInsert.IconLeftCursor = System.Windows.Forms.Cursors.Default;
            this.btnImportDetailInsert.IconLeftPadding = new System.Windows.Forms.Padding(11, 3, 3, 3);
            this.btnImportDetailInsert.IconMarginLeft = 11;
            this.btnImportDetailInsert.IconPadding = 10;
            this.btnImportDetailInsert.IconRightAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnImportDetailInsert.IconRightCursor = System.Windows.Forms.Cursors.Default;
            this.btnImportDetailInsert.IconRightPadding = new System.Windows.Forms.Padding(3, 3, 7, 3);
            this.btnImportDetailInsert.IconSize = 25;
            this.btnImportDetailInsert.IdleBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnImportDetailInsert.IdleBorderRadius = 15;
            this.btnImportDetailInsert.IdleBorderThickness = 1;
            this.btnImportDetailInsert.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnImportDetailInsert.IdleIconLeftImage = null;
            this.btnImportDetailInsert.IdleIconRightImage = null;
            this.btnImportDetailInsert.IndicateFocus = false;
            this.btnImportDetailInsert.Location = new System.Drawing.Point(499, 128);
            this.btnImportDetailInsert.Name = "btnImportDetailInsert";
            this.btnImportDetailInsert.OnDisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(191)))), ((int)(((byte)(191)))));
            this.btnImportDetailInsert.OnDisabledState.BorderRadius = 15;
            this.btnImportDetailInsert.OnDisabledState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnImportDetailInsert.OnDisabledState.BorderThickness = 1;
            this.btnImportDetailInsert.OnDisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.btnImportDetailInsert.OnDisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(160)))), ((int)(((byte)(168)))));
            this.btnImportDetailInsert.OnDisabledState.IconLeftImage = null;
            this.btnImportDetailInsert.OnDisabledState.IconRightImage = null;
            this.btnImportDetailInsert.onHoverState.BorderColor = System.Drawing.Color.Transparent;
            this.btnImportDetailInsert.onHoverState.BorderRadius = 15;
            this.btnImportDetailInsert.onHoverState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnImportDetailInsert.onHoverState.BorderThickness = 1;
            this.btnImportDetailInsert.onHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(126)))), ((int)(((byte)(90)))));
            this.btnImportDetailInsert.onHoverState.ForeColor = System.Drawing.Color.White;
            this.btnImportDetailInsert.onHoverState.IconLeftImage = null;
            this.btnImportDetailInsert.onHoverState.IconRightImage = null;
            this.btnImportDetailInsert.OnIdleState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnImportDetailInsert.OnIdleState.BorderRadius = 15;
            this.btnImportDetailInsert.OnIdleState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnImportDetailInsert.OnIdleState.BorderThickness = 1;
            this.btnImportDetailInsert.OnIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(72)))));
            this.btnImportDetailInsert.OnIdleState.ForeColor = System.Drawing.Color.White;
            this.btnImportDetailInsert.OnIdleState.IconLeftImage = null;
            this.btnImportDetailInsert.OnIdleState.IconRightImage = null;
            this.btnImportDetailInsert.OnPressedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnImportDetailInsert.OnPressedState.BorderRadius = 15;
            this.btnImportDetailInsert.OnPressedState.BorderStyle = Bunifu.UI.WinForms.BunifuButton.BunifuButton.BorderStyles.Solid;
            this.btnImportDetailInsert.OnPressedState.BorderThickness = 1;
            this.btnImportDetailInsert.OnPressedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(107)))), ((int)(((byte)(40)))));
            this.btnImportDetailInsert.OnPressedState.ForeColor = System.Drawing.Color.White;
            this.btnImportDetailInsert.OnPressedState.IconLeftImage = null;
            this.btnImportDetailInsert.OnPressedState.IconRightImage = null;
            this.btnImportDetailInsert.Size = new System.Drawing.Size(100, 35);
            this.btnImportDetailInsert.TabIndex = 7;
            this.btnImportDetailInsert.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnImportDetailInsert.TextAlignment = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnImportDetailInsert.TextMarginLeft = 0;
            this.btnImportDetailInsert.TextPadding = new System.Windows.Forms.Padding(0);
            this.btnImportDetailInsert.UseDefaultRadiusAndThickness = true;
            this.btnImportDetailInsert.Click += new System.EventHandler(this.btnImportDetailInsert_Click);
            // 
            // txtQuantity
            // 
            this.txtQuantity.BorderRadius = 5;
            this.txtQuantity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtQuantity.DefaultText = "";
            this.txtQuantity.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtQuantity.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtQuantity.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtQuantity.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtQuantity.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtQuantity.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtQuantity.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtQuantity.Location = new System.Drawing.Point(576, 26);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.PasswordChar = '\0';
            this.txtQuantity.PlaceholderText = "ចំនួនសៀវភៅ";
            this.txtQuantity.SelectedText = "";
            this.txtQuantity.Size = new System.Drawing.Size(260, 37);
            this.txtQuantity.TabIndex = 6;
            this.txtQuantity.TextChanged += new System.EventHandler(this.txtQuantity_TextChanged);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dgvImportBook);
            this.panel3.Controls.Add(this.txtImportSearch);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Location = new System.Drawing.Point(20, 329);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(876, 200);
            this.panel3.TabIndex = 5;
            // 
            // dgvImportBook
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvImportBook.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Kantumruy Pro", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvImportBook.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvImportBook.ColumnHeadersHeight = 40;
            this.dgvImportBook.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvImportBook.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.BookCode,
            this.BookTitle,
            this.ImportQty,
            this.UnitPrice,
            this.Amount});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Kantumruy Pro", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvImportBook.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvImportBook.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvImportBook.Location = new System.Drawing.Point(14, 61);
            this.dgvImportBook.Name = "dgvImportBook";
            this.dgvImportBook.RowHeadersVisible = false;
            this.dgvImportBook.RowHeadersWidth = 65;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvImportBook.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvImportBook.Size = new System.Drawing.Size(849, 135);
            this.dgvImportBook.TabIndex = 10;
            this.dgvImportBook.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvImportBook.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvImportBook.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvImportBook.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvImportBook.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvImportBook.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvImportBook.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvImportBook.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.dgvImportBook.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvImportBook.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Kantumruy Pro", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvImportBook.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvImportBook.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvImportBook.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvImportBook.ThemeStyle.ReadOnly = false;
            this.dgvImportBook.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvImportBook.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvImportBook.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Kantumruy Pro", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvImportBook.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvImportBook.ThemeStyle.RowsStyle.Height = 22;
            this.dgvImportBook.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvImportBook.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvImportBook.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvImportBook_CellClick);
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
            // ImportQty
            // 
            this.ImportQty.HeaderText = "ចំនួនសៀវភៅនាំចូល";
            this.ImportQty.MinimumWidth = 6;
            this.ImportQty.Name = "ImportQty";
            // 
            // UnitPrice
            // 
            this.UnitPrice.HeaderText = "តម្លៃសៀវភៅមួយក្បាល";
            this.UnitPrice.MinimumWidth = 6;
            this.UnitPrice.Name = "UnitPrice";
            // 
            // Amount
            // 
            this.Amount.HeaderText = "តម្លៃសរុប";
            this.Amount.MinimumWidth = 6;
            this.Amount.Name = "Amount";
            // 
            // txtImportSearch
            // 
            this.txtImportSearch.BorderRadius = 5;
            this.txtImportSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtImportSearch.DefaultText = "";
            this.txtImportSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtImportSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtImportSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtImportSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtImportSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(193)))), ((int)(((byte)(194)))));
            this.txtImportSearch.Font = new System.Drawing.Font("Kantumruy Pro", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtImportSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.txtImportSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.txtImportSearch.Location = new System.Drawing.Point(253, 10);
            this.txtImportSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtImportSearch.Name = "txtImportSearch";
            this.txtImportSearch.PasswordChar = '\0';
            this.txtImportSearch.PlaceholderText = "លេខកូដនាំចូលសៀវភៅ";
            this.txtImportSearch.SelectedText = "";
            this.txtImportSearch.Size = new System.Drawing.Size(343, 37);
            this.txtImportSearch.TabIndex = 9;
            this.txtImportSearch.TextChanged += new System.EventHandler(this.txtImportSearch_TextChanged);
            this.txtImportSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtImportSearch_KeyDown);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label11.Location = new System.Drawing.Point(10, 17);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(211, 23);
            this.label11.TabIndex = 8;
            this.label11.Text = "ស្វែងរក (លេខកូដនាំចូលសៀវភៅ)";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Kantumruy Pro Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(84)))), ((int)(((byte)(84)))));
            this.label7.Location = new System.Drawing.Point(10, 15);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 23);
            this.label7.TabIndex = 7;
            // 
            // FormImportBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(916, 693);
            this.MaximumSize = new System.Drawing.Size(932, 740);
            this.MinimumSize = new System.Drawing.Size(932, 718);
            this.Name = "FormImportBook";
            this.Text = "FormImportBook";
            this.Load += new System.EventHandler(this.FormImportBook_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ptbForm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.panelCenter.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.bunifuGroupBox1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvImportBook)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2TextBox txtTotalAmount;
        private Guna.UI2.WinForms.Guna2TextBox txtStaffName;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2ComboBox cboStaffID;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2TextBox txtSupplierName;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2ComboBox cboSupplierID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox txtImpID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private Bunifu.UI.WinForms.BunifuGroupBox bunifuGroupBox1;
        private Guna.UI2.WinForms.Guna2TextBox txtAmount;
        private Guna.UI2.WinForms.Guna2TextBox txtUnitPrice;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton btnDeleteDetail;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton btnUpdateDetail;
        private Bunifu.UI.WinForms.BunifuButton.BunifuButton btnImportDetailInsert;
        private Guna.UI2.WinForms.Guna2TextBox txtQuantity;
        private Guna.UI2.WinForms.Guna2TextBox txtBookTitle;
        private Guna.UI2.WinForms.Guna2ComboBox cboBookID;
        private System.Windows.Forms.Panel panel3;
        private Guna.UI2.WinForms.Guna2DataGridView dgvImportBook;
        private Guna.UI2.WinForms.Guna2TextBox txtImportSearch;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridViewTextBoxColumn BookCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn BookTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn ImportQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn UnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private Bunifu.UI.WinForms.BunifuDatePicker dtpImpDate;
        private System.Windows.Forms.Label label8;
    }
}