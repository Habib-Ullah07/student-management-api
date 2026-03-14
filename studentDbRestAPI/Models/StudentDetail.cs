using System;
using System.Collections.Generic;

namespace studentDbRestAPI.Models;

public partial class StudentDetail
{
    public int Id { get; set; }

    public string? Fname { get; set; }

    public string? Lname { get; set; }

    public string? Mobileno { get; set; }
}
