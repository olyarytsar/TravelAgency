using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgencyDAL.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int ClientId { get; set; }
        public int TourId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; }
    }
}
