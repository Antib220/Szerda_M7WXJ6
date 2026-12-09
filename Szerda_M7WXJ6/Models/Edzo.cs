using System;
using System.Collections.Generic;

namespace Szerda_M7WXJ6.Models;

public partial class Edzo
{
    public int EdzoSk { get; set; }

    public string Nev { get; set; } = null!;

    public string Szakterulet { get; set; } = null!;

    public string Email { get; set; } = null!;

    public virtual ICollection<Edzes> Edzes { get; set; } = new List<Edzes>();
}
