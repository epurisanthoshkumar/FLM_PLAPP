using System;
using System.Collections.Generic;
using FLM_PLAPP.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;

namespace FLM_PLAPP.Models;

public partial class Companycategorymaster
{
    public int Id { get; set; }

    public string? Companyname { get; set; }

    public string? Category { get; set; }
}


