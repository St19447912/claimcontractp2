namespace claimcontract.Models
{
    public class Attachment
    {
        public int Id { get; set; }
        public int ClaimId { get; set; }
        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public long FileSize { get; set; }
    }
}
