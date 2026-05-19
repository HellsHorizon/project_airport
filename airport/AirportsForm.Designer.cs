namespace airport
{
    partial class AirportsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvAirports;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.BindingSource bsAirports;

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
            components = new System.ComponentModel.Container();
            dgvAirports = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            bsAirports = new BindingSource(components);
            panel = new FlowLayoutPanel();
            airport_code = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            inn = new DataGridViewTextBoxColumn();
            address = new DataGridViewTextBoxColumn();
            city = new DataGridViewTextBoxColumn();
            country = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvAirports).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bsAirports).BeginInit();
            panel.SuspendLayout();
            SuspendLayout();
            // 
            // dgvAirports
            // 
            dgvAirports.AllowUserToAddRows = false;
            dgvAirports.AllowUserToDeleteRows = false;
            dgvAirports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAirports.Columns.AddRange(new DataGridViewColumn[] { airport_code, name, inn, address, city, country });
            dgvAirports.Dock = DockStyle.Fill;
            dgvAirports.Location = new Point(0, 0);
            dgvAirports.MultiSelect = false;
            dgvAirports.Name = "dgvAirports";
            dgvAirports.ReadOnly = true;
            dgvAirports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAirports.Size = new Size(800, 416);
            dgvAirports.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(3, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 25);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Добавить";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(119, 3);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 25);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Редактировать";
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(235, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 25);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Удалить";
            btnDelete.Click += btnDelete_Click;
            // 
            // panel
            // 
            panel.Controls.Add(btnAdd);
            panel.Controls.Add(btnEdit);
            panel.Controls.Add(btnDelete);
            panel.Dock = DockStyle.Bottom;
            panel.Location = new Point(0, 416);
            panel.Name = "panel";
            panel.Size = new Size(800, 34);
            panel.TabIndex = 1;
            // 
            // airport_code
            // 
            airport_code.DataPropertyName = "airport_code";
            airport_code.HeaderText = "Код";
            airport_code.Name = "airport_code";
            airport_code.ReadOnly = true;
            // 
            // name
            // 
            name.DataPropertyName = "name";
            name.HeaderText = "Наименование";
            name.Name = "name";
            name.ReadOnly = true;
            // 
            // inn
            // 
            inn.DataPropertyName = "inn";
            inn.HeaderText = "ИНН";
            inn.Name = "inn";
            inn.ReadOnly = true;
            // 
            // address
            // 
            address.DataPropertyName = "address";
            address.HeaderText = "Адрес";
            address.Name = "address";
            address.ReadOnly = true;
            // 
            // city
            // 
            city.DataPropertyName = "city";
            city.HeaderText = "Город";
            city.Name = "city";
            city.ReadOnly = true;
            // 
            // country
            // 
            country.DataPropertyName = "country";
            country.HeaderText = "Страна";
            country.Name = "country";
            country.ReadOnly = true;
            // 
            // AirportsForm
            // 
            ClientSize = new Size(800, 450);
            Controls.Add(dgvAirports);
            Controls.Add(panel);
            Name = "AirportsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Аэропорты";

            ((System.ComponentModel.ISupportInitialize)dgvAirports).EndInit();
            ((System.ComponentModel.ISupportInitialize)bsAirports).EndInit();
            panel.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private FlowLayoutPanel panel;
        private DataGridViewTextBoxColumn airport_code;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn inn;
        private DataGridViewTextBoxColumn address;
        private DataGridViewTextBoxColumn city;
        private DataGridViewTextBoxColumn country;
    }
}