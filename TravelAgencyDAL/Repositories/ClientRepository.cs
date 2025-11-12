using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgencyDAL.Interfaces;
using TravelAgencyDAL.Models;
using Npgsql;
using TravelAgencyConsole.Db;
namespace TravelAgencyDAL.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly TravelAgencyDb _db = new TravelAgencyDb();

        public int Create(Client entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand(
                "INSERT INTO clients(fullname, passportnumber, phone, email) VALUES(@fn,@pn,@ph,@em) RETURNING clientid",
                conn);
            cmd.Parameters.AddWithValue("@fn", entity.FullName);
            cmd.Parameters.AddWithValue("@pn", entity.PassportNumber);
            cmd.Parameters.AddWithValue("@ph", entity.Phone);
            cmd.Parameters.AddWithValue("@em", entity.Email);
            var id = (int)cmd.ExecuteScalar()!;
            return id;
        }

        public void Delete(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM clients WHERE clientid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<Client> GetAll()
        {
            var list = new List<Client>();
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT clientid, fullname, passportnumber, phone, email FROM clients ORDER BY clientid", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Client
                {
                    ClientId = r.GetInt32(0),
                    FullName = r.IsDBNull(1) ? string.Empty : r.GetString(1),
                    PassportNumber = r.IsDBNull(2) ? string.Empty : r.GetString(2),
                    Phone = r.IsDBNull(3) ? string.Empty : r.GetString(3),
                    Email = r.IsDBNull(4) ? string.Empty : r.GetString(4),
                });
            }
            return list;
        }

        public Client? GetById(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT clientid, fullname, passportnumber, phone, email FROM clients WHERE clientid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Client
            {
                ClientId = r.GetInt32(0),
                FullName = r.IsDBNull(1) ? string.Empty : r.GetString(1),
                PassportNumber = r.IsDBNull(2) ? string.Empty : r.GetString(2),
                Phone = r.IsDBNull(3) ? string.Empty : r.GetString(3),
                Email = r.IsDBNull(4) ? string.Empty : r.GetString(4),
            };
        }

        public void Update(Client entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE clients SET fullname=@fn, passportnumber=@pn, phone=@ph, email=@em WHERE clientid=@id", conn);
            cmd.Parameters.AddWithValue("@fn", entity.FullName);
            cmd.Parameters.AddWithValue("@pn", entity.PassportNumber);
            cmd.Parameters.AddWithValue("@ph", entity.Phone);
            cmd.Parameters.AddWithValue("@em", entity.Email);
            cmd.Parameters.AddWithValue("@id", entity.ClientId);
            cmd.ExecuteNonQuery();
        }
    }
}
