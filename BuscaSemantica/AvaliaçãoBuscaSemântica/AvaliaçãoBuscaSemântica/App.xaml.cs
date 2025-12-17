
using System.Windows;
using EnderecoMatcher.ViewModels;

namespace EnderecoMatcher
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var normalizer = new AddressNormalizer();
            var service = new AddressComparisonService(normalizer);
            var vm = new MainViewModel(service);

            //var window = new MainWindow { DataContext = vm };
            //window.Show();
        }
    }
}
