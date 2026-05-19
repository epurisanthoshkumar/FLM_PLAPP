using System;
using System.Collections.Generic;

namespace FLM_PLAPP.Models;

public partial class Pancardmaster
{
    public int Id { get; set; }

    public string? Pancard { get; set; }

    public string? Firstname { get; set; }

    public string? Middlename { get; set; }

    public string? Lastname { get; set; }

    public string? Fathername { get; set; }

    public DateOnly? Dob { get; set; }
}
