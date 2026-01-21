using LabTrack.Models;
using System.Collections.Generic;

namespace LabTrack.Data
{
    public interface IExperimentRepository
    {
        void Add (Experiment experiment);
        List<Experiment> GetAll();
    }
}
