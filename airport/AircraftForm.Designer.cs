using System.Diagnostics.Metrics;
using System.Xml.Linq;

namespace airport
{
    partial class AircraftForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvAircraft;
        private System.Windows.Forms.BindingSource bsAircraft;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label lblAirport;
        private System.Windows.Forms.ComboBox cmbAirportCode;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtAircraftCode;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.NumericUpDown numCapacity;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnCancel;
        private DataGridViewTextBoxColumn airport_code;
        private DataGridViewTextBoxColumn aircraft_code;
        private DataGridViewTextBoxColumn model;
        private DataGridViewTextBoxColumn capacity;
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
            dgvAircraft = new DataGridView();
            airport_code = new DataGridViewTextBoxColumn();
            aircraft_code = new DataGridViewTextBoxColumn();
            model = new DataGridViewTextBoxColumn();
            capacity = new DataGridViewTextBoxColumn();
            bsAircraft = new BindingSource(components);
            topPanel = new Panel();
            lblAirport = new Label();
            cmbAirportCode = new ComboBox();
            lblCode = new Label();
            txtAircraftCode = new TextBox();
            lblModel = new Label();
            txtModel = new TextBox();
            lblCapacity = new Label();
            numCapacity = new NumericUpDown();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAircraft).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bsAircraft).BeginInit();
            topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
            SuspendLayout();
            // 
            // dgvAircraft
            // 
            dgvAircraft.AllowUserToAddRows = false;
            dgvAircraft.AllowUserToDeleteRows = false;
            dgvAircraft.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAircraft.Columns.AddRange(new DataGridViewColumn[] { airport_code, aircraft_code, model, capacity });
            dgvAircraft.Dock = DockStyle.Fill;
            dgvAircraft.Location = new Point(0, 120);
            dgvAircraft.Name = "dgvAircraft";
            dgvAircraft.ReadOnly = true;
            dgvAircraft.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAircraft.Size = new Size(900, 380);
            dgvAircraft.TabIndex = 0;
            // 
            // airport_code
            // 
            airport_code.DataPropertyName = "airport_code";
            airport_code.HeaderText = "Код аэропорта";
            airport_code.Name = "airport_code";
            airport_code.ReadOnly = true;
            // 
            // aircraft_code
            // 
            aircraft_code.DataPropertyName = "aircraft_code";
            aircraft_code.HeaderText = "Код самолета";
            aircraft_code.Name = "aircraft_code";
            aircraft_code.ReadOnly = true;
            // 
            // model
            // 
            model.DataPropertyName = "model";
            model.HeaderText = "Модель";
            model.Name = "model";
            model.ReadOnly = true;
            // 
            // capacity
            // 
            capacity.DataPropertyName = "capacity";
            capacity.HeaderText = "Вместимость";
            capacity.Name = "capacity";
            capacity.ReadOnly = true;
            // 
            // topPanel
            // 
            topPanel.Controls.Add(lblAirport);
            topPanel.Controls.Add(cmbAirportCode);
            topPanel.Controls.Add(lblCode);
            topPanel.Controls.Add(txtAircraftCode);
            topPanel.Controls.Add(lblModel);
            topPanel.Controls.Add(txtModel);
            topPanel.Controls.Add(lblCapacity);
            topPanel.Controls.Add(numCapacity);
            topPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(btnEdit);
            topPanel.Controls.Add(btnDelete);
            topPanel.Controls.Add(btnUpdate);
            topPanel.Controls.Add(btnCancel);
            topPanel.Dock = DockStyle.Top;
            topPanel.Location = new Point(0, 0);
            topPanel.Name = "topPanel";
            topPanel.Size = new Size(900, 120);
            topPanel.TabIndex = 1;
            // 
            // lblAirport
            // 
            lblAirport.Location = new Point(10, 15);
            lblAirport.Name = "lblAirport";
            lblAirport.Size = new Size(100, 23);
            lblAirport.TabIndex = 0;
            lblAirport.Text = "Аэропорт:";
            // 
            // cmbAirportCode
            // 
            cmbAirportCode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAirportCode.Location = new Point(120, 12);
            cmbAirportCode.Name = "cmbAirportCode";
            cmbAirportCode.Size = new Size(150, 23);
            cmbAirportCode.TabIndex = 1;
            // 
            // lblCode
            // 
            lblCode.Location = new Point(10, 45);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(100, 23);
            lblCode.TabIndex = 2;
            lblCode.Text = "Код аэропорта:";
            // 
            // txtAircraftCode
            // 
            txtAircraftCode.Location = new Point(120, 42);
            txtAircraftCode.Name = "txtAircraftCode";
            txtAircraftCode.Size = new Size(150, 23);
            txtAircraftCode.TabIndex = 3;
            // 
            // lblModel
            // 
            lblModel.Location = new Point(300, 15);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(52, 23);
            lblModel.TabIndex = 4;
            lblModel.Text = "Модель:";
            // 
            // txtModel
            // 
            txtModel.Location = new Point(395, 12);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(150, 23);
            txtModel.TabIndex = 5;
            // 
            // lblCapacity
            // 
            lblCapacity.Location = new Point(300, 45);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(95, 23);
            lblCapacity.TabIndex = 6;
            lblCapacity.Text = "Вместимость:";
            // 
            // numCapacity
            // 
            numCapacity.Location = new Point(395, 43);
            numCapacity.Maximum = new decimal(new int[] { 800, 0, 0, 0 });
            numCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCapacity.Name = "numCapacity";
            numCapacity.Size = new Size(120, 23);
            numCapacity.TabIndex = 7;
            numCapacity.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(10, 80);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Добавить";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(91, 80);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(106, 23);
            btnEdit.TabIndex = 9;
            btnEdit.Text = "Редактировать";
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(203, 80);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Удалить";
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(284, 80);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Обновить";
            btnUpdate.Visible = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(365, 80);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Отменить";
            btnCancel.Visible = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AircraftForm
            // 
            ClientSize = new Size(900, 500);
            Controls.Add(dgvAircraft);
            Controls.Add(topPanel);
            Name = "AircraftForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Управление самолетами\r\n";
            ((System.ComponentModel.ISupportInitialize)dgvAircraft).EndInit();
            ((System.ComponentModel.ISupportInitialize)bsAircraft).EndInit();
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}