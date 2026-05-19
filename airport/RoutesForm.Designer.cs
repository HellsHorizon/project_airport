using System.Diagnostics.Metrics;
using System.Xml.Linq;

namespace airport
{
    partial class RoutesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvRoutes;
        private System.Windows.Forms.BindingSource bsRoutes;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Label lblStart, lblEnd, lblHours, lblHome, lblAircraft, lblDeparture;
        private System.Windows.Forms.ComboBox cmbStart, cmbEnd, cmbHomeAirport, cmbAircraft;
        private System.Windows.Forms.NumericUpDown numFlightHours;
        private System.Windows.Forms.DateTimePicker dtpDeparture;
        private System.Windows.Forms.Button btnAdd, btnEdit, btnDelete, btnTransit;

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
            dgvRoutes = new System.Windows.Forms.DataGridView();
            bsRoutes = new System.Windows.Forms.BindingSource(components);

            aircraft_code = new DataGridViewTextBoxColumn();
            departure_time = new DataGridViewTextBoxColumn();
            end_airport_code = new DataGridViewTextBoxColumn();
            flight_hours = new DataGridViewTextBoxColumn();
            home_airport_code = new DataGridViewTextBoxColumn();
            route_code = new DataGridViewTextBoxColumn();
            start_airport_code = new DataGridViewTextBoxColumn();
            total_stops = new DataGridViewTextBoxColumn();

            topPanel = new System.Windows.Forms.Panel();

            lblStart = new System.Windows.Forms.Label();
            cmbStart = new System.Windows.Forms.ComboBox();
            lblEnd = new System.Windows.Forms.Label();
            cmbEnd = new System.Windows.Forms.ComboBox();
            lblHours = new System.Windows.Forms.Label();
            numFlightHours = new System.Windows.Forms.NumericUpDown();
            lblHome = new System.Windows.Forms.Label();
            cmbHomeAirport = new System.Windows.Forms.ComboBox();
            lblAircraft = new System.Windows.Forms.Label();
            cmbAircraft = new System.Windows.Forms.ComboBox();
            lblDeparture = new System.Windows.Forms.Label();
            dtpDeparture = new System.Windows.Forms.DateTimePicker();
            btnAdd = new System.Windows.Forms.Button();
            btnEdit = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnTransit = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(dgvRoutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(bsRoutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(numFlightHours)).BeginInit();
            topPanel.SuspendLayout();
            SuspendLayout();

            dgvRoutes.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvRoutes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            dgvRoutes.Columns.AddRange(new DataGridViewColumn[] { aircraft_code, departure_time, end_airport_code, flight_hours, home_airport_code, route_code, start_airport_code, total_stops });
            dgvRoutes.ReadOnly = true;
            dgvRoutes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            topPanel.Height = 120;
            int left = 10; int y = 12; int step = 32;
            lblStart.Text = "Вылет:";
            lblStart.SetBounds(left, y, 50, 25);
            cmbStart.SetBounds(left + 60, y, 120, 25);
            lblEnd.Text = "Прилет:"; lblEnd.SetBounds(left + 200, y, 50, 25);
            cmbEnd.SetBounds(left + 260, y, 120, 25);
            lblHours.Text = "Часы перелета:";
            lblHours.SetBounds(left + 400, y, 60, 25);
            numFlightHours.SetBounds(left + 470, y, 70, 25);
            numFlightHours.DecimalPlaces = 1;
            numFlightHours.Increment = 0.5M;
            y += step;
            lblHome.Text = "Базовый аэропорт:";
            lblHome.SetBounds(left, y, 90, 25);
            cmbHomeAirport.SetBounds(left + 100, y, 120, 25);
            lblAircraft.Text = "Самолет:";
            lblAircraft.SetBounds(left + 240, y, 60, 25);
            cmbAircraft.SetBounds(left + 310, y, 120, 25);
            lblDeparture.Text = "Отправление:";
            lblDeparture.SetBounds(left + 460, y, 70, 25);
            dtpDeparture.SetBounds(left + 535, y, 150, 25);
            y += step;
            btnAdd.Text = "Добавить";
            btnAdd.SetBounds(left, y, 75, 30);
            btnAdd.Click += btnAdd_Click;

            btnEdit.Text = "Редактировать";
            btnEdit.SetBounds(left + 90, y, 100, 30);
            btnEdit.Click += btnEdit_Click;

            btnDelete.Text = "Удалить";
            btnDelete.SetBounds(left + 205, y, 75, 30);
            btnDelete.Click += btnDelete_Click;

            btnTransit.Text = "Транзит";
            btnTransit.SetBounds(left + 295, y, 75, 30);
            btnTransit.Click += btnTransit_Click;

            topPanel.Controls.AddRange(new System.Windows.Forms.Control[] { lblStart, cmbStart, lblEnd, cmbEnd, lblHours, numFlightHours, lblHome, cmbHomeAirport, lblAircraft, cmbAircraft, lblDeparture, dtpDeparture, btnAdd, btnEdit, btnDelete, btnTransit });

            Controls.Add(dgvRoutes);
            Controls.Add(topPanel);
            ClientSize = new System.Drawing.Size(1000, 500);
            Text = "Управление маршрутами";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            aircraft_code.DataPropertyName = "aircraft_code";
            aircraft_code.HeaderText = "Код самолета";
            aircraft_code.Name = "aircraft_code";
            aircraft_code.ReadOnly = true;

            departure_time.DataPropertyName = "departure_time";
            departure_time.HeaderText = "Время отправления";
            departure_time.Name = "departure_time";
            departure_time.ReadOnly = true;

            end_airport_code.DataPropertyName = "end_airport_code";
            end_airport_code.HeaderText = "Код конечного аэропорта";
            end_airport_code.Name = "end_airport_code";
            end_airport_code.ReadOnly = true;

            flight_hours.DataPropertyName = "flight_hours";
            flight_hours.HeaderText = "Часы полета";
            flight_hours.Name = "flight_hours";
            flight_hours.ReadOnly = true;

            home_airport_code.DataPropertyName = "home_airport_code";
            home_airport_code.HeaderText = "Код домашнего аэропорта";
            home_airport_code.Name = "home_airport_code";
            home_airport_code.ReadOnly = true;

            route_code.DataPropertyName = "route_code";
            route_code.HeaderText = "Код маршрута";
            route_code.Name = "route_code";
            route_code.ReadOnly = true;

            start_airport_code.DataPropertyName = "start_airport_code";
            start_airport_code.HeaderText = "Начальный код аэропорта";
            start_airport_code.Name = "start_airport_code";
            start_airport_code.ReadOnly = true;

            total_stops.DataPropertyName = "total_stops";
            total_stops.HeaderText = "Общее количество остановок";
            total_stops.Name = "total_stops";
            total_stops.ReadOnly = true;

            ((System.ComponentModel.ISupportInitialize)(dgvRoutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(bsRoutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(numFlightHours)).EndInit();
            topPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private DataGridViewTextBoxColumn aircraft_code;
        private DataGridViewTextBoxColumn departure_time;
        private DataGridViewTextBoxColumn end_airport_code;
        private DataGridViewTextBoxColumn flight_hours;
        private DataGridViewTextBoxColumn home_airport_code;
        private DataGridViewTextBoxColumn route_code;
        private DataGridViewTextBoxColumn start_airport_code;
        private DataGridViewTextBoxColumn total_stops;
    }
}