using System;
using System.Collections.Generic;

namespace FLM_PLAPP.Models;

public partial class Rulesmaster
{
    public int Id { get; set; }

    public string? Rulename { get; set; }

    public int? Minvalue { get; set; }

    public int? Maxvalue { get; set; }
}
