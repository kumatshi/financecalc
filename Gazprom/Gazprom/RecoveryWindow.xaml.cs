using System;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Windows;

namespace Gazprom
{
    public partial class RecoveryWindow : Window
    {
        private string _verificationCode;

        public RecoveryWindow()
        {
            InitializeComponent();
        }

      

      

        // Метод для хэширования пароля
        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                var builder = new System.Text.StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}
