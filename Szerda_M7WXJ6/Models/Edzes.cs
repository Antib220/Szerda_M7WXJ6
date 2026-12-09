using System;
using System.Collections.Generic;

namespace Szerda_M7WXJ6.Models;

public partial class Edzes
{
    public int EdzesSk { get; set; }

    public string Megnevezes { get; set; } = null!;

    public int EdzoFk { get; set; }

    public DateTime Idopont { get; set; }

    public int Kapacitas { get; set; }

    public int Ar { get; set; }

    public string? KepUrl { get; set; }

    public virtual Edzo EdzoFkNavigation { get; set; } = null!;

    public virtual ICollection<Foglalas> Foglalas { get; set; } = new List<Foglalas>();
}
