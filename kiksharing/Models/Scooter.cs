using System;
using System.Collections.Generic;

namespace kiksharing.Models;

public partial class Scooter
{
    public int Id { get; set; }

    public string SerialNumber { get; set; } = null!;

    public int IdModel { get; set; }

    public DateOnly DateOfBuy { get; set; }

    public int MialegeNow { get; set; }

    public int ChargeNow { get; set; }

    public string PlaceNow { get; set; } = null!;

    public int IdStatusScooter { get; set; }

    public virtual ICollection<Drife> Drives { get; set; } = new List<Drife>();

    public virtual Model Model { get; set; } = null!;

    public virtual StatusScooter StatusScooter { get; set; } = null!;
}
