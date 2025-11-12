using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgencyDAL.Models;

namespace TravelAgencyDAL.Interfaces
{
    public interface IHotelRepository
    {
        IEnumerable<Hotel> GetAll();
        Hotel? GetById(int id);
        int Create(Hotel entity);
        void Update(Hotel entity);
        void Delete(int id);
    }
}
