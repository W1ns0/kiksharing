using System;
using System.Collections.Generic;

namespace kiksharing.Models;

public partial class Drife
{
    public int Id { get; set; }

    public int IdScooter { get; set; }

    public int IdUser { get; set; }

    public DateOnly DateOfStart { get; set; }

    public TimeOnly TimeStart { get; set; }

    public DateOnly? DateOfEnd { get; set; }

    public TimeOnly? TimeEnd { get; set; }

    public int? Distance { get; set; }

    public int? TimeDrive { get; set; }

    public int? Price { get; set; }

    public int IdStatusDrive { get; set; }

    public int? IdStatusPay { get; set; }

    public virtual Scooter Scooter { get; set; } = null!;

    public virtual StatusDrife StatusDrife { get; set; } = null!;

    public virtual StatusPay? StatusPay { get; set; }

    public virtual User User { get; set; } = null!;
}
