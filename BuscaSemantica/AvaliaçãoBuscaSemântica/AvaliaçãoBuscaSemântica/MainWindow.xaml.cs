
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using EnderecoMatcher.ViewModels;

namespace EnderecoMatcher
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Injeção simples de dependências
            var normalizer = new AddressNormalizer();
            var service = new AddressComparisonService(normalizer);
            DataContext = new MainViewModel(service);
        }

        // Disparado ao alterar a seleção do DataGrid: carrega a linha para edição nos campos de Entrada
        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is MainViewModel vm && vm.SelectedRecord != null)
            {
                vm.LoadRecordForEdit(vm.SelectedRecord);
            }
        }

        // Disparado ao dar duplo clique em uma linha: também carrega para edição (mesmo comportamento)
        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is MainViewModel vm && vm.SelectedRecord != null)
            {
                vm.LoadRecordForEdit(vm.SelectedRecord);
            }
        }
    }
}