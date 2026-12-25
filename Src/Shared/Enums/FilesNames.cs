using Microsoft.OpenApi;

namespace gymus_server.Shared.Enums;

public enum FilesNames
{
    [Display("Medical Certificate")] MedicalCertificate,
    [Display("Birth Certificate")] BirthCertificate,
    [Display("Personal Certificate")] PersonalPhoto,
    [Display("Parental Authorization")] ParentalAuthorization
}