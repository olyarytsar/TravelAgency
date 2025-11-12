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
    public class FlightRepository : IFlightRepository
    {
        private readonly TravelAgencyDb _db = new TravelAgencyDb();

        public int Create(Flight entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO flights(airline, departcity, arrivalcity, departuredate, returndate) VALUES(@al,@dc,@ac,@dd,@rd) RETURNING flightid", conn);
            cmd.Parameters.AddWithValue("@al", entity.Airline);
            cmd.Parameters.AddWithValue("@dc", entity.DepartureCity);
            cmd.Parameters.AddWithValue("@ac", entity.ArrivalCity);
            cmd.Parameters.AddWithValue("@dd", entity.DepartureDate);
            cmd.Parameters.AddWithValue("@rd", entity.ReturnDate);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Delete(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM flights WHERE flightid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<Flight> GetAll()
        {
            var list = new List<Flight>();
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT flightid, airline, departcity, arrivalcity, departuredate, returndate FROM flights ORDER BY flightid", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Flight
                {
                    FlightId = r.GetInt32(0),
                    Airline = r.IsDBNull(1) ? string.Empty : r.GetString(1),
                    DepartureCity = r.IsDBNull(2) ? string.Empty : r.GetString(2),
                    ArrivalCity = r.IsDBNull(3) ? string.Empty : r.GetString(3),
                    DepartureDate = r.IsDBNull(4) ? System.DateTime.MinValue : r.GetDateTime(4),
                    ReturnDate = r.IsDBNull(5) ? System.DateTime.MinValue : r.GetDateTime(5)
                });
            }
            return list;
        }

        public Flight? GetById(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT flightid, airline, departcity, arrivalcity, departuredate, returndate FROM flights WHERE flightid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Flight
            {
                FlightId = r.GetInt32(0),
                Airline = r.IsDBNull(1) ? string.Empty : r.GetString(1),
                DepartureCity = r.IsDBNull(2) ? string.Empty : r.GetString(2),
                ArrivalCity = r.IsDBNull(3) ? string.Empty : r.GetString(3),
                DepartureDate = r.IsDBNull(4) ? System.DateTime.MinValue : r.GetDateTime(4),
                ReturnDate = r.IsDBNull(5) ? System.DateTime.MinValue : r.GetDateTime(5)
            };
        }

        public void Update(Flight entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE flights SET airline=@al, departcity=@dc, arrivalcity=@ac, departuredate=@dd, returndate=@rd WHERE flightid=@id", conn);
            cmd.Parameters.AddWithValue("@al", entity.Airline);
            cmd.Parameters.AddWithValue("@dc", entity.DepartureCity);
            cmd.Parameters.AddWithValue("@ac", entity.ArrivalCity);
            cmd.Parameters.AddWithValue("@dd", entity.DepartureDate);
            cmd.Parameters.AddWithValue("@rd", entity.ReturnDate);
            cmd.Parameters.AddWithValue("@id", entity.FlightId);
            cmd.ExecuteNonQuery();
        }
    }
}
