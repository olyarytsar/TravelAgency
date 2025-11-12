using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgencyDAL.Models;

namespace TravelAgencyDAL.Interfaces
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetAll();
        Employee? GetById(int id);
        int Create(Employee entity);
        void Update(Employee entity);
        void Delete(int id);
    }
}
