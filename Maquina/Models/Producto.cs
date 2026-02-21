using System;
using System.Collections.Generic;

namespace Maquina.Models;

public partial class Producto
{
    public string Codigo { get; set; } = null!;

    public string Producto1 { get; set; } = null!;

    public decimal Precio { get; set; }

    public int Cantidad { get; set; }
}
