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
    public class TourFlightRepository : ITourFlightRepository
    {
        private readonly TravelAgencyDb _db = new TravelAgencyDb();

        public void Add(int tourId, int flightId)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO tourflights(tourid, flightid) VALUES(@tid,@fid)", conn);
            cmd.Parameters.AddWithValue("@tid", tourId);
            cmd.Parameters.AddWithValue("@fid", flightId);
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<TourFlight> GetByTour(int tourId)
        {
            var list = new List<TourFlight>();
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT tourid, flightid FROM tourflights WHERE tourid=@tid", conn);
            cmd.Parameters.AddWithValue("@tid", tourId);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(new TourFlight { TourId = r.GetInt32(0), FlightId = r.GetInt32(1) });
            return list;
        }

        public void Remove(int tourId, int flightId)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM tourflights WHERE tourid=@tid AND flightid=@fid", conn);
            cmd.Parameters.AddWithValue("@tid", tourId);
            cmd.Parameters.AddWithValue("@fid", flightId);
            cmd.ExecuteNonQuery();
        }
    }
}
