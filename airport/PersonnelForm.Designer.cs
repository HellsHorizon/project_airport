using System.Diagnostics.Metrics;
using System.Xml.Linq;

namespace airport
{
    partial class PersonnelForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvPersonnel;
        private System.Windows.Forms.BindingSource bsPersonnel;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label lblAirport, lblINN, lblFullName, lblJob, lblCrew, lblService;
        private System.Windows.Forms.ComboBox cmbAirportCode, cmbJobCode, cmbCrewCode, cmbServiceCode;
        private System.Windows.Forms.TextBox txtINN, txtFullName;
        private System.Windows.Forms.Button btnAdd, btnDelete;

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
            dgvPersonnel = new System.Windows.Forms.DataGridView();
            bsPersonnel = new System.Windows.Forms.BindingSource(components);

            inn = new DataGridViewTextBoxColumn();
            full_name = new DataGridViewTextBoxColumn();
            airport_name = new DataGridViewTextBoxColumn();
            job_name = new DataGridViewTextBoxColumn();
            crew_name = new DataGridViewTextBoxColumn();
            service_name = new DataGridViewTextBoxColumn();
            airport_code = new DataGridViewTextBoxColumn();

            topPanel = new System.Windows.Forms.Panel();
            lblAirport = new System.Windows.Forms.Label();
            cmbAirportCode = new System.Windows.Forms.ComboBox();
            lblINN = new System.Windows.Forms.Label();
            txtINN = new System.Windows.Forms.TextBox();
            lblFullName = new System.Windows.Forms.Label();
            txtFullName = new System.Windows.Forms.TextBox();
            lblJob = new System.Windows.Forms.Label();
            cmbJobCode = new System.Windows.Forms.ComboBox();
            lblCrew = new System.Windows.Forms.Label();
            cmbCrewCode = new System.Windows.Forms.ComboBox();
            lblService = new System.Windows.Forms.Label();
            cmbServiceCode = new System.Windows.Forms.ComboBox();
            btnAdd = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(dgvPersonnel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(bsPersonnel)).BeginInit();
            topPanel.SuspendLayout();
            SuspendLayout();

            // dgvPersonnel
            dgvPersonnel.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvPersonnel.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvPersonnel.Columns.AddRange(new DataGridViewColumn[] { inn, full_name, airport_name, job_name, crew_name, service_name, airport_code });
            dgvPersonnel.ReadOnly = true;
            dgvPersonnel.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvPersonnel.AutoGenerateColumns = false;

            // topPanel
            topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            topPanel.Height = 140;
            topPanel.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblAirport, cmbAirportCode, lblINN, txtINN, lblFullName, txtFullName,
                lblJob, cmbJobCode, lblCrew, cmbCrewCode, lblService, cmbServiceCode,
                btnAdd, btnDelete });

            int left = 10; int labelW = 60; int controlW = 150; int rowH = 28;
            int y = 12;
            lblAirport.Text = "Аэропорт:";
            lblAirport.SetBounds(left, y, labelW, rowH);
            cmbAirportCode.SetBounds(left + labelW + 5, y, controlW, rowH);
            lblINN.Text = "ИНН:";
            lblINN.SetBounds(left + labelW + controlW + 20, y, labelW, rowH);
            txtINN.SetBounds(left + 2 * labelW + controlW + 25, y, controlW, rowH);
            y += 32;
            lblFullName.Text = "Полное имя:";
            lblFullName.SetBounds(left, y, labelW, rowH);
            txtFullName.SetBounds(left + labelW + 5, y, controlW + 80, rowH);
            y += 32;
            lblJob.Text = "Должность:";
            lblJob.SetBounds(left, y, labelW, rowH);
            cmbJobCode.SetBounds(left + labelW + 5, y, controlW, rowH);
            lblCrew.Text = "Экипаж:";
            lblCrew.SetBounds(left + labelW + controlW + 20, y, labelW, rowH);
            cmbCrewCode.SetBounds(left + 2 * labelW + controlW + 25, y, controlW, rowH);
            y += 32;
            lblService.Text = "Услуга:";
            lblService.SetBounds(left, y, labelW, rowH);
            cmbServiceCode.SetBounds(left + labelW + 5, y, controlW, rowH);
            
            btnAdd.Text = "Добавить";
            btnAdd.SetBounds(left + labelW + controlW + 20, y, 70, 28);
            btnAdd.Click += btnAdd_Click;                                                                                                                                               

            btnDelete.Text = "Удалить";
            btnDelete.SetBounds(left + labelW + controlW + 100, y, 70, 28);
            btnDelete.Click += btnDelete_Click;

            Controls.Add(dgvPersonnel);
            Controls.Add(topPanel);
            ClientSize = new System.Drawing.Size(900, 550);
            Text = "Управление персоналом";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            inn.DataPropertyName = "inn";
            inn.HeaderText = "ИНН";
            inn.Name = "inn";
            inn.ReadOnly = true;

            full_name.DataPropertyName = "full_name";
            full_name.HeaderText = "Полное имя";
            full_name.Name = "full_name";
            full_name.ReadOnly = true;

            airport_name.DataPropertyName = "airport_name";
            airport_name.HeaderText = "Название аэропорта";
            airport_name.Name = "airport_name";
            airport_name.ReadOnly = true;

            job_name.DataPropertyName = "job_name";
            job_name.HeaderText = "Должность";
            job_name.Name = "job_name";
            job_name.ReadOnly = true;

            crew_name.DataPropertyName = "crew_name";
            crew_name.HeaderText = "Состав экипажа";
            crew_name.Name = "crew_name";
            crew_name.ReadOnly = true;

            service_name.DataPropertyName = "service_name";
            service_name.HeaderText = "Сервис";
            service_name.Name = "service_name";
            service_name.ReadOnly = true;

            airport_code.DataPropertyName = "airport_code";
            airport_code.HeaderText = "Код аэропорта";
            airport_code.Name = "airport_code";
            airport_code.ReadOnly = true;
            airport_code.Visible = false;


            ((System.ComponentModel.ISupportInitialize)(dgvPersonnel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(bsPersonnel)).EndInit();
            topPanel.ResumeLayout(false);
            topPanel.PerformLayout();
            ResumeLayout(false);
        }
        #endregion

        private DataGridViewTextBoxColumn inn;
        private DataGridViewTextBoxColumn airport_code;
        private DataGridViewTextBoxColumn full_name;
        private DataGridViewTextBoxColumn airport_name;
        private DataGridViewTextBoxColumn job_name;
        private DataGridViewTextBoxColumn crew_name;
        private DataGridViewTextBoxColumn service_name;
    }
}