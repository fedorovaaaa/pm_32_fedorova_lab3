using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_ApiTesting.Models
{
    public class BookingDates
    {
        public string checkin { get; set; }
        public string checkout { get; set; }
    }

    public class BookingDetails
    {
        public string firstname { get; set; }
        public string lastname { get; set; }
        public int totalprice { get; set; }
        public bool depositpaid { get; set; }
        public BookingDates bookingdates { get; set; }
        public string additionalneeds { get; set; }
    }
    public class BookingResponse
    {
        public int bookingid { get; set; }
        public BookingDetails booking { get; set; }
    }

    public class TokenResponse
    {
        public string token { get; set; }
    }
}
