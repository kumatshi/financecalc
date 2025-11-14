using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ChatApp
{
    public partial class MainWindow : Window
    {
        private const string ApiUrl = "https://api.openai.com/v1/completions"; // Замените на URL API вашей модели
        private const string ApiKey = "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"; // Вставьте ваш ключ API

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void SendMessage_Click(object sender, RoutedEventArgs e)
        {
            string userMessage = UserInput.Text.Trim();
            if (string.IsNullOrEmpty(userMessage))
            {
                return;
            }

            // Добавляем сообщение пользователя в историю
            AddMessage("Вы: " + userMessage);

            // Очищаем поле ввода
            UserInput.Clear();

            // Получаем ответ ИИ
            string aiResponse = await GetAIResponse(userMessage);

            // Добавляем ответ ИИ в историю
            AddMessage("ИИ: " + aiResponse);
        }

        private void AddMessage(string message)
        {
            ChatHistory.Children.Add(new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(5)
            });
        }

        private async Task<string> GetAIResponse(string userMessage)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {ApiKey}");

                    var requestData = new
                    {
                        model = "text-davinci-003", // Замените на используемую модель
                        prompt = userMessage,
                        max_tokens = 150
                    };

                    string jsonData = System.Text.Json.JsonSerializer.Serialize(requestData);

                    HttpResponseMessage response = await client.PostAsync(ApiUrl,
                        new StringContent(jsonData, Encoding.UTF8, "application/json"));

                    response.EnsureSuccessStatusCode();

                    string responseContent = await response.Content.ReadAsStringAsync();

                    // Распарсим ответ
                    var aiResponse = System.Text.Json.JsonDocument.Parse(responseContent);
                    string result = aiResponse.RootElement.GetProperty("choices")[0].GetProperty("text").GetString();

                    return result.Trim();
                }
            }
            catch (Exception ex)
            {
                return "Ошибка при подключении к API: " + ex.Message;
            }
        }
    }
}
