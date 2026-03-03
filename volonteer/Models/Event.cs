using System;
using System.Collections.Generic;

namespace volonteer.Models;

public partial class Event
{
    public int Id { get; set; }

    public int IdCategory { get; set; }

    public DateOnly Date { get; set; }

    public int NumberOfVolunteers { get; set; }

    public int IdCoordinator { get; set; }

    public int IdEventStatus { get; set; }

    public string EventName { get; set; } = null!;

    public string EventPlace { get; set; } = null!;

    public virtual Category Category { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual EventStatus EventStatus { get; set; } = null!;

    public virtual ICollection<VolonteerRegistration> VolonteerRegistrations { get; set; } = new List<VolonteerRegistration>();
}
