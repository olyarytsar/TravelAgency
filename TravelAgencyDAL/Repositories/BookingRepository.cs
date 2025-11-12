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
    public class BookingRepository : IBookingRepository
    {
        private readonly TravelAgencyDb _db = new TravelAgencyDb();

        public int Create(Booking entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO bookings(clientid, tourid, employeeid, bookingdate, status) VALUES(@cid,@tid,@eid,@bd,@st) RETURNING bookingid", conn);
            cmd.Parameters.AddWithValue("@cid", entity.ClientId);
            cmd.Parameters.AddWithValue("@tid", entity.TourId);
            cmd.Parameters.AddWithValue("@eid", entity.EmployeeId);
            cmd.Parameters.AddWithValue("@bd", entity.BookingDate);
            cmd.Parameters.AddWithValue("@st", entity.Status);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Delete(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM bookings WHERE bookingid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<Booking> GetAll()
        {
            var list = new List<Booking>();
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT bookingid, clientid, tourid, employeeid, bookingdate, status FROM bookings ORDER BY bookingid", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Booking
                {
                    BookingId = r.GetInt32(0),
                    ClientId = r.GetInt32(1),
                    TourId = r.GetInt32(2),
                    EmployeeId = r.GetInt32(3),
                    BookingDate = r.IsDBNull(4) ? System.DateTime.MinValue : r.GetDateTime(4),
                    Status = r.IsDBNull(5) ? string.Empty : r.GetString(5)
                });
            }
            return list;
        }

        public Booking? GetById(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT bookingid, clientid, tourid, employeeid, bookingdate, status FROM bookings WHERE bookingid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Booking
            {
                BookingId = r.GetInt32(0),
                ClientId = r.GetInt32(1),
                TourId = r.GetInt32(2),
                EmployeeId = r.GetInt32(3),
                BookingDate = r.IsDBNull(4) ? System.DateTime.MinValue : r.GetDateTime(4),
                Status = r.IsDBNull(5) ? string.Empty : r.GetString(5)
            };
        }

        public void Update(Booking entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE bookings SET clientid=@cid, tourid=@tid, employeeid=@eid, bookingdate=@bd, status=@st WHERE bookingid=@id", conn);
            cmd.Parameters.AddWithValue("@cid", entity.ClientId);
            cmd.Parameters.AddWithValue("@tid", entity.TourId);
            cmd.Parameters.AddWithValue("@eid", entity.EmployeeId);
            cmd.Parameters.AddWithValue("@bd", entity.BookingDate);
            cmd.Parameters.AddWithValue("@st", entity.Status);
            cmd.Parameters.AddWithValue("@id", entity.BookingId);
            cmd.ExecuteNonQuery();
        }
    }
}
