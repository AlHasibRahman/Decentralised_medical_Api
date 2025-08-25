namespace Decentralised_medical_Api.Models.Domain
{
    public class DiseaseRecord
    {
        public string DiseaseName { get; set; } = string.Empty;
        public string Symptoms { get; set; } = string.Empty;
        public string? Treatment { get; set; } 
        public List<string?> Images { get; set; } = new(); //Store img as a url
    }
}
