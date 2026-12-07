using System;
using System.Collections.Generic;
using System.Text;

namespace CarService.Domain.Enums
{
    public enum NotificationType
    {
        BookingConfirmed,
        BookingCancelled,
        BookingUpdated,
        ServiceCompleted,
        DiagnosisCompleted,
        NewBooking,
        General
    }
}
