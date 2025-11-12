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
    public class TourRepository : ITourRepository
    {
        private readonly TravelAgencyDb _db = new TravelAgencyDb();

        public int Create(Tour entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO tours(tourname, startdate, enddate, price, description) VALUES(@tn,@sd,@ed,@pr,@desc) RETURNING tourid", conn);
            cmd.Parameters.AddWithValue("@tn", entity.TourName);
            cmd.Parameters.AddWithValue("@sd", entity.StartDate);
            cmd.Parameters.AddWithValue("@ed", entity.EndDate);
            cmd.Parameters.AddWithValue("@pr", entity.Price);
            cmd.Parameters.AddWithValue("@desc", entity.Description);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Delete(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM tours WHERE tourid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<Tour> GetAll()
        {
            var list = new List<Tour>();
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT tourid, tourname, startdate, enddate, price, description FROM tours ORDER BY tourid", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Tour
                {
                    TourId = r.GetInt32(0),
                    TourName = r.IsDBNull(1) ? string.Empty : r.GetString(1),
                    StartDate = r.IsDBNull(2) ? System.DateTime.MinValue : r.GetDateTime(2),
                    EndDate = r.IsDBNull(3) ? System.DateTime.MinValue : r.GetDateTime(3),
                    Price = r.IsDBNull(4) ? 0m : r.GetDecimal(4),
                    Description = r.IsDBNull(5) ? string.Empty : r.GetString(5)
                });
            }
            return list;
        }

        public Tour? GetById(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT tourid, tourname, startdate, enddate, price, description FROM tours WHERE tourid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Tour
            {
                TourId = r.GetInt32(0),
                TourName = r.IsDBNull(1) ? string.Empty : r.GetString(1),
                StartDate = r.IsDBNull(2) ? System.DateTime.MinValue : r.GetDateTime(2),
                EndDate = r.IsDBNull(3) ? System.DateTime.MinValue : r.GetDateTime(3),
                Price = r.IsDBNull(4) ? 0m : r.GetDecimal(4),
                Description = r.IsDBNull(5) ? string.Empty : r.GetString(5)
            };
        }

        public void Update(Tour entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE tours SET tourname=@tn, startdate=@sd, enddate=@ed, price=@pr, description=@desc WHERE tourid=@id", conn);
            cmd.Parameters.AddWithValue("@tn", entity.TourName);
            cmd.Parameters.AddWithValue("@sd", entity.StartDate);
            cmd.Parameters.AddWithValue("@ed", entity.EndDate);
            cmd.Parameters.AddWithValue("@pr", entity.Price);
            cmd.Parameters.AddWithValue("@desc", entity.Description);
            cmd.Parameters.AddWithValue("@id", entity.TourId);
            cmd.ExecuteNonQuery();
        }
    }
}
