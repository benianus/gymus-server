using System;
using System.Collections.Generic;

namespace gymus_server.Src.Shared.Database.Entities;

public partial class Member
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateOnly Birthdate { get; set; }

    public string Email { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Address { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<MemberAttendance> MemberAttendances { get; set; } = new List<MemberAttendance>();

    public virtual MemberDocument? MemberDocument { get; set; }

    public virtual MembersCard? MembersCard { get; set; }

    public virtual Membership? Membership { get; set; }

    public virtual ICollection<MembershipRenewal> MembershipRenewals { get; set; } = new List<MembershipRenewal>();
}
