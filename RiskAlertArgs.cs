using System;

namespace LabTrack.Services
{
    public class RiskAlertArgs : EventArgs
    {
        public string ExperimentName { get; set; }
        public DateTime TimeDetected { get; set; }
    }
}