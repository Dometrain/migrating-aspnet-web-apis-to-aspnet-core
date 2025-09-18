using System;
using System.Collections.Generic;

namespace NationalParkTours.API.Core.DataAccess.Core.Models;

public partial class Booking
{
    public int BookingId { get; set; }

    public int TourId { get; set; }

    public string CustomerFullName { get; set; } = null!;

    public string CustomerPhone { get; set; } = null!;

    public virtual Tour Tour { get; set; } = null!;
}
