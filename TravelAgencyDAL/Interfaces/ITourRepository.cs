using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgencyDAL.Models;

namespace TravelAgencyDAL.Interfaces
{
    public interface ITourRepository
    {
        IEnumerable<Tour> GetAll();
        Tour? GetById(int id);
        int Create(Tour entity);
        void Update(Tour entity);
        void Delete(int id);
    }
}
