using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Assignment11._3Front
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        HttpClient client = new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
            client.BaseAddress = new Uri("http://localhost:5276/api/Cities");
        }

        private async void LoadData(object sender, RoutedEventArgs e)
        {
            var inventroy = await client.GetAsync(client.BaseAddress);
            if (inventroy.IsSuccessStatusCode)
            {
                var inventoryItems = inventroy.Content.ReadFromJsonAsync<List<City>>();


                CityDG.ItemsSource = await inventoryItems;
            }
            else
            {
                MessageBox.Show("Error Code" + inventroy.StatusCode + " : Message - " + inventroy.ReasonPhrase);
            }
        }
        private void AddData(object sender, RoutedEventArgs e)
        {
            using StringContent content = new(JsonSerializer.Serialize(new City
            {
                Id = 10,
                Name = "Name",
                Country = "USA",
                Population = 1500000

            }), System.Text.Encoding.UTF8, "application/json");

            using var response = client.PostAsync(client.BaseAddress, content).Result;
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Movie added successfully!");
            }
            else
            {
                MessageBox.Show("Error: " + response.StatusCode);
            }
        }
    }
}