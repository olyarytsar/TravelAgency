using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgencyDAL.Models;

namespace TravelAgencyDAL.Interfaces
{
    public interface IClientRepository
    {
        IEnumerable<Client> GetAll();
        Client? GetById(int id);
        int Create(Client entity);
        void Update(Client entity);
        void Delete(int id);
    }
}
