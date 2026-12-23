using System.Drawing;
using System.Windows.Forms;

namespace EmployeeApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освобождает компоненты формы при её закрытии.
        /// </summary>
        /// <param name="disposing">Признак освобождения управляемых ресурсов.</param>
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
        /// Создаёт и настраивает элементы управления главной формы.
        /// </summary>
        private void InitializeComponent()
        {
            this.layoutRoot = new TableLayoutPanel();
            this.layoutLeft = new TableLayoutPanel();
            this.groupAdd = new GroupBox();
            this.lblName = new Label();
            this.txtName = new TextBox();
            this.lblPosition = new Label();
            this.cmbPosition = new ComboBox();
            this.lblBaseSalaryCaption = new Label();
            this.numBaseSalary = new NumericUpDown();
            this.btnAddEmployee = new Button();
            this.groupEmployees = new GroupBox();
            this.dgvEmployees = new DataGridView();
            this.colName = new DataGridViewTextBoxColumn();
            this.colPosition = new DataGridViewTextBoxColumn();
            this.colSalary = new DataGridViewTextBoxColumn();
            this.layoutRight = new TableLayoutPanel();
            this.groupSelected = new GroupBox();
            this.lblSelectedName = new Label();
            this.lblSelectedRole = new Label();
            this.lblBaseSalary = new Label();
            this.lblBankCaption = new Label();
            this.cmbBank = new ComboBox();
            this.groupResult = new GroupBox();
            this.txtInfo = new TextBox();
            this.lblPayout = new Label();
            this.layoutDecorators = new TableLayoutPanel();
            this.groupEnglish = new GroupBox();
            this.lblCertificateTitle = new Label();
            this.txtExaminationTitle = new TextBox();
            this.lblCertificateYear = new Label();
            this.numCertificateYear = new NumericUpDown();
            this.btnAddEnglish = new Button();
            this.groupAcademicDegree = new GroupBox();
            this.lblScienceArea = new Label();
            this.txtScienceArea = new TextBox();
            this.lblDissertationTitle = new Label();
            this.txtDissertationTitle = new TextBox();
            this.lblDefenseYear = new Label();
            this.numDefenseYear = new NumericUpDown();
            this.btnAddAcademicDegree = new Button();
            this.lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBaseSalary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCertificateYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDefenseYear)).BeginInit();
            this.layoutRoot.SuspendLayout();
            this.layoutLeft.SuspendLayout();
            this.groupAdd.SuspendLayout();
            this.groupEmployees.SuspendLayout();
            this.layoutRight.SuspendLayout();
            this.groupSelected.SuspendLayout();
            this.groupResult.SuspendLayout();
            this.layoutDecorators.SuspendLayout();
            this.groupEnglish.SuspendLayout();
            this.groupAcademicDegree.SuspendLayout();
            this.SuspendLayout();
            // 
            // layoutRoot
            // 
            this.layoutRoot.ColumnCount = 2;
            this.layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            this.layoutRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            this.layoutRoot.Controls.Add(this.layoutLeft, 0, 0);
            this.layoutRoot.Controls.Add(this.layoutRight, 1, 0);
            this.layoutRoot.Controls.Add(this.lblStatus, 0, 1);
            this.layoutRoot.Dock = DockStyle.Fill;
            this.layoutRoot.Location = new Point(0, 0);
            this.layoutRoot.Name = "layoutRoot";
            this.layoutRoot.Padding = new Padding(12);
            this.layoutRoot.RowCount = 2;
            this.layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.layoutRoot.SetColumnSpan(this.lblStatus, 2);
            this.layoutRoot.Size = new Size(1060, 720);
            this.layoutRoot.TabIndex = 0;
            // 
            // layoutLeft
            // 
            this.layoutLeft.ColumnCount = 1;
            this.layoutLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.layoutLeft.Controls.Add(this.groupAdd, 0, 0);
            this.layoutLeft.Controls.Add(this.groupEmployees, 0, 1);
            this.layoutLeft.Dock = DockStyle.Fill;
            this.layoutLeft.Location = new Point(12, 12);
            this.layoutLeft.Margin = new Padding(0, 0, 8, 0);
            this.layoutLeft.Name = "layoutLeft";
            this.layoutLeft.RowCount = 2;
            this.layoutLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 210F));
            this.layoutLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.layoutLeft.Size = new Size(406, 666);
            this.layoutLeft.TabIndex = 0;
            // 
            // groupAdd
            // 
            this.groupAdd.Controls.Add(this.lblName);
            this.groupAdd.Controls.Add(this.txtName);
            this.groupAdd.Controls.Add(this.lblPosition);
            this.groupAdd.Controls.Add(this.cmbPosition);
            this.groupAdd.Controls.Add(this.lblBaseSalaryCaption);
            this.groupAdd.Controls.Add(this.numBaseSalary);
            this.groupAdd.Controls.Add(this.btnAddEmployee);
            this.groupAdd.Dock = DockStyle.Fill;
            this.groupAdd.Location = new Point(0, 0);
            this.groupAdd.Margin = new Padding(0, 0, 0, 10);
            this.groupAdd.Name = "groupAdd";
            this.groupAdd.Size = new Size(406, 200);
            this.groupAdd.TabIndex = 0;
            this.groupAdd.TabStop = false;
            this.groupAdd.Text = "Новый сотрудник";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(12, 28);
            this.lblName.Name = "lblName";
            this.lblName.Size = new Size(38, 17);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "ФИО";
            // 
            // txtName
            // 
            this.txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtName.Location = new Point(12, 47);
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            this.txtName.Size = new Size(382, 25);
            this.txtName.TabIndex = 1;
            // 
            // lblPosition
            // 
            this.lblPosition.AutoSize = true;
            this.lblPosition.Location = new Point(12, 77);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new Size(77, 17);
            this.lblPosition.TabIndex = 2;
            this.lblPosition.Text = "Должность";
            // 
            // cmbPosition
            // 
            this.cmbPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPosition.FormattingEnabled = true;
            this.cmbPosition.Location = new Point(12, 96);
            this.cmbPosition.Name = "cmbPosition";
            this.cmbPosition.Size = new Size(190, 25);
            this.cmbPosition.TabIndex = 3;
            // 
            // lblBaseSalaryCaption
            // 
            this.lblBaseSalaryCaption.AutoSize = true;
            this.lblBaseSalaryCaption.Location = new Point(214, 77);
            this.lblBaseSalaryCaption.Name = "lblBaseSalaryCaption";
            this.lblBaseSalaryCaption.Size = new Size(132, 17);
            this.lblBaseSalaryCaption.TabIndex = 4;
            this.lblBaseSalaryCaption.Text = "Оклад в месяц, руб.";
            // 
            // numBaseSalary
            // 
            this.numBaseSalary.Location = new Point(214, 96);
            this.numBaseSalary.Name = "numBaseSalary";
            this.numBaseSalary.Size = new Size(160, 25);
            this.numBaseSalary.TabIndex = 5;
            // 
            // btnAddEmployee
            // 
            this.btnAddEmployee.Location = new Point(12, 136);
            this.btnAddEmployee.Name = "btnAddEmployee";
            this.btnAddEmployee.Size = new Size(180, 30);
            this.btnAddEmployee.TabIndex = 6;
            this.btnAddEmployee.Text = "Добавить сотрудника";
            this.btnAddEmployee.UseVisualStyleBackColor = true;
            this.btnAddEmployee.Click += new System.EventHandler(this.btnAddEmployee_Click);
            // 
            // groupEmployees
            // 
            this.groupEmployees.Controls.Add(this.dgvEmployees);
            this.groupEmployees.Dock = DockStyle.Fill;
            this.groupEmployees.Location = new Point(0, 210);
            this.groupEmployees.Margin = new Padding(0);
            this.groupEmployees.Name = "groupEmployees";
            this.groupEmployees.Size = new Size(406, 456);
            this.groupEmployees.TabIndex = 1;
            this.groupEmployees.TabStop = false;
            this.groupEmployees.Text = "Список сотрудников";
            // 
            // dgvEmployees
            // 
            this.dgvEmployees.AllowUserToAddRows = false;
            this.dgvEmployees.AllowUserToDeleteRows = false;
            this.dgvEmployees.AllowUserToResizeRows = false;
            this.dgvEmployees.AutoGenerateColumns = false;
            this.dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployees.BackgroundColor = SystemColors.Window;
            this.dgvEmployees.BorderStyle = BorderStyle.None;
            this.dgvEmployees.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvEmployees.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvEmployees.Columns.AddRange(new DataGridViewColumn[]
            {
                this.colName,
                this.colPosition,
                this.colSalary
            });
            this.dgvEmployees.Dock = DockStyle.Fill;
            this.dgvEmployees.Location = new Point(3, 21);
            this.dgvEmployees.MultiSelect = false;
            this.dgvEmployees.Name = "dgvEmployees";
            this.dgvEmployees.ReadOnly = true;
            this.dgvEmployees.RowHeadersVisible = false;
            this.dgvEmployees.RowTemplate.Height = 28;
            this.dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployees.Size = new Size(400, 432);
            this.dgvEmployees.TabIndex = 0;
            this.dgvEmployees.SelectionChanged +=
                new System.EventHandler(this.dgvEmployees_SelectionChanged);
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Name";
            this.colName.FillWeight = 44F;
            this.colName.HeaderText = "Сотрудник";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPosition
            // 
            this.colPosition.DataPropertyName = "Position";
            this.colPosition.FillWeight = 28F;
            this.colPosition.HeaderText = "Должность";
            this.colPosition.Name = "colPosition";
            this.colPosition.ReadOnly = true;
            this.colPosition.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSalary
            // 
            this.colSalary.DataPropertyName = "BaseSalary";
            this.colSalary.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.colSalary.DefaultCellStyle.Format = "N2";
            this.colSalary.FillWeight = 28F;
            this.colSalary.HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleRight;
            this.colSalary.HeaderText = "Оклад, руб.";
            this.colSalary.Name = "colSalary";
            this.colSalary.ReadOnly = true;
            this.colSalary.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // layoutRight
            // 
            this.layoutRight.ColumnCount = 1;
            this.layoutRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.layoutRight.Controls.Add(this.groupSelected, 0, 0);
            this.layoutRight.Controls.Add(this.groupResult, 0, 1);
            this.layoutRight.Controls.Add(this.layoutDecorators, 0, 2);
            this.layoutRight.Dock = DockStyle.Fill;
            this.layoutRight.Location = new Point(426, 12);
            this.layoutRight.Margin = new Padding(0);
            this.layoutRight.Name = "layoutRight";
            this.layoutRight.RowCount = 3;
            this.layoutRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 154F));
            this.layoutRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.layoutRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 244F));
            this.layoutRight.Size = new Size(622, 666);
            this.layoutRight.TabIndex = 1;
            // 
            // groupSelected
            // 
            this.groupSelected.Controls.Add(this.lblSelectedName);
            this.groupSelected.Controls.Add(this.lblSelectedRole);
            this.groupSelected.Controls.Add(this.lblBaseSalary);
            this.groupSelected.Controls.Add(this.lblBankCaption);
            this.groupSelected.Controls.Add(this.cmbBank);
            this.groupSelected.Dock = DockStyle.Fill;
            this.groupSelected.Location = new Point(0, 0);
            this.groupSelected.Margin = new Padding(0, 0, 0, 10);
            this.groupSelected.Name = "groupSelected";
            this.groupSelected.Size = new Size(622, 144);
            this.groupSelected.TabIndex = 0;
            this.groupSelected.TabStop = false;
            this.groupSelected.Text = "Выбранный сотрудник";
            // 
            // lblSelectedName
            // 
            this.lblSelectedName.AutoSize = true;
            this.lblSelectedName.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            this.lblSelectedName.Location = new Point(12, 25);
            this.lblSelectedName.Name = "lblSelectedName";
            this.lblSelectedName.Size = new Size(177, 20);
            this.lblSelectedName.TabIndex = 0;
            this.lblSelectedName.Text = "Сотрудник не выбран";
            // 
            // lblSelectedRole
            // 
            this.lblSelectedRole.AutoSize = true;
            this.lblSelectedRole.Location = new Point(14, 51);
            this.lblSelectedRole.Name = "lblSelectedRole";
            this.lblSelectedRole.Size = new Size(232, 17);
            this.lblSelectedRole.TabIndex = 1;
            this.lblSelectedRole.Text = "Выберите сотрудника в списке слева.";
            // 
            // lblBaseSalary
            // 
            this.lblBaseSalary.AutoSize = true;
            this.lblBaseSalary.Location = new Point(14, 72);
            this.lblBaseSalary.Name = "lblBaseSalary";
            this.lblBaseSalary.Size = new Size(129, 17);
            this.lblBaseSalary.TabIndex = 2;
            this.lblBaseSalary.Text = "Месячный оклад: —";
            // 
            // lblBankCaption
            // 
            this.lblBankCaption.AutoSize = true;
            this.lblBankCaption.Location = new Point(14, 100);
            this.lblBankCaption.Name = "lblBankCaption";
            this.lblBankCaption.Size = new Size(45, 17);
            this.lblBankCaption.TabIndex = 3;
            this.lblBankCaption.Text = "Банк:";
            // 
            // cmbBank
            // 
            this.cmbBank.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBank.Enabled = false;
            this.cmbBank.FormattingEnabled = true;
            this.cmbBank.Location = new Point(110, 96);
            this.cmbBank.Name = "cmbBank";
            this.cmbBank.Size = new Size(200, 25);
            this.cmbBank.TabIndex = 4;
            this.cmbBank.SelectedIndexChanged +=
                new System.EventHandler(this.cmbBank_SelectedIndexChanged);
            // 
            // groupResult
            // 
            this.groupResult.Controls.Add(this.txtInfo);
            this.groupResult.Controls.Add(this.lblPayout);
            this.groupResult.Dock = DockStyle.Fill;
            this.groupResult.Location = new Point(0, 154);
            this.groupResult.Margin = new Padding(0, 0, 0, 10);
            this.groupResult.Name = "groupResult";
            this.groupResult.Size = new Size(622, 258);
            this.groupResult.TabIndex = 1;
            this.groupResult.TabStop = false;
            this.groupResult.Text = "Информация о сотруднике";
            // 
            // txtInfo
            // 
            this.txtInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                   AnchorStyles.Left | AnchorStyles.Right;
            this.txtInfo.Location = new Point(12, 25);
            this.txtInfo.Multiline = true;
            this.txtInfo.Name = "txtInfo";
            this.txtInfo.ReadOnly = true;
            this.txtInfo.ScrollBars = ScrollBars.Vertical;
            this.txtInfo.Size = new Size(596, 196);
            this.txtInfo.TabIndex = 0;
            this.txtInfo.TabStop = false;
            this.txtInfo.Text = "Здесь появится информация о сотруднике.";
            // 
            // lblPayout
            // 
            this.lblPayout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.lblPayout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblPayout.Location = new Point(12, 224);
            this.lblPayout.Name = "lblPayout";
            this.lblPayout.Size = new Size(596, 24);
            this.lblPayout.TabIndex = 1;
            this.lblPayout.Text = "К перечислению: —";
            this.lblPayout.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // layoutDecorators
            // 
            this.layoutDecorators.ColumnCount = 2;
            this.layoutDecorators.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.layoutDecorators.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.layoutDecorators.Controls.Add(this.groupEnglish, 0, 0);
            this.layoutDecorators.Controls.Add(this.groupAcademicDegree, 1, 0);
            this.layoutDecorators.Dock = DockStyle.Fill;
            this.layoutDecorators.Location = new Point(0, 422);
            this.layoutDecorators.Margin = new Padding(0);
            this.layoutDecorators.Name = "layoutDecorators";
            this.layoutDecorators.RowCount = 1;
            this.layoutDecorators.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.layoutDecorators.Size = new Size(622, 244);
            this.layoutDecorators.TabIndex = 2;
            // 
            // groupEnglish
            // 
            this.groupEnglish.Controls.Add(this.lblCertificateTitle);
            this.groupEnglish.Controls.Add(this.txtExaminationTitle);
            this.groupEnglish.Controls.Add(this.lblCertificateYear);
            this.groupEnglish.Controls.Add(this.numCertificateYear);
            this.groupEnglish.Controls.Add(this.btnAddEnglish);
            this.groupEnglish.Dock = DockStyle.Fill;
            this.groupEnglish.Enabled = false;
            this.groupEnglish.Location = new Point(0, 0);
            this.groupEnglish.Margin = new Padding(0, 0, 5, 0);
            this.groupEnglish.Name = "groupEnglish";
            this.groupEnglish.Size = new Size(306, 244);
            this.groupEnglish.TabIndex = 0;
            this.groupEnglish.TabStop = false;
            this.groupEnglish.Text = "Английский язык — Intermediate";
            // 
            // lblCertificateTitle
            // 
            this.lblCertificateTitle.AutoSize = true;
            this.lblCertificateTitle.Location = new Point(12, 28);
            this.lblCertificateTitle.Name = "lblCertificateTitle";
            this.lblCertificateTitle.Size = new Size(184, 17);
            this.lblCertificateTitle.TabIndex = 0;
            this.lblCertificateTitle.Text = "Наименование сертификата";
            // 
            // txtExaminationTitle
            // 
            this.txtExaminationTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left |
                                              AnchorStyles.Right;
            this.txtExaminationTitle.Location = new Point(12, 48);
            this.txtExaminationTitle.MaxLength = 150;
            this.txtExaminationTitle.Name = "txtExaminationTitle";
            this.txtExaminationTitle.Size = new Size(276, 25);
            this.txtExaminationTitle.TabIndex = 1;
            // 
            // lblCertificateYear
            // 
            this.lblCertificateYear.AutoSize = true;
            this.lblCertificateYear.Location = new Point(12, 82);
            this.lblCertificateYear.Name = "lblCertificateYear";
            this.lblCertificateYear.Size = new Size(165, 17);
            this.lblCertificateYear.TabIndex = 2;
            this.lblCertificateYear.Text = "Год выдачи сертификата";
            // 
            // numCertificateYear
            // 
            this.numCertificateYear.Location = new Point(12, 102);
            this.numCertificateYear.Name = "numCertificateYear";
            this.numCertificateYear.Size = new Size(90, 25);
            this.numCertificateYear.TabIndex = 3;
            // 
            // btnAddEnglish
            // 
            this.btnAddEnglish.Anchor = AnchorStyles.Bottom | AnchorStyles.Left |
                                        AnchorStyles.Right;
            this.btnAddEnglish.Location = new Point(12, 196);
            this.btnAddEnglish.Name = "btnAddEnglish";
            this.btnAddEnglish.Size = new Size(276, 30);
            this.btnAddEnglish.TabIndex = 4;
            this.btnAddEnglish.Text = "Добавить сертификат";
            this.btnAddEnglish.UseVisualStyleBackColor = true;
            this.btnAddEnglish.Click += new System.EventHandler(this.btnAddEnglish_Click);
            // 
            // groupAcademicDegree
            // 
            this.groupAcademicDegree.Controls.Add(this.lblScienceArea);
            this.groupAcademicDegree.Controls.Add(this.txtScienceArea);
            this.groupAcademicDegree.Controls.Add(this.lblDissertationTitle);
            this.groupAcademicDegree.Controls.Add(this.txtDissertationTitle);
            this.groupAcademicDegree.Controls.Add(this.lblDefenseYear);
            this.groupAcademicDegree.Controls.Add(this.numDefenseYear);
            this.groupAcademicDegree.Controls.Add(this.btnAddAcademicDegree);
            this.groupAcademicDegree.Dock = DockStyle.Fill;
            this.groupAcademicDegree.Enabled = false;
            this.groupAcademicDegree.Location = new Point(316, 0);
            this.groupAcademicDegree.Margin = new Padding(5, 0, 0, 0);
            this.groupAcademicDegree.Name = "groupAcademicDegree";
            this.groupAcademicDegree.Size = new Size(306, 244);
            this.groupAcademicDegree.TabIndex = 1;
            this.groupAcademicDegree.TabStop = false;
            this.groupAcademicDegree.Text = "Учёная степень";
            // 
            // lblScienceArea
            // 
            this.lblScienceArea.AutoSize = true;
            this.lblScienceArea.Location = new Point(12, 28);
            this.lblScienceArea.Name = "lblScienceArea";
            this.lblScienceArea.Size = new Size(92, 17);
            this.lblScienceArea.TabIndex = 0;
            this.lblScienceArea.Text = "Область наук";
            // 
            // txtScienceArea
            // 
            this.txtScienceArea.Anchor = AnchorStyles.Top | AnchorStyles.Left |
                                        AnchorStyles.Right;
            this.txtScienceArea.Location = new Point(12, 48);
            this.txtScienceArea.MaxLength = 150;
            this.txtScienceArea.Name = "txtScienceArea";
            this.txtScienceArea.Size = new Size(276, 25);
            this.txtScienceArea.TabIndex = 1;
            // 
            // lblDissertationTitle
            // 
            this.lblDissertationTitle.AutoSize = true;
            this.lblDissertationTitle.Location = new Point(12, 79);
            this.lblDissertationTitle.Name = "lblDissertationTitle";
            this.lblDissertationTitle.Size = new Size(203, 17);
            this.lblDissertationTitle.TabIndex = 2;
            this.lblDissertationTitle.Text = "Тема диссертационной работы";
            // 
            // txtDissertationTitle
            // 
            this.txtDissertationTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left |
                                              AnchorStyles.Right;
            this.txtDissertationTitle.Location = new Point(12, 99);
            this.txtDissertationTitle.MaxLength = 250;
            this.txtDissertationTitle.Name = "txtDissertationTitle";
            this.txtDissertationTitle.Size = new Size(276, 25);
            this.txtDissertationTitle.TabIndex = 3;
            // 
            // lblDefenseYear
            // 
            this.lblDefenseYear.AutoSize = true;
            this.lblDefenseYear.Location = new Point(12, 130);
            this.lblDefenseYear.Name = "lblDefenseYear";
            this.lblDefenseYear.Size = new Size(82, 17);
            this.lblDefenseYear.TabIndex = 4;
            this.lblDefenseYear.Text = "Год защиты";
            // 
            // numDefenseYear
            // 
            this.numDefenseYear.Location = new Point(12, 150);
            this.numDefenseYear.Name = "numDefenseYear";
            this.numDefenseYear.Size = new Size(90, 25);
            this.numDefenseYear.TabIndex = 5;
            // 
            // btnAddAcademicDegree
            // 
            this.btnAddAcademicDegree.Anchor = AnchorStyles.Bottom | AnchorStyles.Left |
                                               AnchorStyles.Right;
            this.btnAddAcademicDegree.Location = new Point(12, 196);
            this.btnAddAcademicDegree.Name = "btnAddAcademicDegree";
            this.btnAddAcademicDegree.Size = new Size(276, 30);
            this.btnAddAcademicDegree.TabIndex = 6;
            this.btnAddAcademicDegree.Text = "Добавить учёную степень";
            this.btnAddAcademicDegree.UseVisualStyleBackColor = true;
            this.btnAddAcademicDegree.Click +=
                new System.EventHandler(this.btnAddAcademicDegree_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Dock = DockStyle.Fill;
            this.lblStatus.Location = new Point(15, 678);
            this.lblStatus.Margin = new Padding(3, 0, 3, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(1030, 30);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Добавьте сотрудника.";
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1060, 720);
            this.Controls.Add(this.layoutRoot);
            this.Font = new Font("Segoe UI", 9.75F);
            this.MinimumSize = new Size(980, 700);
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Сотрудники";
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBaseSalary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCertificateYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDefenseYear)).EndInit();
            this.layoutRoot.ResumeLayout(false);
            this.layoutLeft.ResumeLayout(false);
            this.groupAdd.ResumeLayout(false);
            this.groupAdd.PerformLayout();
            this.groupEmployees.ResumeLayout(false);
            this.layoutRight.ResumeLayout(false);
            this.groupSelected.ResumeLayout(false);
            this.groupSelected.PerformLayout();
            this.groupResult.ResumeLayout(false);
            this.layoutDecorators.ResumeLayout(false);
            this.groupEnglish.ResumeLayout(false);
            this.groupEnglish.PerformLayout();
            this.groupAcademicDegree.ResumeLayout(false);
            this.groupAcademicDegree.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layoutRoot;
        private TableLayoutPanel layoutLeft;
        private GroupBox groupAdd;
        private Label lblName;
        private TextBox txtName;
        private Label lblPosition;
        private ComboBox cmbPosition;
        private Label lblBaseSalaryCaption;
        private NumericUpDown numBaseSalary;
        private Button btnAddEmployee;
        private GroupBox groupEmployees;
        private DataGridView dgvEmployees;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPosition;
        private DataGridViewTextBoxColumn colSalary;
        private TableLayoutPanel layoutRight;
        private GroupBox groupSelected;
        private Label lblSelectedName;
        private Label lblSelectedRole;
        private Label lblBaseSalary;
        private Label lblBankCaption;
        private ComboBox cmbBank;
        private GroupBox groupResult;
        private TextBox txtInfo;
        private Label lblPayout;
        private TableLayoutPanel layoutDecorators;
        private GroupBox groupEnglish;
        private Label lblCertificateTitle;
        private TextBox txtExaminationTitle;
        private Label lblCertificateYear;
        private NumericUpDown numCertificateYear;
        private Button btnAddEnglish;
        private GroupBox groupAcademicDegree;
        private Label lblScienceArea;
        private TextBox txtScienceArea;
        private Label lblDissertationTitle;
        private TextBox txtDissertationTitle;
        private Label lblDefenseYear;
        private NumericUpDown numDefenseYear;
        private Button btnAddAcademicDegree;
        private Label lblStatus;
    }
}
