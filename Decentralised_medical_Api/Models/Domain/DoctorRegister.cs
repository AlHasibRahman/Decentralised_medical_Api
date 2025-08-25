namespace Decentralised_medical_Api.Models.Domain
{
    public class DoctorRegister : BaseRegister
    {
        public string Specialization { get; set; }
        public string LicenseNumber { get; set; }
    }
}
