using System;
using System.Windows;
using PeriodTrackerWPF.Models;

namespace PeriodTrackerWPF
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var testUser = new User
            {
                Username = "TestUser",
                CycleLength = 28,
                PeriodLength = 5,
                LastPeriodStart = DateTime.Today.AddDays(-7)
            };

            DashboardWindow dashboard = new DashboardWindow(testUser);
            this.MainWindow = dashboard;
            dashboard.Show();
        }
    }
}