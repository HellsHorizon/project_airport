using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Dapper;
using airport.Data;
using airport.models;

namespace airport
{
    public partial class RoutesForm : Form
    {
        public RoutesForm()
        {
            InitializeComponent();
            LoadRoutes();
            LoadAirportsAndAircraft();
        }
        private void LoadRoutes()
        {
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    var routes = db.Query<Route>("SELECT * FROM routes ORDER BY departure_time").ToList();
                    bsRoutes.DataSource = routes;
                    dgvRoutes.DataSource = bsRoutes;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }

        private void LoadAirportsAndAircraft()
        {
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    var airports = db.Query<Airport>("SELECT airport_code, name FROM airports").ToList();
                    cmbStart.DataSource = airports.ToList(); cmbStart.DisplayMember = "name"; cmbStart.ValueMember = "airport_code";
                    cmbEnd.DataSource = airports.ToList(); cmbEnd.DisplayMember = "name"; cmbEnd.ValueMember = "airport_code";
                    cmbHomeAirport.DataSource = airports.ToList(); cmbHomeAirport.DisplayMember = "name"; cmbHomeAirport.ValueMember = "airport_code";

                    var aircraft = db.Query<Aircraft>("SELECT aircraft_code, model FROM aircraft").ToList();
                    cmbAircraft.DataSource = aircraft; cmbAircraft.DisplayMember = "model"; cmbAircraft.ValueMember = "aircraft_code";
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var route = new Route
            {
                start_airport_code = cmbStart.SelectedValue.ToString(),
                end_airport_code = cmbEnd.SelectedValue.ToString(),
                flight_hours = numFlightHours.Value,
                home_airport_code = cmbHomeAirport.SelectedValue.ToString(),
                aircraft_code = cmbAircraft.SelectedValue.ToString(),
                departure_time = dtpDeparture.Value,
                total_stops = 0
            };
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    var id = db.QuerySingle<int>("INSERT INTO routes (start_airport_code, end_airport_code, flight_hours, home_airport_code, aircraft_code, departure_time, total_stops) VALUES (@start_airport_code, @end_airport_code, @flight_hours, @home_airport_code, @aircraft_code, @departure_time, @total_stops) RETURNING route_code", route);
                    LoadRoutes();
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (bsRoutes.Current == null) return;
            var route = (Route)bsRoutes.Current;
            using (var form = new RouteEditForm(route))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadRoutes();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bsRoutes.Current == null) return;
            var route = (Route)bsRoutes.Current;
            if (MessageBox.Show($"Удалить маршрут #{route.route_code}?", "Подтвердить", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var db = DatabaseHelper.GetConnection())
                    {
                        db.Execute("DELETE FROM routes WHERE route_code = @code", new { code = route.route_code });
                        LoadRoutes();
                    }
                }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
            }
        }

        private void btnTransit_Click(object sender, EventArgs e)
        {
            if (bsRoutes.Current == null) return;
            var route = (Route)bsRoutes.Current;
            new TransitForm(route.route_code).ShowDialog();
            LoadRoutes();
        }
    }
}
