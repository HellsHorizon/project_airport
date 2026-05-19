using airport.Data;
using Dapper;
using System;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using static Npgsql.Replication.PgOutput.Messages.RelationMessage;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace AviaApp.Forms
{
    public partial class ReportsForm : Form
    {
        private ComboBox cmbDestination;
        private Button btnShow;
        private DataGridView dgvResult;
        private Label lblStatus;

        public ReportsForm()
        {
            InitializeComponent();
            LoadDestinations();
        }

        private void InitializeComponent()
        {
            this.Text = "Авиационные отчеты";
            this.Size = new System.Drawing.Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            var topPanel = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(10) };

            var lbl = new Label { Text = "Аэропорт назначения:", AutoSize = true, Location = new System.Drawing.Point(10, 15) };
            cmbDestination = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200, Location = new System.Drawing.Point(150, 12) };
            btnShow = new Button { Text = "Показать маршруты", Location = new System.Drawing.Point(370, 10), Width = 100 };
            lblStatus = new Label { Text = "Готовый", AutoSize = true, Location = new System.Drawing.Point(500, 15), ForeColor = System.Drawing.Color.Gray };

            topPanel.Controls.AddRange(new Control[] { lbl, cmbDestination, btnShow, lblStatus });

            DataGridViewTextBoxColumn route_code = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn start_airport = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn flight_hours = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn departure_time = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn total_stops = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn aircraft_model = new DataGridViewTextBoxColumn();

            route_code.DataPropertyName = "route_code";
            route_code.HeaderText = "Код маршрута";
            route_code.Name = "route_code";
            route_code.ReadOnly = true;

            start_airport.DataPropertyName = "start_airport";
            start_airport.HeaderText = "Стартовый аэропорт";
            start_airport.Name = "start_airport";
            start_airport.ReadOnly = true;

            aircraft_model.DataPropertyName = "aircraft_model";
            aircraft_model.HeaderText = "Модель самолета";
            aircraft_model.Name = "aircraft_model";
            aircraft_model.ReadOnly = true;

            departure_time.DataPropertyName = "departure_time";
            departure_time.HeaderText = "Время отправления";
            departure_time.Name = "departure_time";
            departure_time.ReadOnly = true;

            flight_hours.DataPropertyName = "flight_hours";
            flight_hours.HeaderText = "Часы полета";
            flight_hours.Name = "flight_hours";
            flight_hours.ReadOnly = true;

            total_stops.DataPropertyName = "total_stops";
            total_stops.HeaderText = "Общее количество остановок";
            total_stops.Name = "total_stops";
            total_stops.ReadOnly = true;

            dgvResult = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, AutoGenerateColumns = false };
            dgvResult.Columns.AddRange(new DataGridViewColumn[] { route_code, start_airport, aircraft_model, departure_time, flight_hours, total_stops });

            this.Controls.Add(dgvResult);
            this.Controls.Add(topPanel);

            btnShow.Click += BtnShow_Click;
        }

        private void LoadDestinations()
        {
            using (var db = DatabaseHelper.GetConnection())
            {
                var airports = db.Query("SELECT airport_code, name FROM airports_brief ORDER BY name").ToList();
                cmbDestination.DataSource = airports;
                cmbDestination.DisplayMember = "name";
                cmbDestination.ValueMember = "airport_code";
            }
        }

        private void BtnShow_Click(object sender, EventArgs e)
        {
            if (cmbDestination.SelectedValue == null) return;
            string destCode = cmbDestination.SelectedValue.ToString();
            lblStatus.Text = "Загрузка...";
            lblStatus.ForeColor = System.Drawing.Color.Blue;

            using (var db = DatabaseHelper.GetConnection())
            {
                var sql = @"
                    SELECT rd.route_code, 
                           rd.start_airport, 
                           rd.flight_hours, 
                           rd.departure_time, 
                           rd.total_stops,
                           rd.aircraft_model
                    FROM route_details rd
                    WHERE rd.route_code IN(SELECT route_code FROM routes WHERE end_airport_code = @destCode)
                    ORDER BY rd.departure_time";
                var data = db.Query(sql, new { destCode }).ToList();
                dgvResult.DataSource = data;
            }
            lblStatus.Text = $"Найденные {dgvResult.Rows.Count} маршруты";
            lblStatus.ForeColor = System.Drawing.Color.Green;
        }

        public static void ShowClosestFlights()
        {
            var form = new Form { Text = "Ближайшие рейсы (следующие 30)", Size = new System.Drawing.Size(900, 500), StartPosition = FormStartPosition.CenterParent };

            DataGridViewTextBoxColumn route_code = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn start_airport = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn end_airport = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn departure_time = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn flight_hours = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn total_stops = new DataGridViewTextBoxColumn();

            route_code.DataPropertyName = "route_code";
            route_code.HeaderText = "Код маршрута";
            route_code.Name = "route_code";
            route_code.ReadOnly = true;

            start_airport.DataPropertyName = "start_airport";
            start_airport.HeaderText = "Стартовый аэропорт";
            start_airport.Name = "start_airport";
            start_airport.ReadOnly = true;

            end_airport.DataPropertyName = "end_airport";
            end_airport.HeaderText = "Конечный аэропорт";
            end_airport.Name = "end_airport";
            end_airport.ReadOnly = true;

            departure_time.DataPropertyName = "departure_time";
            departure_time.HeaderText = "Время отправления";
            departure_time.Name = "departure_time";
            departure_time.ReadOnly = true;

            flight_hours.DataPropertyName = "flight_hours";
            flight_hours.HeaderText = "Часы полета";
            flight_hours.Name = "flight_hours";
            flight_hours.ReadOnly = true;

            total_stops.DataPropertyName = "total_stops";
            total_stops.HeaderText = "Общее количество остановок";
            total_stops.Name = "total_stops";
            total_stops.ReadOnly = true;

            var dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, AutoGenerateColumns = false };
            dgv.Columns.AddRange(new DataGridViewColumn[] { route_code, start_airport, end_airport, departure_time, flight_hours, total_stops });
            
            using (var db = DatabaseHelper.GetConnection())
            {
                var data = db.Query(@"
                    SELECT route_code, start_airport, end_airport, departure_time, flight_hours, total_stops
                    FROM route_details
                    WHERE departure_time > NOW()
                    ORDER BY departure_time
                    LIMIT 30").ToList();
                dgv.DataSource = data;
            }
            form.Controls.Add(dgv);
            form.ShowDialog();
        }

        public static void ShowRoutesByDestination()
        {
            var form = new ReportsForm();
            form.ShowDialog();
        }

        public static void ShowGroupedRoutes()
        {
            var form = new Form { Text = "Пункты назначения с более чем одним маршрутом", Size = new System.Drawing.Size(600, 400), StartPosition = FormStartPosition.CenterParent };

            DataGridViewTextBoxColumn end_airport_code = new DataGridViewTextBoxColumn();
            DataGridViewTextBoxColumn route_count = new DataGridViewTextBoxColumn();
            
            end_airport_code.DataPropertyName = "end_airport_code";
            end_airport_code.HeaderText = "код конечного аэропорта";
            end_airport_code.Name = "end_airport_code";
            end_airport_code.ReadOnly = true;

            route_count.DataPropertyName = "route_count";
            route_count.HeaderText = "количество маршрутов";
            route_count.Name = "route_count";
            route_count.ReadOnly = true;

            var dgv = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, ReadOnly = true, AutoGenerateColumns = false };
            dgv.Columns.AddRange(new DataGridViewColumn[] { end_airport_code, route_count });


            using (var db = DatabaseHelper.GetConnection())
            {
                var data = db.Query("SELECT end_airport_code, route_count FROM routes_per_destination ORDER BY route_count DESC").ToList();
                dgv.DataSource = data;
            }
            form.Controls.Add(dgv);
            form.ShowDialog();
        }
    }
}