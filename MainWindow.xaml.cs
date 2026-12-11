using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Text.Json;

namespace Diakok
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Diak> diakok = new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
        {
            try
            {
                string diakstring = File.ReadAllText("diakok.json");
                diakok = JsonSerializer.Deserialize<List<Diak>>(diakstring);
                DiakDataGrid.ItemsSource = diakok;
            }
            catch (Exception e)
            {
                MessageBox.Show($"Hiba történt a diákok betöltésekor: {e.Message}");
            }
        }
    }
}