using System;
using System.Collections.Generic;

namespace studentDbRestAPI.Models;

public partial class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Age { get; set; } = null!;

    public string City { get; set; } = null!;
}
