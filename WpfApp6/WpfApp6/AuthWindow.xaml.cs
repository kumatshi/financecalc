using System;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Interop;
using System.Windows.Controls;
using System.Windows.Media;
using WpfApp6;

namespace WpfApp6
{
    /// <summary>
    /// Логика взаимодействия для AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        private readonly ApplicationContext _context;
        private int _failedAttempts = 0;
        private string _captchaCode;

        public AuthWindow()
        {
            InitializeComponent();
            _context = new ApplicationContext();
            _context.Database.EnsureCreated();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text;
            string password = PasswordBox.Password;

            if (_failedAttempts >= 3)
            {
                if (CaptchaTextBox.Text != _captchaCode)
                {
                    MessageBox.Show("Неверная капча");
                    return;
                }
            }

            var auth = _context.Auths.FirstOrDefault(a => a.Login == login && a.Password == password);

            if (auth != null)
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                _failedAttempts++;
                MessageBox.Show("Неверный логин или пароль");

                if (_failedAttempts >= 3)
                {
                    ShowCaptcha();
                }
            }
        }

        private void ShowCaptcha()
        {
            _captchaCode = CaptchaGenerator.GenerateCaptchaCode();
            var captchaImage = CaptchaGenerator.GenerateCaptchaImage(_captchaCode);

            using (var ms = new MemoryStream(captchaImage))
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.StreamSource = ms;
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                CaptchaImage.Source = bitmap;
            }

            CaptchaPanel.Visibility = Visibility.Visible;
        }
    }
    public static class CaptchaGenerator
    {
        private static Random _random = new Random();

        public static string GenerateCaptchaCode(int minLength = 4, int maxLength = 7)
        {
            int length = _random.Next(minLength, maxLength + 1);
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var captchaCode = new char[length];
            for (int i = 0; i < length; i++)
            {
                captchaCode[i] = chars[_random.Next(chars.Length)];
            }
            return new string(captchaCode);
        }

        public static byte[] GenerateCaptchaImage(string captchaCode)
        {
            int width = captchaCode.Length * 30;
            int height = 50;

            using (Bitmap bitmap = new Bitmap(width, height))
            using (Graphics g = Graphics.FromImage(bitmap))
            using (MemoryStream ms = new MemoryStream())
            {
                g.Clear(Color.White);

                AddNoise(g, width, height);

                DrawCaptchaText(g, captchaCode, width, height);

                bitmap.Save(ms, ImageFormat.Png);

                return ms.ToArray();
            }
        }

        private static void AddNoise(Graphics g, int width, int height)
        {
            for (int i = 0; i < 100; i++)
            {
                int x = _random.Next(width);
                int y = _random.Next(height);
                g.DrawRectangle(Pens.Gray, x, y, 1, 1);
            }

            for (int i = 0; i < 10; i++)
            {
                int x1 = _random.Next(width);
                int y1 = _random.Next(height);
                int x2 = _random.Next(width);
                int y2 = _random.Next(height);
                g.DrawLine(Pens.Gray, x1, y1, x2, y2);
            }
        }
        private static void DrawCaptchaText(Graphics g, string captchaCode, int width, int height)
        {
            string[] fontNames = { "Arial", "Verdana", "Times New Roman", "Georgia" };
            Color[] colors = { Color.Black, Color.Red, Color.Blue, Color.Green, Color.Orange };

            for (int i = 0; i < captchaCode.Length; i++)
            {
                int fontSize = _random.Next(20, 35);
                float angle = _random.Next(-30, 30);
                var font = new Font(fontNames[_random.Next(fontNames.Length)], fontSize);
                var brush = new SolidBrush(colors[_random.Next(colors.Length)]);
                var point = new PointF(i * 30, _random.Next(0, height / 2));

                g.TranslateTransform(point.X, point.Y);
                g.RotateTransform(angle);
                g.DrawString(captchaCode[i].ToString(), font, brush, 0, 0);
                g.RotateTransform(-angle);
                g.TranslateTransform(-point.X, -point.Y);
            }
        }
    }
}

