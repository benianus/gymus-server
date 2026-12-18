using System;
using System.Collections.Generic;

namespace gymus_server.Src.Shared.Database.Entities;

public partial class MemberAttendance
{
    public int Id { get; set; }

    public DateOnly CheckedDate { get; set; }

    public int MemberId { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Member Member { get; set; } = null!;
}
