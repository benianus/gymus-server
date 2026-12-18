using System;
using System.Collections.Generic;

namespace gymus_server.Src.Shared.Database.Entities;

public partial class Membership
{
    public int Id { get; set; }

    public int MemberId { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int MembershipTypeId { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Member Member { get; set; } = null!;

    public virtual MembersCard? MembersCard { get; set; }

    public virtual ICollection<MembershipRenewal> MembershipRenewals { get; set; } = new List<MembershipRenewal>();

    public virtual MembershipType MembershipType { get; set; } = null!;
}
