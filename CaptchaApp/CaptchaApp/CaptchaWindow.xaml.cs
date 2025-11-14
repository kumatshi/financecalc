using System;
using System.Windows;

namespace CaptchaApp
{
    public partial class CaptchaWindow : Window
    {
        private string captchaText;

        public CaptchaWindow()
        {
            InitializeComponent();
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            captchaText = GenerateRandomText();
            CaptchaText.Text = captchaText;
        }

        private string GenerateRandomText()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random rand = new Random();
            int length = rand.Next(4, 8); // Длина от 4 до 7 символов
            char[] captcha = new char[length];
            for (int i = 0; i < length; i++)
                captcha[i] = chars[rand.Next(chars.Length)];
            return new string(captcha);
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            if (CaptchaInput.Text == captchaText)
            {
                MessageBox.Show("Captcha verified successfully.");
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Captcha verification failed.");
                GenerateCaptcha(); // Новая капча, если ввод неверен
            }
        }
    }
}
