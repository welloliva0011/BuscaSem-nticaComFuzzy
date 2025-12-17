
namespace EnderecoMatcher.Models
{
    public class AddressComparisonResult
    {
        public string NormalizedBase { get; set; } = string.Empty;
        public string NormalizedReceived { get; set; } = string.Empty;
        public int Ratio { get; set; }
        public int TokenSortRatio { get; set; }
        public int TokenSetRatio { get; set; }
        public int PartialRatio { get; set; }
        public int WeightedRatio { get; set; }
        public int FinalScore { get; set; }
        public bool IsMatch { get; set; }
        public int Threshold { get; set; }
    }
}
