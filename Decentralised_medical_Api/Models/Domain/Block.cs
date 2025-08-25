namespace Decentralised_medical_Api.Models.Domain
{
    public class Block
    {
        public int Index { get; set; }
        public DateTime Timestamp { get; private set; }
        public string DoctorId { get; private set; }
        public DiseaseRecord Data { get; private set; }
        public string PreviousHash { get; set; } = string.Empty;
        public string Hash { get; set; } = string.Empty;


        public Block(int index, string doctorId, DiseaseRecord data, string previousHash)
        {
            Index = index;
            DoctorId = doctorId;
            Data = data ?? throw new ArgumentNullException(nameof(data));
            PreviousHash = previousHash;
            Timestamp = DateTime.UtcNow;
            Hash = CalculateHash();
        }

        // Example hash calculation (you can improve with SHA256)
        private string CalculateHash()
        {
            string rawData = $"{Index}{Timestamp}{DoctorId}{Data.DiseaseName}{Data.Symptoms}{Data.Treatment}{PreviousHash}";
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(rawData);
                var hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToHexString(hashBytes);
            }
        }
    }
}
