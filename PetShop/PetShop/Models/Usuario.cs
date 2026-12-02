using System;
using System.Collections.Generic;

namespace PetShop.Models;

public partial class Usuario
{
    public int Codigo { get; set; }

    public string Login { get; set; } = null!;

    public string Senha { get; set; } = null!;
}
