using System.Net.Http.Json;
using SimpleCalendar.Models;


namespace SimpleCalendarWinformApp
{
    public partial class Form1 : Form
    {

        private readonly HttpClient _client = new HttpClient { BaseAddress = new Uri("http://localhost:5283/") };

        public Form1()
        {
            InitializeComponent();
            LoadTasks();
        }

        private async Task LoadTasks()
        {
            try
            {
                var tasks = await _client.GetFromJsonAsync<List<TaskItem>>("api/calendar");
                dgvTasks.DataSource = null;
                dgvTasks.DataSource = tasks;
            }
            catch (Exception)
            {
                System.Diagnostics.Debug.WriteLine("API ešte spí...");
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var newTask = new TaskItem
                {
                    Description = txtDescription.Text,
                    DueDate = dtpDueDate.Value
                };

                var response = await _client.PostAsJsonAsync("api/calendar", newTask);

                if (response.IsSuccessStatusCode)
                {
                    txtDescription.Clear();
                    await LoadTasks();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Chyba: {ex.Message}");
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTasks.SelectedRows.Count > 0)
            {
                var task = (TaskItem)dgvTasks.SelectedRows[0].DataBoundItem;
                var response = await _client.DeleteAsync($"api/calendar/{task.Id}");

                if (response.IsSuccessStatusCode)
                {
                    LoadTasks();
                }
                else
                {
                    MessageBox.Show("Chyba pri mazaní úlohy.");
                }
            }
        }
    }
}
