using airport.Data;
using airport.models;
using Dapper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace airport
{
    public partial class AirportsForm : Form
    {
        public AirportsForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    var list = db.Query<Airport>("SELECT * FROM airports ORDER BY airport_code").ToList();
                    bsAirports.DataSource = list;
                    dgvAirports.DataSource = bsAirports;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (var form = new AirportEditForm())
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        LoadData();
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (bsAirports.Current == null) return;
            var airport = (Airport)bsAirports.Current;
            try
            {
                using (var form = new AirportEditForm(airport))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        LoadData();
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bsAirports.Current == null) return;
            var airport = (Airport)bsAirports.Current;
            if (MessageBox.Show($"Удалить аэропорт {airport.name}?", "Подтвердить", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var db = DatabaseHelper.GetConnection())
                    {
                        db.Execute("DELETE FROM airports WHERE airport_code = @code", new { code = airport.airport_code });
                    }
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
            }
        }
    }

    public class AirportEditForm : Form
    {
        private TextBox txtCode, txtName, txtInn, txtAddress, txtCity, txtCountry;
        private Button btnOk;
        private Airport _airport;

        public AirportEditForm(Airport airport = null)
        {
            _airport = airport ?? new Airport();
            InitializeComponents();
            if (airport != null)
            {
                txtCode.Text = airport.airport_code;
                txtName.Text = airport.name;
                txtInn.Text = airport.inn;
                txtAddress.Text = airport.address;
                txtCity.Text = airport.city;
                txtCountry.Text = airport.country;
            }
            this.Text = airport == null ? "Новый аэропорт" : "Редактировать аэропорт";
        }

        private void InitializeComponents()
        {
            this.Size = new System.Drawing.Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7, Padding = new Padding(10) };
            txtCode = new TextBox(); txtName = new TextBox(); txtInn = new TextBox();
            txtAddress = new TextBox(); txtCity = new TextBox(); txtCountry = new TextBox();

            table.Controls.Add(new Label { Text = "Код (3 буквы):", AutoSize = true }, 0, 0);
            table.Controls.Add(txtCode, 1, 0);
            table.Controls.Add(new Label { Text = "Наименование:", AutoSize = true }, 0, 1);
            table.Controls.Add(txtName, 1, 1);
            table.Controls.Add(new Label { Text = "ИНН:", AutoSize = true }, 0, 2);
            table.Controls.Add(txtInn, 1, 2);
            table.Controls.Add(new Label { Text = "Адрес:", AutoSize = true }, 0, 3);
            table.Controls.Add(txtAddress, 1, 3);
            table.Controls.Add(new Label { Text = "Город:", AutoSize = true }, 0, 4);
            table.Controls.Add(txtCity, 1, 4);
            table.Controls.Add(new Label { Text = "Страна:", AutoSize = true }, 0, 5);
            table.Controls.Add(txtCountry, 1, 5);

            btnOk = new Button { Text = "OK", Dock = DockStyle.Bottom, Height = 35 };
            btnOk.Click += (s, e) => { Save(); DialogResult = DialogResult.OK; Close(); };

            this.Controls.Add(table);
            this.Controls.Add(btnOk);
        }

        private void Save()
        {
            _airport.airport_code = txtCode.Text.ToUpper();
            _airport.name = txtName.Text;
            _airport.inn = txtInn.Text;
            _airport.address = txtAddress.Text;
            _airport.city = txtCity.Text;
            _airport.country = txtCountry.Text;
            
            try
            {
                using (var db = DatabaseHelper.GetConnection())
                {
                    db.Execute(@"INSERT INTO airports (airport_code, name, inn, address, city, country) 
                                 VALUES (@airport_code, @name, @inn, @address, @city, @country)
                                 ON CONFLICT (airport_code) DO UPDATE SET 
                                     name = EXCLUDED.name,
                                     inn = EXCLUDED.inn,
                                     address = EXCLUDED.address,
                                     city = EXCLUDED.city,
                                     country = EXCLUDED.country", _airport);
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка в базе данных"); }
        }
    }
}