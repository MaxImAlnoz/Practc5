using System;
using System.Collections.Generic;

namespace Practca5.Data;

public partial class Role
{
    public int RoleId { get; set; }

    public string? NameRole { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
