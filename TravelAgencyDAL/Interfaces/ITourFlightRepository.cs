using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgencyDAL.Models;

namespace TravelAgencyDAL.Interfaces
{
    public interface ITourFlightRepository
    {
        void Add(int tourId, int flightId);
        void Remove(int tourId, int flightId);
        IEnumerable<TourFlight> GetByTour(int tourId);
    }
}
