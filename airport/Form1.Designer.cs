using AviaApp.Forms;

namespace airport
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip;
        private ToolStripMenuItem refMenu;
        private ToolStripMenuItem airportsMenuItem;
        private ToolStripMenuItem aircraftMenuItem;
        private ToolStripMenuItem personnelMenuItem;
        private ToolStripMenuItem routesMenuItem;
        private ToolStripMenuItem reportsMenu;
        private ToolStripMenuItem closestFlightsMenuItem;
        private ToolStripMenuItem routesByDestMenuItem;
        private ToolStripMenuItem groupedRoutesMenuItem;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            refMenu = new ToolStripMenuItem("Ссылки");
            airportsMenuItem = new ToolStripMenuItem("Аэропорт");
            aircraftMenuItem = new ToolStripMenuItem("Самолеты");
            personnelMenuItem = new ToolStripMenuItem("Персонал");
            routesMenuItem = new ToolStripMenuItem("Маршруты");
            reportsMenu = new ToolStripMenuItem("Отчеты");
            closestFlightsMenuItem = new ToolStripMenuItem("Ближайшие рейсы (следующие 30)");
            routesByDestMenuItem = new ToolStripMenuItem("Авиационные отчеты");
            groupedRoutesMenuItem = new ToolStripMenuItem("Пункты назначения с более чем одним маршрутом");

            menuStrip.Items.AddRange(new ToolStripItem[] { refMenu, reportsMenu });
            refMenu.DropDownItems.AddRange(new ToolStripItem[] { airportsMenuItem, aircraftMenuItem, personnelMenuItem, routesMenuItem });
            reportsMenu.DropDownItems.AddRange(new ToolStripItem[] { closestFlightsMenuItem, routesByDestMenuItem, groupedRoutesMenuItem });

            airportsMenuItem.Click += (s, e) => new AirportsForm().ShowDialog();
            aircraftMenuItem.Click += (s, e) => new AircraftForm().ShowDialog();
            personnelMenuItem.Click += (s, e) => new PersonnelForm().ShowDialog();
            routesMenuItem.Click += (s, e) => new RoutesForm().ShowDialog();
            closestFlightsMenuItem.Click += (s, e) => ReportsForm.ShowClosestFlights();
            routesByDestMenuItem.Click += (s, e) => ReportsForm.ShowRoutesByDestination();
            groupedRoutesMenuItem.Click += (s, e) => ReportsForm.ShowGroupedRoutes();

            menuStrip.Location = new System.Drawing.Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new System.Drawing.Size(800, 24);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip";

            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(this.menuStrip);
            MainMenuStrip = this.menuStrip;
            Text = "Управление аэропортом";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
    }
}
