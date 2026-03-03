using System;
using System.Collections.Generic;

namespace volonteer.Models;

public partial class VolonteerRegistration
{
    public int Id { get; set; }

    public int IdEvent { get; set; }

    public int IdVolonteer { get; set; }

    public DateOnly DateOfRegistration { get; set; }

    public int IdRegistrationStatus { get; set; }

    public virtual Event Event { get; set; } = null!;

    public virtual RegistrationStatus RegistrationStatus { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
