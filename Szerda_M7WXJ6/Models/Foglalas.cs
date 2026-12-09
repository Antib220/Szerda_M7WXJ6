using System;
using System.Collections.Generic;

namespace Szerda_M7WXJ6.Models;

public partial class Foglalas
{
    public int FoglalasSk { get; set; }

    public int VendegFk { get; set; }

    public int EdzesFk { get; set; }

    public int Letszam { get; set; }

    public DateTime FoglalasDatuma { get; set; }

    public virtual Edzes EdzesFkNavigation { get; set; } = null!;

    public virtual Vendeg VendegFkNavigation { get; set; } = null!;
}
