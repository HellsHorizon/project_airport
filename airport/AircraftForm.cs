using airport.Data;
using airport.models;
using Dapper;
using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace airport
{
    public partial class AircraftForm : Form
    {
        public AircraftForm()
        {
            InitializeComponent();
            LoadData();
            LoadAirports();
        }

        private void LoadData()
        {
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    var list = db.Query<Aircraft>("SELECT * FROM aircraft").ToList();
                    bsAircraft.DataSource = list;
                    dgvAircraft.DataSource = bsAircraft;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }

        private void LoadAirports()
        {
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    var airports = db.Query<Airport>("SELECT airport_code, name FROM airports ORDER BY airport_code").ToList();
                    cmbAirportCode.DataSource = airports;
                    cmbAirportCode.DisplayMember = "name";
                    cmbAirportCode.ValueMember = "airport_code";
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAircraftCode.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                cmbAirportCode.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var aircraft = new Aircraft
            {
                airport_code = cmbAirportCode.SelectedValue.ToString(),
                aircraft_code = txtAircraftCode.Text.Trim(),
                model = txtModel.Text.Trim(),
                capacity = (int)numCapacity.Value
            };

            using (var db = DatabaseHelper.GetConnection())
            {
                try
                {
                    db.Execute(@"INSERT INTO aircraft (airport_code, aircraft_code, model, capacity) 
                                 VALUES (@airport_code, @aircraft_code, @model, @capacity)", aircraft);
                    LoadData();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (bsAircraft.Current == null) return;
            var aircraft = (Aircraft)bsAircraft.Current;
            txtAircraftCode.Text = aircraft.aircraft_code;
            txtModel.Text = aircraft.model;
            numCapacity.Value = aircraft.capacity;
            cmbAirportCode.SelectedValue = aircraft.airport_code;

            btnAdd.Visible = false;
            btnUpdate.Visible = true;
            btnCancel.Visible = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (bsAircraft.Current == null) return;
            var old = (Aircraft)bsAircraft.Current;
            var aircraft = new Aircraft
            {
                airport_code = cmbAirportCode.SelectedValue.ToString(),
                aircraft_code = txtAircraftCode.Text,
                model = txtModel.Text.Trim(),
                capacity = (int)numCapacity.Value
            };
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    db.Execute(@"UPDATE aircraft SET model = @model, capacity = @capacity, airport_code = @airport_code, aircraft_code = @aircraft_code 
                                 WHERE aircraft_code = @oldAircraft_code AND airport_code = @oldAirport_code", new
                    {
                        model = aircraft.model,
                        capacity = aircraft.capacity,
                        airport_code = aircraft.airport_code,
                        aircraft_code = aircraft.aircraft_code,
                        oldAircraft_code = old.aircraft_code,
                        oldAirport_code = old.airport_code
                    });
                    LoadData();
                    ClearForm();
                    btnAdd.Visible = true;
                    btnUpdate.Visible = false;
                    btnCancel.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bsAircraft.Current == null) return;
            var aircraft = (Aircraft)bsAircraft.Current;
            if (MessageBox.Show($"Удалить самолет {aircraft.aircraft_code}?", "Подтвердить", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var db = DatabaseHelper.GetConnection())
                    {
                        db.Execute("DELETE FROM aircraft WHERE airport_code = @airport_code AND aircraft_code = @aircraft_code",
                            new { aircraft.airport_code, aircraft.aircraft_code });
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            btnAdd.Visible = true;
            btnUpdate.Visible = false;
            btnCancel.Visible = false;
        }

        private void ClearForm()
        {
            txtAircraftCode.Clear();
            txtModel.Clear();
            numCapacity.Value = 100;
            cmbAirportCode.SelectedIndex = -1;
        }
    }
}
