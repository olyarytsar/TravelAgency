using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgencyDAL.Interfaces;
using TravelAgencyDAL.Models;

namespace TravelAgencyDAL.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly TravelAgencyDb _db = new TravelAgencyDb();

        public int Create(Employee entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO employees(fullname, position, hiredate, salary) VALUES(@fn,@pos,@hd,@sal) RETURNING employeeid", conn);
            cmd.Parameters.AddWithValue("@fn", entity.FullName);
            cmd.Parameters.AddWithValue("@pos", entity.Position);
            cmd.Parameters.AddWithValue("@hd", entity.HireDate);
            cmd.Parameters.AddWithValue("@sal", entity.Salary);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Delete(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM employees WHERE employeeid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<Employee> GetAll()
        {
            var list = new List<Employee>();
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT employeeid, fullname, position, hiredate, salary FROM employees ORDER BY employeeid", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Employee
                {
                    EmployeeId = r.GetInt32(0),
                    FullName = r.IsDBNull(1) ? string.Empty : r.GetString(1),
                    Position = r.IsDBNull(2) ? string.Empty : r.GetString(2),
                    HireDate = r.IsDBNull(3) ? DateTime.MinValue : r.GetDateTime(3),
                    Salary = r.IsDBNull(4) ? 0m : r.GetDecimal(4)
                });
            }
            return list;
        }

        public Employee? GetById(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT employeeid, fullname, position, hiredate, salary FROM employees WHERE employeeid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Employee
            {
                EmployeeId = r.GetInt32(0),
                FullName = r.IsDBNull(1) ? string.Empty : r.GetString(1),
                Position = r.IsDBNull(2) ? string.Empty : r.GetString(2),
                HireDate = r.IsDBNull(3) ? DateTime.MinValue : r.GetDateTime(3),
                Salary = r.IsDBNull(4) ? 0m : r.GetDecimal(4)
            };
        }

        public void Update(Employee entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE employees SET fullname=@fn, position=@pos, hiredate=@hd, salary=@sal WHERE employeeid=@id", conn);
            cmd.Parameters.AddWithValue("@fn", entity.FullName);
            cmd.Parameters.AddWithValue("@pos", entity.Position);
            cmd.Parameters.AddWithValue("@hd", entity.HireDate);
            cmd.Parameters.AddWithValue("@sal", entity.Salary);
            cmd.Parameters.AddWithValue("@id", entity.EmployeeId);
            cmd.ExecuteNonQuery();
        }
    }
}
