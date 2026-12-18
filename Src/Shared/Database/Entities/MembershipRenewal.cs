using System;
using System.Collections.Generic;

namespace gymus_server.Src.Shared.Database.Entities;

public partial class MembershipRenewal
{
    public int Id { get; set; }

    public int MemberId { get; set; }

    public DateOnly RenewedDate { get; set; }

    public int MembershipId { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Member Member { get; set; } = null!;

    public virtual Membership Membership { get; set; } = null!;
}
