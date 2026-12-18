using System;
using System.Collections.Generic;

namespace gymus_server.Src.Shared.Database.Entities;

public partial class MemberDocument
{
    public int Id { get; set; }

    public string BirthCertificate { get; set; } = null!;

    public string MedicalCertificate { get; set; } = null!;

    public string PersonalPhoto { get; set; } = null!;

    public string? ParentalAuthorization { get; set; }

    public int MemberId { get; set; }

    public int AddedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual User AddedByNavigation { get; set; } = null!;

    public virtual Member Member { get; set; } = null!;
}
