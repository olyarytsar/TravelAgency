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
    public class PaymentRepository : IPaymentRepository
    {
        private readonly TravelAgencyDb _db = new TravelAgencyDb();

        public int Create(Payment entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO payments(bookingid, paymentdate, amount, paymentmethod) VALUES(@bid,@pd,@am,@pm) RETURNING paymentid", conn);
            cmd.Parameters.AddWithValue("@bid", entity.BookingId);
            cmd.Parameters.AddWithValue("@pd", entity.PaymentDate);
            cmd.Parameters.AddWithValue("@am", entity.Amount);
            cmd.Parameters.AddWithValue("@pm", entity.PaymentMethod);
            return (int)cmd.ExecuteScalar()!;
        }

        public void Delete(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM payments WHERE paymentid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<Payment> GetAll()
        {
            var list = new List<Payment>();
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT paymentid, bookingid, paymentdate, amount, paymentmethod FROM payments ORDER BY paymentid", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Payment
                {
                    PaymentId = r.GetInt32(0),
                    BookingId = r.GetInt32(1),
                    PaymentDate = r.IsDBNull(2) ? System.DateTime.MinValue : r.GetDateTime(2),
                    Amount = r.IsDBNull(3) ? 0m : r.GetDecimal(3),
                    PaymentMethod = r.IsDBNull(4) ? string.Empty : r.GetString(4)
                });
            }
            return list;
        }

        public Payment? GetById(int id)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT paymentid, bookingid, paymentdate, amount, paymentmethod FROM payments WHERE paymentid=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Payment
            {
                PaymentId = r.GetInt32(0),
                BookingId = r.GetInt32(1),
                PaymentDate = r.IsDBNull(2) ? System.DateTime.MinValue : r.GetDateTime(2),
                Amount = r.IsDBNull(3) ? 0m : r.GetDecimal(3),
                PaymentMethod = r.IsDBNull(4) ? string.Empty : r.GetString(4)
            };
        }

        public void Update(Payment entity)
        {
            using var conn = _db.GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE payments SET bookingid=@bid, paymentdate=@pd, amount=@am, paymentmethod=@pm WHERE paymentid=@id", conn);
            cmd.Parameters.AddWithValue("@bid", entity.BookingId);
            cmd.Parameters.AddWithValue("@pd", entity.PaymentDate);
            cmd.Parameters.AddWithValue("@am", entity.Amount);
            cmd.Parameters.AddWithValue("@pm", entity.PaymentMethod);
            cmd.Parameters.AddWithValue("@id", entity.PaymentId);
            cmd.ExecuteNonQuery();
        }
    }
}
