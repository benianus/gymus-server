using System;
using System.Collections.Generic;

namespace gymus_server.Src.Shared.Database.Entities;

public partial class SessionType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
}
