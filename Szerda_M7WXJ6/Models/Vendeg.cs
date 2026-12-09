using System;
using System.Collections.Generic;

namespace Szerda_M7WXJ6.Models;

public partial class Vendeg
{
    public int VendegSk { get; set; }

    public string Nev { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Telefon { get; set; }

    public string BerletTipus { get; set; } = null!;

    public virtual ICollection<Foglalas> Foglalas { get; set; } = new List<Foglalas>();
}
