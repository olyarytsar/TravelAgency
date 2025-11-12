using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgencyDAL.Models;

namespace TravelAgencyDAL.Interfaces
{
    public interface ITourHotelRepository
    {
        void Add(int tourId, int hotelId);
        void Remove(int tourId, int hotelId);
        IEnumerable<TourHotel> GetByTour(int tourId);
    }
}
