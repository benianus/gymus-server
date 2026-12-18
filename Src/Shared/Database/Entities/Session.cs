using System;
using System.Collections.Generic;

namespace gymus_server.Src.Shared.Database.Entities;

public partial class Session
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public int SessionTypeId { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual SessionType SessionType { get; set; } = null!;
}
