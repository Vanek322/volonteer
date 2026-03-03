using System;
using System.Collections.Generic;

namespace volonteer.Models;

public partial class User
{
    public int Id { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Patronimyc { get; set; }

    public int IdRole { get; set; }

    public string Email { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string UserPassword { get; set; } = null!;

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<VolonteerRegistration> VolonteerRegistrations { get; set; } = new List<VolonteerRegistration>();
}
