using System;
using System.Collections.Generic;

namespace volonteer.Models;

public partial class RegistrationStatus
{
    public int Id { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<VolonteerRegistration> VolonteerRegistrations { get; set; } = new List<VolonteerRegistration>();
}
