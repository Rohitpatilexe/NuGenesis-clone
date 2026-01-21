using LabTrack.Models;
using System.Collections.Generic;
using System.Linq;

namespace LabTrack.Data
{
    public class ExperimentRepository : IExperimentRepository
    {
        private LabDbContext _context;

        public ExperimentRepository()
        {
            _context = new LabDbContext();
            
            _context.Database.EnsureCreated();
        }

        public void Add(Experiment experiment)
        {
            _context.Experiments.Add(experiment);
            _context.SaveChanges(); 
        }

        public List<Experiment> GetAll()
        {
            
            return _context.Experiments.OrderByDescending(e => e.DateCreated).ToList();
        }
    }
}