using System;
using System.Collections.Generic;

namespace kiksharing.Models;

public partial class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public int IdRole { get; set; }

    public string NumberPhone { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateOnly DateOfRegistration { get; set; }

    public string Pass { get; set; } = null!;

    public virtual ICollection<Drife> Drives { get; set; } = new List<Drife>();

    public virtual Role Role { get; set; } = null!;
}
