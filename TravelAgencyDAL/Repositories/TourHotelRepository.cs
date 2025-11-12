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
    public class TourHotelRepository : ITourHotelRepository
    {
        private readonly TravelAgencyDb _db = new TravelAgencyDb();

        public void Add(int tourId, int hotelId)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO tourhotels(tourid, hotelid) VALUES(@tid,@hid)", conn);
            cmd.Parameters.AddWithValue("@tid", tourId);
            cmd.Parameters.AddWithValue("@hid", hotelId);
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<TourHotel> GetByTour(int tourId)
        {
            var list = new List<TourHotel>();
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT tourid, hotelid FROM tourhotels WHERE tourid=@tid", conn);
            cmd.Parameters.AddWithValue("@tid", tourId);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(new TourHotel { TourId = r.GetInt32(0), HotelId = r.GetInt32(1) });
            return list;
        }

        public void Remove(int tourId, int hotelId)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM tourhotels WHERE tourid=@tid AND hotelid=@hid", conn);
            cmd.Parameters.AddWithValue("@tid", tourId);
            cmd.Parameters.AddWithValue("@hid", hotelId);
            cmd.ExecuteNonQuery();
        }
    }
}
