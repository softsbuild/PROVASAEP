using System;
using System.Collections.Generic;

namespace PetShop.Models;

public partial class Pet
{
    public int Codigo { get; set; }

    public string Nome { get; set; } = null!;

    public string Raca { get; set; } = null!;

    public virtual ICollection<Agendamento> Agendamento { get; set; } = new List<Agendamento>();
}
