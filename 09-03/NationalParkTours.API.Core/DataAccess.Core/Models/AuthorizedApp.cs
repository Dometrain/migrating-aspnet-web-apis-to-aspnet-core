using System;
using System.Collections.Generic;

namespace NationalParkTours.API.Core.DataAccess.Core.Models;

public partial class AuthorizedApp
{
    public int AuthorizedAppId { get; set; }

    public string Name { get; set; } = null!;

    public string AppToken { get; set; } = null!;

    public string AppSecret { get; set; } = null!;

    public DateTime TokenExpiration { get; set; }
}
