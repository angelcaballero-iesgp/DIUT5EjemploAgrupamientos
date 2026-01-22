using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace DIUT5EjemploAgrupamientos
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            QuestPDF.Settings.License = LicenseType.Community;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                // Inicializa WebView2 (solo la primera vez)
                await webView.EnsureCoreWebView2Async(null);

                // Datos de ejemplo (tus vendedores)
                var datos = new List<Vendedor>
{
    new() { DNI = "00000001A", FirstName = "Guillermo", LastName = "Nigote", City = "Valdepeñas" },
    new() { DNI = "00000002B", FirstName = "Marcia", LastName = "Ana", City = "Valdepeñas" },
    new() { DNI = "00000003C", FirstName = "Luz", LastName = "Rojas", City = "Ciudad Real" },
};
                var document = new InformeVendedoresPorCiudad(datos);
                string pdfFileName = "vendedores_por_ciudad.pdf";

                // Me lo genera en la carpeta del ejecutable
                document.GeneratePdf(pdfFileName);

                // Obtiene la ruta completa
                string pdfFullPath = Path.GetFullPath(pdfFileName);

                if (!File.Exists(pdfFullPath))
                {
                    throw new FileNotFoundException("No se encuentra el PDF generado", pdfFullPath);
                }

                var pdfUri = new Uri(pdfFullPath);
                // Lo mostramos en el WebView2
                webView.CoreWebView2.Navigate(pdfUri.AbsoluteUri);
                // Lo abrimos directamente con la aplicación por defecto del sistema
                //Process.Start(new ProcessStartInfo(pdfUri.AbsoluteUri) { UseShellExecute = true });
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}