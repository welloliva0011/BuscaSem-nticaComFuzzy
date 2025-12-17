
using EnderecoMatcher.Models; // AddressComparisonResult único
using FuzzySharp;

public class AddressComparisonService
{
    private readonly AddressNormalizer _normalizer;

    public AddressComparisonService(AddressNormalizer normalizer)
    {
        _normalizer = normalizer;
    }

    public AddressComparisonResult Compare(string baseAddress, string receivedAddress, int threshold = 90)
    {
        var nBase = _normalizer.NormalizeLogradouroOnly(baseAddress);
        var nRec = _normalizer.NormalizeLogradouroOnly(receivedAddress);

        int ratio = Fuzz.Ratio(nBase, nRec);
        int tokenSort = Fuzz.TokenSortRatio(nBase, nRec);
        int tokenSet = Fuzz.TokenSetRatio(nBase, nRec);
        int partialRatio = Fuzz.PartialRatio(nBase, nRec);
        int weighted = Fuzz.WeightedRatio(nBase, nRec);

        int finalScore = Math.Max(weighted, Math.Max(tokenSet, Math.Max(tokenSort, partialRatio)));
        bool isMatch = finalScore >= threshold;

        return new AddressComparisonResult
        {
            NormalizedBase = nBase,
            NormalizedReceived = nRec,
            Ratio = ratio,
            TokenSortRatio = tokenSort,
            TokenSetRatio = tokenSet,
            PartialRatio = partialRatio,
            WeightedRatio = weighted,
            FinalScore = finalScore,
            IsMatch = isMatch,
            Threshold = threshold
        };
    }
}
