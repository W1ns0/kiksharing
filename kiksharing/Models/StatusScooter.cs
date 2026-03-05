using System;
using System.Collections.Generic;

namespace kiksharing.Models;

public partial class StatusScooter
{
    public int Id { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<Scooter> Scooters { get; set; } = new List<Scooter>();
}
