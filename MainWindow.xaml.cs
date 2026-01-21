using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using LabTrack.Services;

namespace LabTrack
{
    public partial class MainWindow : Window
    {
        private ExperimentManager _manager;

        public MainWindow()
        {
            InitializeComponent();

            // 1. Initialize the Logic
            _manager = new ExperimentManager();

            // 2. SUBSCRIBE to the Event (The Listener)
            _manager.OnHighRiskDetected += ShowAlert;

            // 3. Load the history list immediately when the app starts
            LoadData();
        }

        // This runs when you click "Save Experiment"
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string name = txtName.Text;
            string scientist = txtScientist.Text;
            bool isRisk = chkRisk.IsChecked == true;

            // Call the Manager to save to DB
            _manager.CreateExperiment(name, scientist, isRisk);

            // REFRESH the list on the right side immediately
            LoadData();

            // If it was safe, update the status text
            if (!isRisk)
            {
                txtStatus.Text = "Experiment Saved Successfully.";
                txtStatus.Foreground = Brushes.Green;
            }
        }

        // This runs when you click "Refresh List"
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        // Helper method to fetch data and update the UI list
        private void LoadData()
        {
            // Ask Manager for the data
            var history = _manager.GetHistory();

            // Push data into the ListView
            lstHistory.ItemsSource = history;
        }

        // This runs ONLY if the High Risk Event fires
        private void ShowAlert(object sender, RiskAlertArgs e)
        {
            MessageBox.Show($"WARNING: High Risk Experiment '{e.ExperimentName}' detected at {e.TimeDetected}!", "Security Alert");

            txtStatus.Text = "ALERT TRIGGERED - ADMIN NOTIFIED";
            txtStatus.Foreground = Brushes.Red;
        }
    }
}