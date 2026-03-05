using System;
using System.Collections.Generic;

namespace kiksharing.Models;

public partial class Model
{
    public int Id { get; set; }

    public string ModelName { get; set; } = null!;

    public int MaxSpeed { get; set; }

    public int LimitDrive { get; set; }

    public int Power { get; set; }

    public int Height { get; set; }

    public int PriceInMinute { get; set; }

    public virtual ICollection<Scooter> Scooters { get; set; } = new List<Scooter>();
}
