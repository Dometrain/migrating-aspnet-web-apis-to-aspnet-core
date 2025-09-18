using System;
using System.Collections.Generic;

namespace NationalParkTours.API.Core.DataAccess.Core.Models;

public partial class Tour
{
    public int TourId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public string? Notes { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
