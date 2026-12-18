namespace gymus_server.GymusApp.Memberships.Models;

public class MemberDocument
{
    public string MedicalCertificate { get; set; }
    public string BirthCertificate { get; set; }
    public string PersonalPhoto { get; set; }
    public string? ParentalAuthorization { get; set; }
}