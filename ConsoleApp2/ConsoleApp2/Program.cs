using System;
using System.Drawing;
using System.Drawing.Drawing2D;

class CaptchaGenerator
{
    static void Main()
    {
        // Generate CAPTCHA image and save
        GenerateCaptcha("captcha.png");
        Console.WriteLine("CAPTCHA generated and saved as captcha.png");
    }

    static void GenerateCaptcha(string filePath)
    {
        // Initialize random generator
        Random random = new Random();

        // Random text length between 4 and 7
        int textLength = random.Next(4, 8);
        string characters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        char[] captchaText = new char[textLength];
        for (int i = 0; i < textLength; i++)
        {
            captchaText[i] = characters[random.Next(characters.Length)];
        }
        string text = new string(captchaText);

        // Image dimensions
        int width = 250;
        int height = 100;
        Bitmap bitmap = new Bitmap(width, height);
        Graphics graphics = Graphics.FromImage(bitmap);

        // Background with noise
        graphics.Clear(Color.White);
        for (int i = 0; i < 1000; i++)
        {
            int x = random.Next(width);
            int y = random.Next(height);
            bitmap.SetPixel(x, y, Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)));
        }

        // Draw text with random properties
        using (FontFamily fontFamily = new FontFamily("Arial"))
        {
            for (int i = 0; i < text.Length; i++)
            {
                int fontSize = random.Next(24, 40); // Random font size
                Font font = new Font(fontFamily, fontSize, FontStyle.Bold);
                Color textColor = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));
                Brush brush = new SolidBrush(textColor);

                // Random position and rotation
                float xPosition = 30 + (i * 30) + random.Next(-5, 5);
                float yPosition = height / 4 + random.Next(-10, 10);
                float angle = random.Next(-30, 30);

                // Rotate and draw character
                graphics.TranslateTransform(xPosition, yPosition);
                graphics.RotateTransform(angle);
                graphics.DrawString(text[i].ToString(), font, brush, 0, 0);
                graphics.ResetTransform();
            }
        }

        // Draw random lines
        for (int i = 0; i < 5; i++)
        {
            Pen linePen = new Pen(Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)), 2);
            int x1 = random.Next(width);
            int y1 = random.Next(height);
            int x2 = random.Next(width);
            int y2 = random.Next(height);
            graphics.DrawLine(linePen, x1, y1, x2, y2);
        }

        // Save the image
        bitmap.Save(filePath);
        graphics.Dispose();
        bitmap.Dispose();
    }
}
