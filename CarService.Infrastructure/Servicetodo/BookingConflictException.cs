using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Infrastructure.Servicetodo
{
    public class BookingConflictException :Exception
    {
        public BookingConflictException(): base("This availability slot has just been booked.")
        {

        }
    }
}
