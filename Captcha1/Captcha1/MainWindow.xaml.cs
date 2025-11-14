using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Captcha1
{
    public partial class MainWindow : Window
    {
        private Random _random = new Random();
        private string _captchaDirectory = "Captchas";

        public MainWindow()
        {
            InitializeComponent();
           
            if (!Directory.Exists(_captchaDirectory))
            {
                Directory.CreateDirectory(_captchaDirectory);
            }
            GenerateCaptcha(null, null); 
        }

        private void GenerateCaptcha(object sender, RoutedEventArgs e)
        {
            
            int width = 350;
            int height = 100;
            WriteableBitmap bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Pbgra32, null);

           
            DrawingVisual visual = new DrawingVisual();
            using (DrawingContext dc = visual.RenderOpen())
            {
                dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, width, height));

                
                for (int i = 0; i < 1000; i++)
                {
                    byte r = (byte)_random.Next(256);
                    byte g = (byte)_random.Next(256);
                    byte b = (byte)_random.Next(256);
                    Color color = Color.FromRgb(r, g, b);

                    double x = _random.Next(width);
                    double y = _random.Next(height);
                    dc.DrawEllipse(new SolidColorBrush(color), null, new Point(x, y), 1, 1);
                }

                
                string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
                int textLength = _random.Next(4, 8);
                char[] captchaText = new char[textLength];
                for (int i = 0; i < textLength; i++)
                {
                    captchaText[i] = characters[_random.Next(characters.Length)];
                }
                string text = new string(captchaText);

                
                for (int i = 0; i < text.Length; i++)
                {
                    int fontSize = _random.Next(24, 40);
                    Typeface typeface = new Typeface("Arial");
                    Brush textBrush = new SolidColorBrush(Color.FromRgb((byte)_random.Next(256), (byte)_random.Next(256), (byte)_random.Next(256)));

                    FormattedText formattedText = new FormattedText(
                        text[i].ToString(),
                        System.Globalization.CultureInfo.InvariantCulture,
                        FlowDirection.LeftToRight,
                        typeface,
                        fontSize,
                        textBrush,
                        1.0);

                    
                    double xPosition = 30 + (i * 40) + _random.Next(-5, 5);
                    double yPosition = height / 4 + _random.Next(-10, 10);
                    double angle = _random.Next(-30, 30);

                    dc.PushTransform(new RotateTransform(angle, xPosition, yPosition));
                    dc.DrawText(formattedText, new Point(xPosition, yPosition));
                    dc.Pop();
                }

                
                for (int i = 0; i < 5; i++)
                {
                    Pen linePen = new Pen(new SolidColorBrush(Color.FromRgb((byte)_random.Next(256), (byte)_random.Next(256), (byte)_random.Next(256))), 2);
                    double x1 = _random.Next(width);
                    double y1 = _random.Next(height);
                    double x2 = _random.Next(width);
                    double y2 = _random.Next(height);
                    dc.DrawLine(linePen, new Point(x1, y1), new Point(x2, y2));
                }
            }

            
            RenderTargetBitmap renderBitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            renderBitmap.Render(visual);

            
            CaptchaImage.Source = renderBitmap;

            
            SaveCaptchaImage(renderBitmap);
        }

        private void SaveCaptchaImage(RenderTargetBitmap bitmap)
        {
            
            string filename = $"{DateTime.Now:yyyyMMdd_HHmmssfff}.png";
            string filePath = Path.Combine(_captchaDirectory, filename);

            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));

            using (FileStream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                encoder.Save(stream);
            }

            MessageBox.Show($"капча сохранилась в  {filename} в {Path.GetFullPath(_captchaDirectory)} .", "капча сохраненена в png");
        }
    }
}
