using System;
using System.Collections.Generic;

namespace studentDbRestAPI.Models;

public partial class Test
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Number { get; set; } = null!;

    public string Email { get; set; } = null!;
}
