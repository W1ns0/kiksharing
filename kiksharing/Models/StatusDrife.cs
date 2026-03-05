using System;
using System.Collections.Generic;

namespace kiksharing.Models;

public partial class StatusDrife
{
    public int Id { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<Drife> Drives { get; set; } = new List<Drife>();
}
