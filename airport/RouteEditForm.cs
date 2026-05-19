using System;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using airport.Data;
using airport.models;

namespace airport
{
    public class RouteEditForm : Form
    {
        private Route _route;
        private TextBox txtCode;
        private ComboBox cmbStart, cmbEnd, cmbHomeAirport, cmbAircraft;
        private NumericUpDown numFlightHours;
        private DateTimePicker dtpDeparture;
        private Button btnSave;

        public RouteEditForm(Route route)
        {
            _route = route;
            InitializeComponents();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    var airports = db.Query<Airport>("SELECT airport_code, name FROM airports").ToList();
                    cmbStart.DataSource = airports.ToList();
                    cmbStart.DisplayMember = "name";
                    cmbStart.ValueMember = "airport_code";
                    cmbEnd.DataSource = airports.ToList();
                    cmbEnd.DisplayMember = "name";
                    cmbEnd.ValueMember = "airport_code";
                    cmbHomeAirport.DataSource = airports.ToList();
                    cmbHomeAirport.DisplayMember = "name";
                    cmbHomeAirport.ValueMember = "airport_code";

                    var aircraft = db.Query<Aircraft>("SELECT aircraft_code, model FROM aircraft").ToList();
                    cmbAircraft.DataSource = aircraft;
                    cmbAircraft.DisplayMember = "model";
                    cmbAircraft.ValueMember = "aircraft_code";

                    txtCode.Text = _route.route_code.ToString();
                    cmbStart.SelectedValue = _route.start_airport_code;
                    cmbEnd.SelectedValue = _route.end_airport_code;
                    numFlightHours.Value = _route.flight_hours;
                    cmbHomeAirport.SelectedValue = _route.home_airport_code;
                    cmbAircraft.SelectedValue = _route.aircraft_code;
                    dtpDeparture.Value = _route.departure_time;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }

        private void InitializeComponents()
        {
            this.Text = "Редактировать маршрут";
            this.Size = new System.Drawing.Size(500, 280);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7, Padding = new Padding(10) };
            txtCode = new TextBox();
            txtCode.ReadOnly = true;
            cmbStart = new ComboBox();
            cmbStart.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEnd = new ComboBox();
            cmbEnd.DropDownStyle = ComboBoxStyle.DropDownList;
            numFlightHours = new NumericUpDown { DecimalPlaces = 1, Increment = 0.5M, Minimum = 0.5M, Maximum = 24 };
            cmbHomeAirport = new ComboBox();
            cmbHomeAirport.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAircraft = new ComboBox();
            cmbAircraft.DropDownStyle = ComboBoxStyle.DropDownList;
            dtpDeparture = new DateTimePicker();

            table.Controls.Add(new Label { Text = "Код маршрута:" }, 0, 0);
            table.Controls.Add(txtCode, 1, 0);
            table.Controls.Add(new Label { Text = "Стартовый аэропорт:" }, 0, 1);
            table.Controls.Add(cmbStart, 1, 1);
            table.Controls.Add(new Label { Text = "Конечный аэропорт:" }, 0, 2);
            table.Controls.Add(cmbEnd, 1, 2);
            table.Controls.Add(new Label { Text = "Часы полета:" }, 0, 3);
            table.Controls.Add(numFlightHours, 1, 3);
            table.Controls.Add(new Label { Text = "Базовый аэропорт:" }, 0, 4);
            table.Controls.Add(cmbHomeAirport, 1, 4);
            table.Controls.Add(new Label { Text = "Самолет:" }, 0, 5);
            table.Controls.Add(cmbAircraft, 1, 5);
            table.Controls.Add(new Label { Text = "Отправка:" }, 0, 6);
            table.Controls.Add(dtpDeparture, 1, 6);

            btnSave = new Button { Text = "Сохранить", Dock = DockStyle.Bottom, Height = 35 };
            btnSave.Click += (s, e) => { SaveRoute(); DialogResult = DialogResult.OK; Close(); };
            this.Controls.Add(table);
            this.Controls.Add(btnSave);
        }

        private void SaveRoute()
        {
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    db.Execute(@"UPDATE routes SET start_airport_code = @start, end_airport_code = @end, flight_hours = @hours, home_airport_code = @home, aircraft_code = @ac, departure_time = @dt WHERE route_code = @code",
                        new
                        {
                            start = cmbStart.SelectedValue.ToString(),
                            end = cmbEnd.SelectedValue.ToString(),
                            hours = numFlightHours.Value,
                            home = cmbHomeAirport.SelectedValue.ToString(),
                            ac = cmbAircraft.SelectedValue.ToString(),
                            dt = dtpDeparture.Value,
                            code = _route.route_code
                        });
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }
    }
}
