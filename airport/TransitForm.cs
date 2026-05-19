using airport.Data;
using airport.models;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace airport
{
    public class TransitForm : Form
    {
        private int _routeCode;
        private DataGridView dgv;
        private BindingSource bsTransit;
        private List<Airport> airports;

        public TransitForm(int routeCode)
        {
            _routeCode = routeCode;
            InitializeComponent();
            LoadTransit();
        }

        private void LoadAirports()
        {
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    airports = db.Query<Airport>("SELECT airport_code, name FROM airports ORDER BY name").ToList();
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }

        private void LoadTransit()
        {
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    var list = db.Query<TransitStop>("SELECT * FROM transit_routes WHERE route_code = @rc ORDER BY stop_number", new { rc = _routeCode }).ToList();
                    bsTransit.DataSource = list;
                    dgv.DataSource = bsTransit;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }

        private void InitializeComponent()
        {
            this.Text = $"Остановки транспорта на маршруте {_routeCode}";
            this.Size = new System.Drawing.Size(800, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            dgv = new DataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false, AllowUserToAddRows = true };
            bsTransit = new BindingSource();
            LoadAirports();

            // Columns
            var colStopNum = new DataGridViewTextBoxColumn { DataPropertyName = "stop_number", HeaderText = "Остановка #", ReadOnly = true };
            var colAirport = new DataGridViewComboBoxColumn
            {
                DataPropertyName = "stop_airport_code",
                HeaderText = "Аэропорт",
                DataSource = airports,
                DisplayMember = "name",
                ValueMember = "airport_code",
                FlatStyle = FlatStyle.Flat
            };
            var colArrival = new DataGridViewTextBoxColumn { DataPropertyName = "arrival_time", HeaderText = "Время прибытия" };
            var colDeparture = new DataGridViewTextBoxColumn { DataPropertyName = "departure_time", HeaderText = "Время отправления" };
            
            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgv.Columns.AddRange(new DataGridViewColumn[] { colStopNum, colAirport, colArrival, colDeparture });

            var btnSave = new Button { Text = "Сохранить изменения", Dock = DockStyle.Bottom, Width = 90, Height = 35 };
            btnSave.Click += (s, e) => SaveTransit();

            var btnRefresh = new Button { Text = "Обновить", Dock = DockStyle.Bottom, Width = 90, Height = 35 };
            btnRefresh.Click += (s, e) => LoadTransit();

            var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40 };
            panel.Controls.AddRange(new Control[] { btnSave, btnRefresh });

            this.Controls.Add(dgv);
            this.Controls.Add(panel);
        }

        private void SaveTransit()
        {
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    db.Execute("DELETE FROM transit_routes WHERE route_code = @rc", new { rc = _routeCode });

                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow) continue;
                        if (row.Cells["stop_airport_code"].Value == null) continue;

                        var stop = new TransitStop
                        {
                            route_code = _routeCode,
                            stop_number = row.Cells["stop_number"].Value != null ? Convert.ToInt32(row.Cells["stop_number"].Value) : row.Index + 1,
                            stop_airport_code = row.Cells["stop_airport_code"].Value.ToString(),
                            arrival_time = Convert.ToDateTime(row.Cells["arrival_time"].Value),
                            departure_time = Convert.ToDateTime(row.Cells["departure_time"].Value)
                        };
                        db.Execute(@"INSERT INTO transit_routes (route_code, stop_number, stop_airport_code, arrival_time, departure_time) 
                                     VALUES (@route_code, @stop_number, @stop_airport_code, @arrival_time, @departure_time)", stop);
                    }
                }
                LoadTransit();
                MessageBox.Show("Транзитные остановки сохранены", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }
    }
}
