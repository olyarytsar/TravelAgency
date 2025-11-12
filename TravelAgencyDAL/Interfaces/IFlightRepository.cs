using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgencyDAL.Models;

namespace TravelAgencyDAL.Interfaces
{
    public interface IFlightRepository
    {
        IEnumerable<Flight> GetAll();
        Flight? GetById(int id);
        int Create(Flight entity);
        void Update(Flight entity);
        void Delete(int id);
    }
}
