using airport.Data;
using airport.models;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace airport
{
    public partial class PersonnelForm : Form
    {
        public PersonnelForm()
        {
            InitializeComponent();
            LoadData();
            LoadCombo();
        }
        private void LoadData()
        {
            using (var db = DatabaseHelper.GetConnection())
            {
                try
                {
                    var list = db.Query<dynamic>(@"
                    SELECT p.person_inn as inn, p.airport_code as airport_code, p.full_name as full_name, a.name as airport_name, j.name as job_name, c.name as crew_name, s.name as service_name
                    FROM personnel p
                    LEFT JOIN airports a ON p.airport_code = a.airport_code
                    LEFT JOIN jobs j ON p.job_code = j.job_code
                    LEFT JOIN crews c ON p.crew_code = c.crew_code
                    LEFT JOIN services s ON p.service_code = s.service_code
                    ORDER BY p.full_name").ToList();
                    bsPersonnel.DataSource = list;
                    dgvPersonnel.DataSource = bsPersonnel;
                }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
            }
        }

        private void LoadCombo()
        {
            using (var db = DatabaseHelper.GetConnection())
            {
                cmbAirportCode.DataSource = db.Query<Airport>("SELECT airport_code, name FROM airports ORDER BY name").ToList();
                cmbAirportCode.DisplayMember = "name";
                cmbAirportCode.ValueMember = "airport_code";

                cmbJobCode.DataSource = db.Query<Job>("SELECT job_code, name FROM jobs ORDER BY name").ToList();
                cmbJobCode.DisplayMember = "name";
                cmbJobCode.ValueMember = "job_code";

                cmbCrewCode.DataSource = db.Query<Crew>("SELECT crew_code, name FROM crews ORDER BY name").ToList();
                cmbCrewCode.DisplayMember = "name";
                cmbCrewCode.ValueMember = "crew_code";

                var crewNone = new Crew { crew_code = 0, name = "(None)" };
                ((System.Collections.Generic.List<Crew>)cmbCrewCode.DataSource).Insert(0, crewNone);
                cmbCrewCode.SelectedValue = 0;

                cmbServiceCode.DataSource = db.Query<Service>("SELECT service_code, name FROM services ORDER BY name").ToList();
                cmbServiceCode.DisplayMember = "name";
                cmbServiceCode.ValueMember = "service_code";
                var servNone = new Service { service_code = 0, name = "(None)" };
                ((System.Collections.Generic.List<Service>)cmbServiceCode.DataSource).Insert(0, servNone);
                cmbServiceCode.SelectedValue = 0;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || cmbAirportCode.SelectedValue == null || cmbJobCode.SelectedValue == null)
            {
                MessageBox.Show("Необходимо указать полное имя, аэропорт и должность.", "Ошибки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pers = new Personnel
            {
                airport_code = cmbAirportCode.SelectedValue.ToString(),
                person_inn = txtINN.Text.Trim(),
                full_name = txtFullName.Text.Trim(),
                job_code = (int)cmbJobCode.SelectedValue,
                crew_code = (int)cmbCrewCode.SelectedValue == 0 ? (int?)null : (int)cmbCrewCode.SelectedValue,
                service_code = (int)cmbServiceCode.SelectedValue == 0 ? (int?)null : (int)cmbServiceCode.SelectedValue
            };

            using (var db = DatabaseHelper.GetConnection())
            {
                try
                {
                    db.Execute(@"INSERT INTO personnel (airport_code, person_inn, full_name, job_code, crew_code, service_code) 
                                 VALUES (@airport_code, @person_inn, @full_name, @job_code, @crew_code, @service_code)", pers);
                    LoadData();
                    ClearForm();
                }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bsPersonnel.Current == null) return;
            dynamic p = bsPersonnel.Current;
            if (MessageBox.Show($"Удалить {p.full_name}?", "Подтвердить", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    try
                    {
                        db.Execute("DELETE FROM personnel WHERE airport_code = @airport_code AND person_inn = @person_inn",
                            new { airport_code = p.airport_code, person_inn = p.inn });
                        LoadData();
                    }
                    catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
                }
            }
        }

        private void ClearForm()
        {
            txtINN.Clear(); txtFullName.Clear();
            cmbAirportCode.SelectedIndex = -1;
            cmbJobCode.SelectedIndex = -1;
            cmbCrewCode.SelectedValue = 0;
            cmbServiceCode.SelectedValue = 0;
        }
    }
}
