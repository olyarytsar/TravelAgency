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
    public class HotelRepository : IHotelRepository
    {
        private readonly TravelAgencyDb _db = new TravelAgencyDb();

        public int Create(Hotel entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO hotels(hotelname, country, city, stars) VALUES(@hn,@ct,@ci,@st) RETURNING hotelid", conn);
            cmd.Parameters.AddWithValue("@hn", entity.HotelName);
            cmd.Parameters.AddWithValue("@ct", entity.Country);
            cmd.Parameters.AddWithValue("@ci", entity.City);
            cmd.Parameters.AddWithValue("@st", entity.Stars);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Delete(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM hotels WHERE hotelid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<Hotel> GetAll()
        {
            var list = new List<Hotel>();
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT hotelid, hotelname, country, city, stars FROM hotels ORDER BY hotelid", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Hotel
                {
                    HotelId = r.GetInt32(0),
                    HotelName = r.IsDBNull(1) ? string.Empty : r.GetString(1),
                    Country = r.IsDBNull(2) ? string.Empty : r.GetString(2),
                    City = r.IsDBNull(3) ? string.Empty : r.GetString(3),
                    Stars = r.IsDBNull(4) ? 0 : r.GetInt32(4)
                });
            }
            return list;
        }

        public Hotel? GetById(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT hotelid, hotelname, country, city, stars FROM hotels WHERE hotelid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Hotel
            {
                HotelId = r.GetInt32(0),
                HotelName = r.IsDBNull(1) ? string.Empty : r.GetString(1),
                Country = r.IsDBNull(2) ? string.Empty : r.GetString(2),
                City = r.IsDBNull(3) ? string.Empty : r.GetString(3),
                Stars = r.IsDBNull(4) ? 0 : r.GetInt32(4)
            };
        }

        public void Update(Hotel entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE hotels SET hotelname=@hn, country=@ct, city=@ci, stars=@st WHERE hotelid=@id", conn);
            cmd.Parameters.AddWithValue("@hn", entity.HotelName);
            cmd.Parameters.AddWithValue("@ct", entity.Country);
            cmd.Parameters.AddWithValue("@ci", entity.City);
            cmd.Parameters.AddWithValue("@st", entity.Stars);
            cmd.Parameters.AddWithValue("@id", entity.HotelId);
            cmd.ExecuteNonQuery();
        }
    }
}
