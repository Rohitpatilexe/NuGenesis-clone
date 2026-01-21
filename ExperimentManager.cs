using System;
using LabTrack.Data;
using LabTrack.Models;

namespace LabTrack.Services
{
    public class ExperimentManager
    {
        private IExperimentRepository _repository;

        public event EventHandler<RiskAlertArgs> OnHighRiskDetected;

        public ExperimentManager()
        {
            _repository = new ExperimentRepository();
        }   
        public List<Experiment> GetHistory()
        {
            return _repository.GetAll();
        }

        public void CreateExperiment(string name, string scientist, bool isHighRisk)
        {
            var exp = new Experiment
            {
                Name = name,
                Scientist = scientist,
                IsHighRisk = isHighRisk
            };
            _repository.Add(exp);

            if (isHighRisk)
            {
                OnHighRiskDetected?.Invoke(this, new RiskAlertArgs
                {
                    ExperimentName = name,
                    TimeDetected = DateTime.Now
                });
            }
        }
    }
}