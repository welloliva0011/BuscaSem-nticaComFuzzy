
using System.ComponentModel;
using System.Runtime.CompilerServices;
using EnderecoMatcher.Models; // <-- garantir que aponta para o único AddressComparisonResult

namespace EnderecoMatcher.Models
{
    /// <summary>
    /// Registro exibido no grid, focado apenas em logradouro.
    /// </summary>
    public class AddressRecord : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        // Campos
        private int _id;
        private string _baseAddress = string.Empty;
        private string _receivedAddress = string.Empty;

        private string _normalizedBaseLogradouro = string.Empty;
        private string _normalizedReceivedLogradouro = string.Empty;

        private int _ratio;
        private int _tokenSortRatio;
        private int _tokenSetRatio;
        private int _partialRatio;
        private int _weightedRatio;
        private int _finalScore;

        private bool _isMatch;
        private int _threshold;

        // Propriedades
        public int Id { get => _id; set => SetField(ref _id, value); }

        public string BaseAddress { get => _baseAddress; set => SetField(ref _baseAddress, value); }

        public string ReceivedAddress { get => _receivedAddress; set => SetField(ref _receivedAddress, value); }

        public string NormalizedBaseLogradouro
        {
            get => _normalizedBaseLogradouro;
            set => SetField(ref _normalizedBaseLogradouro, value);
        }

        public string NormalizedReceivedLogradouro
        {
            get => _normalizedReceivedLogradouro;
            set => SetField(ref _normalizedReceivedLogradouro, value);
        }

        public int Ratio
        {
            get => _ratio;
            set { if (SetField(ref _ratio, value)) OnPropertyChanged(nameof(Status)); }
        }

        public int TokenSortRatio
        {
            get => _tokenSortRatio;
            set { if (SetField(ref _tokenSortRatio, value)) OnPropertyChanged(nameof(Status)); }
        }

        public int TokenSetRatio
        {
            get => _tokenSetRatio;
            set { if (SetField(ref _tokenSetRatio, value)) OnPropertyChanged(nameof(Status)); }
        }

        public int PartialRatio
        {
            get => _partialRatio;
            set { if (SetField(ref _partialRatio, value)) OnPropertyChanged(nameof(Status)); }
        }

        public int WeightedRatio
        {
            get => _weightedRatio;
            set { if (SetField(ref _weightedRatio, value)) OnPropertyChanged(nameof(Status)); }
        }

        public int FinalScore
        {
            get => _finalScore;
            set { if (SetField(ref _finalScore, value)) OnPropertyChanged(nameof(Status)); }
        }

        public bool IsMatch
        {
            get => _isMatch;
            set { if (SetField(ref _isMatch, value)) OnPropertyChanged(nameof(Status)); }
        }

        public int Threshold
        {
            get => _threshold;
            set { if (SetField(ref _threshold, value)) OnPropertyChanged(nameof(Status)); }
        }

        public string Status =>
            IsMatch ? $"Match ({FinalScore}%, threshold {Threshold}%)"
                    : $"Não coincide ({FinalScore}%, threshold {Threshold}%)";

        /// <summary>
        /// Atualiza os campos com base no resultado (logradouro-only).
        /// </summary>
        public void UpdateFromResult(AddressComparisonResult r)
        {
            NormalizedBaseLogradouro = r.NormalizedBase ?? string.Empty;
            NormalizedReceivedLogradouro = r.NormalizedReceived ?? string.Empty;

            Ratio = r.Ratio;
            TokenSortRatio = r.TokenSortRatio;
            TokenSetRatio = r.TokenSetRatio;
            PartialRatio = r.PartialRatio;
            WeightedRatio = r.WeightedRatio;
            FinalScore = r.FinalScore;

            IsMatch = r.IsMatch;
            Threshold = r.Threshold;
        }

        public void ResetScores()
        {
            NormalizedBaseLogradouro = string.Empty;
            NormalizedReceivedLogradouro = string.Empty;

            Ratio = 0;
            TokenSortRatio = 0;
            TokenSetRatio = 0;
            PartialRatio = 0;
            WeightedRatio = 0;
            FinalScore = 0;
            IsMatch = false;

            OnPropertyChanged(nameof(Status));
        }
    }
}