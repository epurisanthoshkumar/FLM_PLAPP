using System;
using System.Collections.Generic;

namespace FLM_PLAPP.Models;

public partial class Addharmaster
{
    public int Id { get; set; }

    public string? Addhaarcardnumber { get; set; }

    public string? Firstname { get; set; }

    public string? Middlenaame { get; set; }

    public string? Lastname { get; set; }

    public string? Fathername { get; set; }

    public DateOnly? Dob { get; set; }

    public string? Address { get; set; }

    public byte? Gender { get; set; }
}
