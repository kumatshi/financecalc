using System;
using System.Windows;
using System.Windows.Media.Imaging;
using QRCoder;
using System.Drawing; 
using System.IO;
using QRCoder.Xaml;
using System.Windows.Media;

namespace qr
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void GenerateQRCode(object sender, RoutedEventArgs e)
        {
            
            string text = InputTextBox.Text;

            
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.H);

           
            XamlQRCode qrCode = new XamlQRCode(qrCodeData);

            
            DrawingImage qrCodeAsXaml = qrCode.GetGraphic(20);

            
            QrCodeImage.Source = qrCodeAsXaml;
        }
    }
}
