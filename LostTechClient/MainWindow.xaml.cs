using LostTechClient.Models;
using System.Globalization;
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

namespace LostTechClient
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly HttpClient client = new()
        {
            BaseAddress = new Uri("http://localhost:5000/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        public MainWindow()
        {
            InitializeComponent();

            client.DefaultRequestHeaders.Add("X-Student-Id", "student14");
        }


         private async void All_Click(object sender, RoutedEventArgs e)
        {
            var response = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>
                ("api/equipment");

            if (response.Success == false)
            {
                MessageBox.Show(response.Message);
                return;
            }

            EquipmentGrid.ItemsSource = response.Data;
            StatusText.Text = "Получено записей: " + response.Data.Count;

            var category = await client.GetFromJsonAsync<ApiResponse<List<string>>>
                ("api/categories");

            CategoryBox.ItemsSource = category.Data;

        }

        private async void Available_Click(object sender, RoutedEventArgs e)
        {
            var response = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>
                ("api/equipment/available");

            if (response.Success == false)
            {
                MessageBox.Show(response.Message);
                return;
            }

            EquipmentGrid.ItemsSource = response.Data;
            StatusText.Text = "Получено записей: " + response.Data.Count;
        }
        private async void Rented_Click(object sender, RoutedEventArgs e)
        {
            var response = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>
                ("api/equipment/rented");

            if (response.Success == false)
            {
                MessageBox.Show(response.Message);
                return;
            }

            EquipmentGrid.ItemsSource = response.Data;
            StatusText.Text = "Получено записей: " + response.Data.Count;
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            string? category = CategoryBox.SelectedItem?.ToString() ?? CategoryBox.Text;

            if (string.IsNullOrWhiteSpace(category))
            {
                StatusText.Text = "Выберите или введите категорию";
                return;
            }
            string encodedCategory = Uri.EscapeDataString(category.Trim());

            var response = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>
                ($"api/equipment/search?category={encodedCategory}");

            if (response.Success == false)
            {
                MessageBox.Show(response.Message);
                return;
            }

            EquipmentGrid.ItemsSource = response.Data;
            StatusText.Text = "Получено записей: " + response.Data.Count;


        }

        private async void Filter_Click(object sender, RoutedEventArgs e)
        {

            int price = Convert.ToInt32(PriceBox.Text);
            

            var response = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>
                ($"api/equipment/filter?maxPrice={price}");

            if (response.Success == false)
            {
                MessageBox.Show(response.Message);
                return;
            }

            EquipmentGrid.ItemsSource = response.Data;
            StatusText.Text = "Получено записей: " + response.Data.Count;

        }
        

        private async void Details_Click(object sender, RoutedEventArgs e)
        {
            var selected = EquipmentGrid.SelectedItem as Equipment;
            if (selected == null)
                return;

            var result = await client.GetFromJsonAsync<ApiResponse<Equipment>>($"api/equipment/{selected.Id}");

            var item = result.Data;
            MessageBox.Show($"Название: {item.Title}\nОписание: {item.Description}\nЦена: {item.PricePerDay}");
        }

        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            Equipment eq = new Equipment();
            eq.Title = TitleInput.Text;
            eq.Category = CategoryInput.Text;
            eq.SerialNumber = SerialInput.Text;
            eq.PricePerDay = Convert.ToInt32(PriceInput.Text);
            eq.Description = DescriptionInput.Text;

            var response = await client.PostAsJsonAsync("api/equipment", eq);

            var rezult = await response.Content.ReadFromJsonAsync<ApiResponse<Equipment>>();
            if (rezult.Success == false)
            {
                MessageBox.Show(rezult.Message);
                return;
            }
            MessageBox.Show(rezult.Message);


        }

        private async void Edit_Click(object sender, RoutedEventArgs e)
        {
            Equipment eq = new Equipment();
            eq.Title = TitleInput.Text;
            eq.Category = CategoryInput.Text;
            eq.SerialNumber = SerialInput.Text;
            eq.PricePerDay = Convert.ToInt32(PriceInput.Text);
            eq.Description = DescriptionInput.Text;

            if (EquipmentGrid.SelectedItem is Equipment equipment)
            {
                var response = await client.PutAsJsonAsync($"api/equipment/{equipment.Id}", eq);

                var rezult = await response.Content.ReadFromJsonAsync<ApiResponse<Equipment>>();
                if (rezult.Success == false)
                {
                    MessageBox.Show(rezult.Message);
                    return;
                }
                MessageBox.Show(rezult.Message);
            }

            
            var response2 = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>
               ("api/equipment");

            if (response2.Success == false)
            {
                MessageBox.Show(response2.Message);
                return;
            }

            EquipmentGrid.ItemsSource = response2.Data;
            StatusText.Text = "Получено записей: " + response2.Data.Count;




        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (EquipmentGrid.SelectedItem is Equipment eq)
            {
                var response = await client.DeleteAsync($"api/equipment/{eq.Id}");

                var result = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();

                MessageBox.Show(result.Message);
                if (result.Success == false)
                    return;

                var response2 = await client.GetFromJsonAsync<ApiResponse<List<Equipment>>>
                ("api/equipment");

                if (response2.Success == false)
                {
                    MessageBox.Show(response2.Message);
                    return;
                }

                EquipmentGrid.ItemsSource = response2.Data;
                StatusText.Text = "Получено записей: " + response2.Data.Count;

            }
        }

        private void EquipmentGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EquipmentGrid.SelectedItem is Equipment eq)
            {
                TitleInput.Text = eq.Title;
                CategoryInput.Text = eq.Category;
                SerialInput.Text = eq.SerialNumber;
                PriceInput.Text = eq.PricePerDay.ToString();
                DescriptionInput.Text = eq.Description;
            }
        }
    }


}