using System;
using System.Collections.Generic;

namespace gymus_server.Src.Shared.Database.Entities;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Role { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<MemberAttendance> MemberAttendances { get; set; } = new List<MemberAttendance>();

    public virtual ICollection<MemberDocument> MemberDocuments { get; set; } = new List<MemberDocument>();

    public virtual ICollection<Member> Members { get; set; } = new List<Member>();

    public virtual ICollection<MembersCard> MembersCards { get; set; } = new List<MembersCard>();

    public virtual ICollection<MembershipRenewal> MembershipRenewals { get; set; } = new List<MembershipRenewal>();

    public virtual ICollection<Membership> Memberships { get; set; } = new List<Membership>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
}
