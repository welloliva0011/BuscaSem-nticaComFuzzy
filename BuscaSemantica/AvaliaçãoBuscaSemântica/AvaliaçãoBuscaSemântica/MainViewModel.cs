using EnderecoMatcher.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;


namespace EnderecoMatcher.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly AddressComparisonService _service;
        private readonly Random _rnd = new Random();

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // Entradas
        private string _baseAddress = string.Empty;
        private string _receivedAddress = string.Empty;
        private int _threshold = 90;

        // Seleção
        private AddressRecord? _selectedRecord;

        // Resumo
        private int _totalMatches;
        private int _totalRecords;

        public ObservableCollection<AddressRecord> Records { get; } = new();

        public MainViewModel(AddressComparisonService service)
        {
            _service = service;

            EvaluateAddressCommand = new RelayCommand(_ => EvaluateAllWithEqualityCheck(), _ => CanEvaluateSelected());
            RecalculateAllCommand = new RelayCommand(_ => RecalculateAll(), _ => Records.Count > 0);

            // Observa mudanças na coleção para manter TotalRecords/TotalMatches atualizados
            Records.CollectionChanged += (s, e) => UpdateSummary();

            SeedRecords(50);
            UpdateSummary();
        }

        public RelayCommand EvaluateAddressCommand { get; }
        public RelayCommand RecalculateAllCommand { get; }

        public string BaseAddress
        {
            get => _baseAddress;
            set { _baseAddress = value; OnPropertyChanged(); EvaluateAddressCommand.RaiseCanExecuteChanged(); }
        }

        public string ReceivedAddress
        {
            get => _receivedAddress;
            set { _receivedAddress = value; OnPropertyChanged(); EvaluateAddressCommand.RaiseCanExecuteChanged(); }
        }

        public int Threshold
        {
            get => _threshold;
            set
            {
                _threshold = value;
                OnPropertyChanged();

                // ✅ Sempre recalcula todos quando o Threshold muda
                RecalculateAll();
            }
        }

        public int TotalMatches
        {
            get => _totalMatches;
            private set { _totalMatches = value; OnPropertyChanged(); }
        }

        public int TotalRecords
        {
            get => _totalRecords;
            private set { _totalRecords = value; OnPropertyChanged(); }
        }

        public AddressRecord? SelectedRecord
        {
            get => _selectedRecord;
            set { _selectedRecord = value; OnPropertyChanged(); }
        }

        public void LoadRecordForEdit(AddressRecord record)
        {
            SelectedRecord = record;
            BaseAddress = record.BaseAddress;
            ReceivedAddress = record.ReceivedAddress;
        }

        private bool CanEvaluateSelected()
            => !string.IsNullOrWhiteSpace(BaseAddress) && !string.IsNullOrWhiteSpace(ReceivedAddress);

        /// <summary>
        /// Atualiza o selecionado e percorre TODOS os registros comparando "raw",
        /// força 100% quando iguais, recalcula com Threshold e atualiza o resumo.
        /// </summary>
        private void EvaluateAllWithEqualityCheck()
        {
            if (SelectedRecord != null)
            {
                SelectedRecord.BaseAddress = BaseAddress;
                SelectedRecord.ReceivedAddress = ReceivedAddress;
            }

            foreach (var r in Records)
            {
                bool rawEqual = RawEquals(r.BaseAddress, r.ReceivedAddress);

                var result = _service.Compare(r.BaseAddress, r.ReceivedAddress, Threshold);

                if (rawEqual)
                {
                    // Endereços iguais antes da normalização → match total
                    result.Ratio = 100;
                    result.TokenSortRatio = 100;
                    result.TokenSetRatio = 100;
                    result.PartialRatio = 100;
                    result.WeightedRatio = 100;
                    result.FinalScore = 100;
                    result.IsMatch = true;
                }

                r.UpdateFromResult(result);
            }

            UpdateSummary();
        }

        /// <summary>
        /// Recalcula todos com Threshold atual e atualiza o resumo.
        /// </summary>
        private void RecalculateAll()
        {
            foreach (var r in Records)
            {
                var result = _service.Compare(r.BaseAddress, r.ReceivedAddress, Threshold);
                r.UpdateFromResult(result);
            }

            UpdateSummary();
        }

        private void UpdateSummary()
        {
            TotalRecords = Records.Count;
            TotalMatches = Records.Count(x => x.IsMatch);
        }

        private static bool RawEquals(string a, string b)
        {
            string s1 = CollapseSpaces(a).Trim();
            string s2 = CollapseSpaces(b).Trim();
            return string.Equals(s1, s2, StringComparison.OrdinalIgnoreCase);
        }

        private static string CollapseSpaces(string s)
            => Regex.Replace(s ?? string.Empty, @"\s+", " ");

        private void SeedRecords(int count)
        {
            string[] ruas = { "Rua das Flores", "Avenida Paulista", "Rua XV de Novembro", "Alameda Santos", "Praça da Sé", "Travessa dos Pinheiros", "Estrada do Alvarenga", "Rodovia dos Bandeirantes" };
            //string[] cidades = { "São Paulo/SP", "São Paulo", "Sao Paulo SP" };
            string[] variants = { "R.", "Rua", "Av.", "Avenida", "Al.", "Alameda", "Tv.", "Travessa" };

            for (int i = 0; i < count; i++)
            {
                var nomeBase = ruas[_rnd.Next(ruas.Length)];
                var nomeRec = ruas[_rnd.Next(ruas.Length)];
                int numeroBase = 50 + _rnd.Next(1, 500);
                //int numeroRec = _rnd.Next(0, 4) == 0 ? numeroBase + _rnd.Next(-1, 2) : numeroBase;

                var prefixBase = variants[_rnd.Next(variants.Length)];
                var prefixRec = variants[_rnd.Next(variants.Length)];

                //var cidadeBase = cidades[_rnd.Next(cidades.Length)];
                //var cidadeRec = cidades[_rnd.Next(cidades.Length)];

                var baseAddress = $"{prefixBase} {nomeBase}";
                var receivedAddress = $"{prefixRec} {nomeRec}";

                var r = new AddressRecord
                {
                    Id = i + 1,
                    BaseAddress = baseAddress,
                    ReceivedAddress = receivedAddress
                };

                var result = _service.Compare(r.BaseAddress, r.ReceivedAddress, Threshold);
                r.UpdateFromResult(result);

                Records.Add(r);
            }
        }
    }
}