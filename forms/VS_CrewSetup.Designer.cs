namespace TBDT.Forms
{
    partial class VS_CrewSetup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VS_CrewSetup));
            this.layoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.layoutCrewDetail = new System.Windows.Forms.TableLayoutPanel();
            this.grdSung = new System.Windows.Forms.DataGridView();
            this.GunId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grdUsersShooting = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThuTu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuanHamId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuanHam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ChucVu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DonVi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.layoutUserShootingButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnUserUp = new System.Windows.Forms.Button();
            this.btnUserDown = new System.Windows.Forms.Button();
            this.btnRemoveUser = new System.Windows.Forms.Button();
            this.lblSetupTitle = new System.Windows.Forms.Label();
            this.gbUserList = new System.Windows.Forms.GroupBox();
            this.layoutUserList = new System.Windows.Forms.TableLayoutPanel();
            this.grdUsersList = new System.Windows.Forms.DataGridView();
            this.userList_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userList_ThuTu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userList_Ten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userList_QuanHamId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userList_QuanHam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userList_ChucVu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userList_DonVi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.userList_GhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnPickCrew = new System.Windows.Forms.Button();
            this.btnPickTeacher = new System.Windows.Forms.Button();
            this.gbFilter = new System.Windows.Forms.GroupBox();
            this.layoutFilter = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbFilterTen = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cboFilterQuanHam = new System.Windows.Forms.ComboBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tbFilterChucVu = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tbFilterDonVi = new System.Windows.Forms.TextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.tbFilterGhiChu = new System.Windows.Forms.TextBox();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.layoutMainButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnStartShooting = new System.Windows.Forms.Button();
            this.btnLoadSetup = new System.Windows.Forms.Button();
            this.btnSaveSetup = new System.Windows.Forms.Button();
            this.btnSaveSetupForNextTime = new System.Windows.Forms.Button();
            this.cbSetupCrew = new System.Windows.Forms.CheckBox();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.layoutTeacher = new System.Windows.Forms.TableLayoutPanel();
            this.grdTeacher = new System.Windows.Forms.DataGridView();
            this.teacher_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teacher_ThuTu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teacher_Ten = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teacher_QuanHamId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teacher_QuanHam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teacher_ChucVu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teacher_DonVi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.teacher_GhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRemoveTeacher = new System.Windows.Forms.Button();
            this.layoutMain.SuspendLayout();
            this.layoutCrewDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSung)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdUsersShooting)).BeginInit();
            this.layoutUserShootingButtons.SuspendLayout();
            this.gbUserList.SuspendLayout();
            this.layoutUserList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdUsersList)).BeginInit();
            this.gbFilter.SuspendLayout();
            this.layoutFilter.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.layoutMainButtons.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.layoutTeacher.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdTeacher)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutMain
            // 
            this.layoutMain.BackColor = System.Drawing.SystemColors.Control;
            this.layoutMain.ColumnCount = 1;
            this.layoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Controls.Add(this.layoutCrewDetail, 0, 0);
            this.layoutMain.Controls.Add(this.gbUserList, 0, 2);
            this.layoutMain.Controls.Add(this.gbFilter, 0, 3);
            this.layoutMain.Controls.Add(this.layoutMainButtons, 0, 4);
            this.layoutMain.Controls.Add(this.groupBox6, 0, 1);
            this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMain.Location = new System.Drawing.Point(0, 0);
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.RowCount = 5;
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 285F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.layoutMain.Size = new System.Drawing.Size(984, 761);
            this.layoutMain.TabIndex = 0;
            // 
            // layoutCrewDetail
            // 
            this.layoutCrewDetail.BackColor = System.Drawing.SystemColors.Control;
            this.layoutCrewDetail.ColumnCount = 3;
            this.layoutCrewDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.layoutCrewDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutCrewDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.layoutCrewDetail.Controls.Add(this.grdSung, 0, 1);
            this.layoutCrewDetail.Controls.Add(this.grdUsersShooting, 1, 1);
            this.layoutCrewDetail.Controls.Add(this.layoutUserShootingButtons, 2, 1);
            this.layoutCrewDetail.Controls.Add(this.lblSetupTitle, 1, 0);
            this.layoutCrewDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutCrewDetail.Location = new System.Drawing.Point(3, 3);
            this.layoutCrewDetail.Name = "layoutCrewDetail";
            this.layoutCrewDetail.RowCount = 2;
            this.layoutCrewDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17.78523F));
            this.layoutCrewDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 82.21477F));
            this.layoutCrewDetail.Size = new System.Drawing.Size(978, 279);
            this.layoutCrewDetail.TabIndex = 0;
            // 
            // grdSung
            // 
            this.grdSung.AllowUserToResizeColumns = false;
            this.grdSung.AllowUserToResizeRows = false;
            this.grdSung.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdSung.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.GunId});
            this.grdSung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSung.Location = new System.Drawing.Point(3, 52);
            this.grdSung.MultiSelect = false;
            this.grdSung.Name = "grdSung";
            this.grdSung.RowHeadersVisible = false;
            this.grdSung.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.grdSung.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdSung.Size = new System.Drawing.Size(44, 224);
            this.grdSung.TabIndex = 0;
            this.grdSung.SelectionChanged += new System.EventHandler(this.grdSung_SelectionChanged);
            // 
            // GunId
            // 
            this.GunId.DataPropertyName = "GunId";
            this.GunId.HeaderText = "Súng";
            this.GunId.Name = "GunId";
            this.GunId.ReadOnly = true;
            // 
            // grdUsersShooting
            // 
            this.grdUsersShooting.AllowUserToResizeRows = false;
            this.grdUsersShooting.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdUsersShooting.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.ThuTu,
            this.Ten,
            this.QuanHamId,
            this.QuanHam,
            this.ChucVu,
            this.DonVi,
            this.GhiChu});
            this.grdUsersShooting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdUsersShooting.Location = new System.Drawing.Point(53, 52);
            this.grdUsersShooting.MultiSelect = false;
            this.grdUsersShooting.Name = "grdUsersShooting";
            this.grdUsersShooting.RowHeadersVisible = false;
            this.grdUsersShooting.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdUsersShooting.Size = new System.Drawing.Size(872, 224);
            this.grdUsersShooting.TabIndex = 1;
            this.grdUsersShooting.SelectionChanged += new System.EventHandler(this.grdUsersShooting_SelectionChanged);
            // 
            // Id
            // 
            this.Id.DataPropertyName = "Id";
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.Visible = false;
            // 
            // ThuTu
            // 
            this.ThuTu.DataPropertyName = "ThuTu";
            this.ThuTu.HeaderText = "STT";
            this.ThuTu.Name = "ThuTu";
            this.ThuTu.ReadOnly = true;
            this.ThuTu.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.ThuTu.Visible = false;
            this.ThuTu.Width = 50;
            // 
            // Ten
            // 
            this.Ten.DataPropertyName = "Ten";
            this.Ten.HeaderText = "Tên";
            this.Ten.MinimumWidth = 150;
            this.Ten.Name = "Ten";
            this.Ten.ReadOnly = true;
            this.Ten.Width = 200;
            // 
            // QuanHamId
            // 
            this.QuanHamId.DataPropertyName = "QuanHamId";
            this.QuanHamId.HeaderText = "QuanHamId";
            this.QuanHamId.Name = "QuanHamId";
            this.QuanHamId.Visible = false;
            // 
            // QuanHam
            // 
            this.QuanHam.DataPropertyName = "QuanHam";
            this.QuanHam.HeaderText = "Quân hàm";
            this.QuanHam.MinimumWidth = 80;
            this.QuanHam.Name = "QuanHam";
            this.QuanHam.ReadOnly = true;
            // 
            // ChucVu
            // 
            this.ChucVu.DataPropertyName = "ChucVu";
            this.ChucVu.HeaderText = "Chức vụ";
            this.ChucVu.MinimumWidth = 100;
            this.ChucVu.Name = "ChucVu";
            this.ChucVu.ReadOnly = true;
            this.ChucVu.Width = 150;
            // 
            // DonVi
            // 
            this.DonVi.DataPropertyName = "DonVi";
            this.DonVi.HeaderText = "Đơn vị";
            this.DonVi.MinimumWidth = 100;
            this.DonVi.Name = "DonVi";
            this.DonVi.ReadOnly = true;
            this.DonVi.Width = 150;
            // 
            // GhiChu
            // 
            this.GhiChu.DataPropertyName = "GhiChu";
            this.GhiChu.HeaderText = "Ghi chú";
            this.GhiChu.MinimumWidth = 100;
            this.GhiChu.Name = "GhiChu";
            this.GhiChu.ReadOnly = true;
            this.GhiChu.Width = 150;
            // 
            // layoutUserShootingButtons
            // 
            this.layoutUserShootingButtons.BackColor = System.Drawing.SystemColors.Control;
            this.layoutUserShootingButtons.ColumnCount = 1;
            this.layoutUserShootingButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutUserShootingButtons.Controls.Add(this.btnUserUp, 0, 0);
            this.layoutUserShootingButtons.Controls.Add(this.btnUserDown, 0, 1);
            this.layoutUserShootingButtons.Controls.Add(this.btnRemoveUser, 0, 2);
            this.layoutUserShootingButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutUserShootingButtons.Location = new System.Drawing.Point(931, 52);
            this.layoutUserShootingButtons.Name = "layoutUserShootingButtons";
            this.layoutUserShootingButtons.RowCount = 3;
            this.layoutUserShootingButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutUserShootingButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.layoutUserShootingButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.layoutUserShootingButtons.Size = new System.Drawing.Size(44, 224);
            this.layoutUserShootingButtons.TabIndex = 2;
            // 
            // btnUserUp
            // 
            this.btnUserUp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUserUp.Image = ((System.Drawing.Image)(resources.GetObject("btnUserUp.Image")));
            this.btnUserUp.Location = new System.Drawing.Point(3, 3);
            this.btnUserUp.Name = "btnUserUp";
            this.btnUserUp.Size = new System.Drawing.Size(38, 81);
            this.btnUserUp.TabIndex = 0;
            this.btnUserUp.UseVisualStyleBackColor = true;
            this.btnUserUp.Click += new System.EventHandler(this.btnUserUp_Click);
            // 
            // btnUserDown
            // 
            this.btnUserDown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUserDown.Image = ((System.Drawing.Image)(resources.GetObject("btnUserDown.Image")));
            this.btnUserDown.Location = new System.Drawing.Point(3, 90);
            this.btnUserDown.Name = "btnUserDown";
            this.btnUserDown.Size = new System.Drawing.Size(38, 81);
            this.btnUserDown.TabIndex = 1;
            this.btnUserDown.UseVisualStyleBackColor = true;
            this.btnUserDown.Click += new System.EventHandler(this.btnUserDown_Click);
            // 
            // btnRemoveUser
            // 
            this.btnRemoveUser.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnRemoveUser.BackgroundImage")));
            this.btnRemoveUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRemoveUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRemoveUser.Location = new System.Drawing.Point(3, 177);
            this.btnRemoveUser.Name = "btnRemoveUser";
            this.btnRemoveUser.Size = new System.Drawing.Size(38, 44);
            this.btnRemoveUser.TabIndex = 2;
            this.btnRemoveUser.UseVisualStyleBackColor = true;
            this.btnRemoveUser.Click += new System.EventHandler(this.btnRemoveUser_Click);
            // 
            // lblSetupTitle
            // 
            this.lblSetupTitle.AutoSize = true;
            this.lblSetupTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSetupTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSetupTitle.Location = new System.Drawing.Point(53, 0);
            this.lblSetupTitle.Name = "lblSetupTitle";
            this.lblSetupTitle.Size = new System.Drawing.Size(872, 49);
            this.lblSetupTitle.TabIndex = 3;
            this.lblSetupTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbUserList
            // 
            this.gbUserList.Controls.Add(this.layoutUserList);
            this.gbUserList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbUserList.Location = new System.Drawing.Point(3, 368);
            this.gbUserList.Name = "gbUserList";
            this.gbUserList.Size = new System.Drawing.Size(978, 230);
            this.gbUserList.TabIndex = 1;
            this.gbUserList.TabStop = false;
            this.gbUserList.Text = "Danh sách người dùng";
            // 
            // layoutUserList
            // 
            this.layoutUserList.ColumnCount = 2;
            this.layoutUserList.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutUserList.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.layoutUserList.Controls.Add(this.grdUsersList, 0, 0);
            this.layoutUserList.Controls.Add(this.btnPickCrew, 1, 0);
            this.layoutUserList.Controls.Add(this.btnPickTeacher, 1, 1);
            this.layoutUserList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutUserList.Location = new System.Drawing.Point(3, 16);
            this.layoutUserList.Name = "layoutUserList";
            this.layoutUserList.RowCount = 3;
            this.layoutUserList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.layoutUserList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.layoutUserList.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutUserList.Size = new System.Drawing.Size(972, 211);
            this.layoutUserList.TabIndex = 2;
            // 
            // grdUsersList
            // 
            this.grdUsersList.AllowUserToResizeRows = false;
            this.grdUsersList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdUsersList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.userList_Id,
            this.userList_ThuTu,
            this.userList_Ten,
            this.userList_QuanHamId,
            this.userList_QuanHam,
            this.userList_ChucVu,
            this.userList_DonVi,
            this.userList_GhiChu});
            this.grdUsersList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdUsersList.Location = new System.Drawing.Point(3, 3);
            this.grdUsersList.MultiSelect = false;
            this.grdUsersList.Name = "grdUsersList";
            this.grdUsersList.RowHeadersVisible = false;
            this.layoutUserList.SetRowSpan(this.grdUsersList, 3);
            this.grdUsersList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdUsersList.Size = new System.Drawing.Size(916, 205);
            this.grdUsersList.TabIndex = 1;
            this.grdUsersList.SelectionChanged += new System.EventHandler(this.grdUsersList_SelectionChanged);
            // 
            // userList_Id
            // 
            this.userList_Id.DataPropertyName = "Id";
            this.userList_Id.HeaderText = "Id";
            this.userList_Id.Name = "userList_Id";
            this.userList_Id.Visible = false;
            // 
            // userList_ThuTu
            // 
            this.userList_ThuTu.DataPropertyName = "ThuTu";
            this.userList_ThuTu.HeaderText = "STT";
            this.userList_ThuTu.Name = "userList_ThuTu";
            this.userList_ThuTu.ReadOnly = true;
            this.userList_ThuTu.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.userList_ThuTu.Width = 50;
            // 
            // userList_Ten
            // 
            this.userList_Ten.DataPropertyName = "Ten";
            this.userList_Ten.HeaderText = "Tên";
            this.userList_Ten.MinimumWidth = 150;
            this.userList_Ten.Name = "userList_Ten";
            this.userList_Ten.ReadOnly = true;
            this.userList_Ten.Width = 200;
            // 
            // userList_QuanHamId
            // 
            this.userList_QuanHamId.DataPropertyName = "QuanHamId";
            this.userList_QuanHamId.HeaderText = "QuanHamId";
            this.userList_QuanHamId.Name = "userList_QuanHamId";
            this.userList_QuanHamId.Visible = false;
            // 
            // userList_QuanHam
            // 
            this.userList_QuanHam.DataPropertyName = "QuanHam";
            this.userList_QuanHam.HeaderText = "Quân hàm";
            this.userList_QuanHam.MinimumWidth = 50;
            this.userList_QuanHam.Name = "userList_QuanHam";
            this.userList_QuanHam.ReadOnly = true;
            // 
            // userList_ChucVu
            // 
            this.userList_ChucVu.DataPropertyName = "ChucVu";
            this.userList_ChucVu.HeaderText = "Chức vụ";
            this.userList_ChucVu.MinimumWidth = 100;
            this.userList_ChucVu.Name = "userList_ChucVu";
            this.userList_ChucVu.ReadOnly = true;
            this.userList_ChucVu.Width = 150;
            // 
            // userList_DonVi
            // 
            this.userList_DonVi.DataPropertyName = "DonVi";
            this.userList_DonVi.HeaderText = "Đơn vị";
            this.userList_DonVi.MinimumWidth = 100;
            this.userList_DonVi.Name = "userList_DonVi";
            this.userList_DonVi.ReadOnly = true;
            this.userList_DonVi.Width = 150;
            // 
            // userList_GhiChu
            // 
            this.userList_GhiChu.DataPropertyName = "GhiChu";
            this.userList_GhiChu.HeaderText = "Ghi chú";
            this.userList_GhiChu.MinimumWidth = 100;
            this.userList_GhiChu.Name = "userList_GhiChu";
            this.userList_GhiChu.ReadOnly = true;
            this.userList_GhiChu.Width = 150;
            // 
            // btnPickCrew
            // 
            this.btnPickCrew.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnPickCrew.BackgroundImage")));
            this.btnPickCrew.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPickCrew.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPickCrew.Location = new System.Drawing.Point(925, 3);
            this.btnPickCrew.Name = "btnPickCrew";
            this.btnPickCrew.Size = new System.Drawing.Size(44, 74);
            this.btnPickCrew.TabIndex = 2;
            this.btnPickCrew.UseVisualStyleBackColor = true;
            this.btnPickCrew.Click += new System.EventHandler(this.btnPickCrew_Click);
            // 
            // btnPickTeacher
            // 
            this.btnPickTeacher.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnPickTeacher.BackgroundImage")));
            this.btnPickTeacher.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPickTeacher.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPickTeacher.Location = new System.Drawing.Point(925, 83);
            this.btnPickTeacher.Name = "btnPickTeacher";
            this.btnPickTeacher.Size = new System.Drawing.Size(44, 74);
            this.btnPickTeacher.TabIndex = 3;
            this.btnPickTeacher.UseVisualStyleBackColor = true;
            this.btnPickTeacher.Click += new System.EventHandler(this.btnPickTeacher_Click);
            // 
            // gbFilter
            // 
            this.gbFilter.Controls.Add(this.layoutFilter);
            this.gbFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbFilter.Location = new System.Drawing.Point(3, 604);
            this.gbFilter.Name = "gbFilter";
            this.gbFilter.Size = new System.Drawing.Size(978, 74);
            this.gbFilter.TabIndex = 2;
            this.gbFilter.TabStop = false;
            this.gbFilter.Text = "Lọc";
            // 
            // layoutFilter
            // 
            this.layoutFilter.ColumnCount = 6;
            this.layoutFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.layoutFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.layoutFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.layoutFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.layoutFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.layoutFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 102F));
            this.layoutFilter.Controls.Add(this.groupBox1, 0, 0);
            this.layoutFilter.Controls.Add(this.groupBox2, 1, 0);
            this.layoutFilter.Controls.Add(this.groupBox3, 2, 0);
            this.layoutFilter.Controls.Add(this.groupBox4, 3, 0);
            this.layoutFilter.Controls.Add(this.groupBox5, 4, 0);
            this.layoutFilter.Controls.Add(this.btnResetFilter, 5, 0);
            this.layoutFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutFilter.Location = new System.Drawing.Point(3, 16);
            this.layoutFilter.Name = "layoutFilter";
            this.layoutFilter.RowCount = 1;
            this.layoutFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutFilter.Size = new System.Drawing.Size(972, 55);
            this.layoutFilter.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbFilterTen);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(168, 49);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tên";
            // 
            // tbFilterTen
            // 
            this.tbFilterTen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbFilterTen.Location = new System.Drawing.Point(3, 16);
            this.tbFilterTen.Name = "tbFilterTen";
            this.tbFilterTen.Size = new System.Drawing.Size(162, 20);
            this.tbFilterTen.TabIndex = 0;
            this.tbFilterTen.TextChanged += new System.EventHandler(this.tbFilterTen_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cboFilterQuanHam);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(177, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(168, 49);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Quân hàm";
            // 
            // cboFilterQuanHam
            // 
            this.cboFilterQuanHam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboFilterQuanHam.FormattingEnabled = true;
            this.cboFilterQuanHam.Location = new System.Drawing.Point(3, 16);
            this.cboFilterQuanHam.Name = "cboFilterQuanHam";
            this.cboFilterQuanHam.Size = new System.Drawing.Size(162, 21);
            this.cboFilterQuanHam.TabIndex = 0;
            this.cboFilterQuanHam.SelectedIndexChanged += new System.EventHandler(this.cboFilterQuanHam_SelectedIndexChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tbFilterChucVu);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(351, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(168, 49);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Chức vụ";
            // 
            // tbFilterChucVu
            // 
            this.tbFilterChucVu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbFilterChucVu.Location = new System.Drawing.Point(3, 16);
            this.tbFilterChucVu.Name = "tbFilterChucVu";
            this.tbFilterChucVu.Size = new System.Drawing.Size(162, 20);
            this.tbFilterChucVu.TabIndex = 0;
            this.tbFilterChucVu.TextChanged += new System.EventHandler(this.tbFilterChucVu_TextChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.tbFilterDonVi);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Location = new System.Drawing.Point(525, 3);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(168, 49);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Đơn vị";
            // 
            // tbFilterDonVi
            // 
            this.tbFilterDonVi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbFilterDonVi.Location = new System.Drawing.Point(3, 16);
            this.tbFilterDonVi.Name = "tbFilterDonVi";
            this.tbFilterDonVi.Size = new System.Drawing.Size(162, 20);
            this.tbFilterDonVi.TabIndex = 0;
            this.tbFilterDonVi.TextChanged += new System.EventHandler(this.tbFilterDonVi_TextChanged);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.tbFilterGhiChu);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Location = new System.Drawing.Point(699, 3);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(168, 49);
            this.groupBox5.TabIndex = 4;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Ghi chú";
            // 
            // tbFilterGhiChu
            // 
            this.tbFilterGhiChu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbFilterGhiChu.Location = new System.Drawing.Point(3, 16);
            this.tbFilterGhiChu.Name = "tbFilterGhiChu";
            this.tbFilterGhiChu.Size = new System.Drawing.Size(162, 20);
            this.tbFilterGhiChu.TabIndex = 0;
            this.tbFilterGhiChu.TextChanged += new System.EventHandler(this.tbFilterGhiChu_TextChanged);
            // 
            // btnResetFilter
            // 
            this.btnResetFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnResetFilter.Image = ((System.Drawing.Image)(resources.GetObject("btnResetFilter.Image")));
            this.btnResetFilter.Location = new System.Drawing.Point(878, 8);
            this.btnResetFilter.Margin = new System.Windows.Forms.Padding(8);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(86, 39);
            this.btnResetFilter.TabIndex = 5;
            this.btnResetFilter.Text = "Cài đặt lại";
            this.btnResetFilter.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnResetFilter.UseVisualStyleBackColor = true;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
            // 
            // layoutMainButtons
            // 
            this.layoutMainButtons.ColumnCount = 6;
            this.layoutMainButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.layoutMainButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.layoutMainButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.layoutMainButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMainButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.layoutMainButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.layoutMainButtons.Controls.Add(this.btnStartShooting, 5, 0);
            this.layoutMainButtons.Controls.Add(this.btnLoadSetup, 0, 0);
            this.layoutMainButtons.Controls.Add(this.btnSaveSetup, 1, 0);
            this.layoutMainButtons.Controls.Add(this.btnSaveSetupForNextTime, 2, 0);
            this.layoutMainButtons.Controls.Add(this.cbSetupCrew, 4, 0);
            this.layoutMainButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMainButtons.Location = new System.Drawing.Point(3, 684);
            this.layoutMainButtons.Name = "layoutMainButtons";
            this.layoutMainButtons.RowCount = 1;
            this.layoutMainButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMainButtons.Size = new System.Drawing.Size(978, 74);
            this.layoutMainButtons.TabIndex = 3;
            // 
            // btnStartShooting
            // 
            this.btnStartShooting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnStartShooting.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartShooting.Image = ((System.Drawing.Image)(resources.GetObject("btnStartShooting.Image")));
            this.btnStartShooting.Location = new System.Drawing.Point(781, 3);
            this.btnStartShooting.Name = "btnStartShooting";
            this.btnStartShooting.Size = new System.Drawing.Size(194, 68);
            this.btnStartShooting.TabIndex = 2;
            this.btnStartShooting.Text = "Bắt đầu";
            this.btnStartShooting.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnStartShooting.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnStartShooting.UseVisualStyleBackColor = true;
            this.btnStartShooting.Click += new System.EventHandler(this.btnStartShooting_Click);
            // 
            // btnLoadSetup
            // 
            this.btnLoadSetup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLoadSetup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadSetup.Image = ((System.Drawing.Image)(resources.GetObject("btnLoadSetup.Image")));
            this.btnLoadSetup.Location = new System.Drawing.Point(3, 3);
            this.btnLoadSetup.Name = "btnLoadSetup";
            this.btnLoadSetup.Size = new System.Drawing.Size(144, 68);
            this.btnLoadSetup.TabIndex = 1;
            this.btnLoadSetup.Text = "Đọc thiết lập";
            this.btnLoadSetup.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLoadSetup.UseVisualStyleBackColor = true;
            this.btnLoadSetup.Click += new System.EventHandler(this.btnLoadSetup_Click);
            // 
            // btnSaveSetup
            // 
            this.btnSaveSetup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaveSetup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveSetup.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveSetup.Image")));
            this.btnSaveSetup.Location = new System.Drawing.Point(153, 3);
            this.btnSaveSetup.Name = "btnSaveSetup";
            this.btnSaveSetup.Size = new System.Drawing.Size(144, 68);
            this.btnSaveSetup.TabIndex = 0;
            this.btnSaveSetup.Text = "Lưu thiết lập";
            this.btnSaveSetup.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSaveSetup.UseVisualStyleBackColor = true;
            this.btnSaveSetup.Click += new System.EventHandler(this.btnSaveSetup_Click);
            // 
            // btnSaveSetupForNextTime
            // 
            this.btnSaveSetupForNextTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSaveSetupForNextTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveSetupForNextTime.Image = ((System.Drawing.Image)(resources.GetObject("btnSaveSetupForNextTime.Image")));
            this.btnSaveSetupForNextTime.Location = new System.Drawing.Point(303, 3);
            this.btnSaveSetupForNextTime.Name = "btnSaveSetupForNextTime";
            this.btnSaveSetupForNextTime.Size = new System.Drawing.Size(144, 68);
            this.btnSaveSetupForNextTime.TabIndex = 3;
            this.btnSaveSetupForNextTime.Text = "Áp dụng cho lần bắn sau";
            this.btnSaveSetupForNextTime.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSaveSetupForNextTime.UseVisualStyleBackColor = true;
            this.btnSaveSetupForNextTime.Click += new System.EventHandler(this.btnSaveSetupForNextTime_Click);
            // 
            // cbSetupCrew
            // 
            this.cbSetupCrew.AutoSize = true;
            this.cbSetupCrew.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbSetupCrew.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSetupCrew.Location = new System.Drawing.Point(681, 3);
            this.cbSetupCrew.Name = "cbSetupCrew";
            this.cbSetupCrew.Size = new System.Drawing.Size(94, 68);
            this.cbSetupCrew.TabIndex = 4;
            this.cbSetupCrew.Text = "Thiết lập kíp bắn";
            this.cbSetupCrew.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cbSetupCrew.UseVisualStyleBackColor = true;
            this.cbSetupCrew.CheckedChanged += new System.EventHandler(this.cbSetupCrew_CheckedChanged);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.layoutTeacher);
            this.groupBox6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox6.Location = new System.Drawing.Point(3, 288);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(978, 74);
            this.groupBox6.TabIndex = 4;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Phụ trách kíp bắn";
            // 
            // layoutTeacher
            // 
            this.layoutTeacher.ColumnCount = 3;
            this.layoutTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.layoutTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutTeacher.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.layoutTeacher.Controls.Add(this.grdTeacher, 1, 0);
            this.layoutTeacher.Controls.Add(this.btnRemoveTeacher, 2, 0);
            this.layoutTeacher.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutTeacher.Location = new System.Drawing.Point(3, 16);
            this.layoutTeacher.Name = "layoutTeacher";
            this.layoutTeacher.RowCount = 1;
            this.layoutTeacher.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutTeacher.Size = new System.Drawing.Size(972, 55);
            this.layoutTeacher.TabIndex = 0;
            // 
            // grdTeacher
            // 
            this.grdTeacher.AllowUserToResizeRows = false;
            this.grdTeacher.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdTeacher.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.teacher_Id,
            this.teacher_ThuTu,
            this.teacher_Ten,
            this.teacher_QuanHamId,
            this.teacher_QuanHam,
            this.teacher_ChucVu,
            this.teacher_DonVi,
            this.teacher_GhiChu});
            this.grdTeacher.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdTeacher.Location = new System.Drawing.Point(51, 3);
            this.grdTeacher.MultiSelect = false;
            this.grdTeacher.Name = "grdTeacher";
            this.grdTeacher.RowHeadersVisible = false;
            this.grdTeacher.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdTeacher.Size = new System.Drawing.Size(870, 49);
            this.grdTeacher.TabIndex = 0;
            this.grdTeacher.SelectionChanged += new System.EventHandler(this.grdTeacher_SelectionChanged);
            // 
            // teacher_Id
            // 
            this.teacher_Id.DataPropertyName = "Id";
            this.teacher_Id.HeaderText = "Id";
            this.teacher_Id.Name = "teacher_Id";
            this.teacher_Id.Visible = false;
            // 
            // teacher_ThuTu
            // 
            this.teacher_ThuTu.DataPropertyName = "ThuTu";
            this.teacher_ThuTu.HeaderText = "STT";
            this.teacher_ThuTu.Name = "teacher_ThuTu";
            this.teacher_ThuTu.Visible = false;
            // 
            // teacher_Ten
            // 
            this.teacher_Ten.DataPropertyName = "Ten";
            this.teacher_Ten.HeaderText = "Tên";
            this.teacher_Ten.MinimumWidth = 150;
            this.teacher_Ten.Name = "teacher_Ten";
            this.teacher_Ten.ReadOnly = true;
            this.teacher_Ten.Width = 200;
            // 
            // teacher_QuanHamId
            // 
            this.teacher_QuanHamId.DataPropertyName = "QuanHamId";
            this.teacher_QuanHamId.HeaderText = "QuanHamId";
            this.teacher_QuanHamId.Name = "teacher_QuanHamId";
            this.teacher_QuanHamId.Visible = false;
            // 
            // teacher_QuanHam
            // 
            this.teacher_QuanHam.DataPropertyName = "QuanHam";
            this.teacher_QuanHam.HeaderText = "Quân hàm";
            this.teacher_QuanHam.MinimumWidth = 80;
            this.teacher_QuanHam.Name = "teacher_QuanHam";
            this.teacher_QuanHam.ReadOnly = true;
            // 
            // teacher_ChucVu
            // 
            this.teacher_ChucVu.DataPropertyName = "ChucVu";
            this.teacher_ChucVu.HeaderText = "Chức vụ";
            this.teacher_ChucVu.MinimumWidth = 100;
            this.teacher_ChucVu.Name = "teacher_ChucVu";
            this.teacher_ChucVu.ReadOnly = true;
            this.teacher_ChucVu.Width = 150;
            // 
            // teacher_DonVi
            // 
            this.teacher_DonVi.DataPropertyName = "DonVi";
            this.teacher_DonVi.HeaderText = "Đơn vị";
            this.teacher_DonVi.MinimumWidth = 100;
            this.teacher_DonVi.Name = "teacher_DonVi";
            this.teacher_DonVi.ReadOnly = true;
            this.teacher_DonVi.Width = 150;
            // 
            // teacher_GhiChu
            // 
            this.teacher_GhiChu.DataPropertyName = "GhiChu";
            this.teacher_GhiChu.HeaderText = "Ghi chú";
            this.teacher_GhiChu.MinimumWidth = 100;
            this.teacher_GhiChu.Name = "teacher_GhiChu";
            this.teacher_GhiChu.ReadOnly = true;
            this.teacher_GhiChu.Width = 150;
            // 
            // btnRemoveTeacher
            // 
            this.btnRemoveTeacher.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnRemoveTeacher.BackgroundImage")));
            this.btnRemoveTeacher.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnRemoveTeacher.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRemoveTeacher.Location = new System.Drawing.Point(927, 3);
            this.btnRemoveTeacher.Name = "btnRemoveTeacher";
            this.btnRemoveTeacher.Size = new System.Drawing.Size(42, 49);
            this.btnRemoveTeacher.TabIndex = 1;
            this.btnRemoveTeacher.UseVisualStyleBackColor = true;
            this.btnRemoveTeacher.Click += new System.EventHandler(this.btnRemoveTeacher_Click);
            // 
            // VS_CrewSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 761);
            this.Controls.Add(this.layoutMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1000, 800);
            this.Name = "VS_CrewSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "THIẾT LẬP KÍP BẮN";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.VS_CrewSetup_FormClosed);
            this.layoutMain.ResumeLayout(false);
            this.layoutCrewDetail.ResumeLayout(false);
            this.layoutCrewDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSung)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdUsersShooting)).EndInit();
            this.layoutUserShootingButtons.ResumeLayout(false);
            this.gbUserList.ResumeLayout(false);
            this.layoutUserList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdUsersList)).EndInit();
            this.gbFilter.ResumeLayout(false);
            this.layoutFilter.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.layoutMainButtons.ResumeLayout(false);
            this.layoutMainButtons.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.layoutTeacher.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdTeacher)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel layoutMain;
        private System.Windows.Forms.TableLayoutPanel layoutCrewDetail;
        private System.Windows.Forms.DataGridView grdSung;
        private System.Windows.Forms.DataGridView grdUsersShooting;
        private System.Windows.Forms.GroupBox gbUserList;
        private System.Windows.Forms.DataGridView grdUsersList;
        private System.Windows.Forms.DataGridViewTextBoxColumn userList_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn userList_ThuTu;
        private System.Windows.Forms.DataGridViewTextBoxColumn userList_Ten;
        private System.Windows.Forms.DataGridViewTextBoxColumn userList_QuanHamId;
        private System.Windows.Forms.DataGridViewTextBoxColumn userList_QuanHam;
        private System.Windows.Forms.DataGridViewTextBoxColumn userList_ChucVu;
        private System.Windows.Forms.DataGridViewTextBoxColumn userList_DonVi;
        private System.Windows.Forms.DataGridViewTextBoxColumn userList_GhiChu;
        private System.Windows.Forms.GroupBox gbFilter;
        private System.Windows.Forms.TableLayoutPanel layoutFilter;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.TextBox tbFilterTen;
        private System.Windows.Forms.TextBox tbFilterChucVu;
        private System.Windows.Forms.TextBox tbFilterDonVi;
        private System.Windows.Forms.TextBox tbFilterGhiChu;
        private System.Windows.Forms.ComboBox cboFilterQuanHam;
        private System.Windows.Forms.DataGridViewTextBoxColumn GunId;
        private System.Windows.Forms.TableLayoutPanel layoutUserShootingButtons;
        private System.Windows.Forms.Button btnUserUp;
        private System.Windows.Forms.Button btnUserDown;
        private System.Windows.Forms.TableLayoutPanel layoutMainButtons;
        private System.Windows.Forms.Button btnSaveSetup;
        private System.Windows.Forms.Button btnLoadSetup;
        private System.Windows.Forms.Button btnStartShooting;
        private System.Windows.Forms.Label lblSetupTitle;
        private System.Windows.Forms.Button btnSaveSetupForNextTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThuTu;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ten;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuanHamId;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuanHam;
        private System.Windows.Forms.DataGridViewTextBoxColumn ChucVu;
        private System.Windows.Forms.DataGridViewTextBoxColumn DonVi;
        private System.Windows.Forms.DataGridViewTextBoxColumn GhiChu;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.TableLayoutPanel layoutTeacher;
        private System.Windows.Forms.DataGridView grdTeacher;
        private System.Windows.Forms.TableLayoutPanel layoutUserList;
        private System.Windows.Forms.Button btnPickCrew;
        private System.Windows.Forms.Button btnPickTeacher;
        private System.Windows.Forms.DataGridViewTextBoxColumn teacher_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn teacher_ThuTu;
        private System.Windows.Forms.DataGridViewTextBoxColumn teacher_Ten;
        private System.Windows.Forms.DataGridViewTextBoxColumn teacher_QuanHamId;
        private System.Windows.Forms.DataGridViewTextBoxColumn teacher_QuanHam;
        private System.Windows.Forms.DataGridViewTextBoxColumn teacher_ChucVu;
        private System.Windows.Forms.DataGridViewTextBoxColumn teacher_DonVi;
        private System.Windows.Forms.DataGridViewTextBoxColumn teacher_GhiChu;
        private System.Windows.Forms.Button btnRemoveTeacher;
        private System.Windows.Forms.Button btnRemoveUser;
        private System.Windows.Forms.CheckBox cbSetupCrew;
    }
}