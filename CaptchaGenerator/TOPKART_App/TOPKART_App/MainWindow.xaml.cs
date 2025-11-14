using iTextSharp.text.pdf;
using iTextSharp.text;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Paragraph = iTextSharp.text.Paragraph;
using Microsoft.Win32;

namespace TOPKART_App
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ApplicationDbContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new ApplicationDbContext();

            tableComboBox.ItemsSource = new List<string>
        {
            "Roles", "Auths", "Users", "Warehouses", "Products", "Orders"
        };
        }

        //обработчик изменения выбора в ComboBox
        private void OnTableSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedTable = tableComboBox.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectedTable))
            {
                LoadDataForTable(selectedTable);
            }
        }

        //загружаем данные для выбранной таблицы
        private void LoadDataForTable(string tableName)
        {
            switch (tableName)
            {
                case "Users":
                    var users = _context.Users
                        .Include(u => u.Role)
                        .Include(u => u.Auth)
                        .Select(u => new
                        {
                            u.UserID,
                            u.FullName,
                            u.PhoneNumber,
                            u.Email,
                            RoleName = u.Role.RoleName,
                            Login = u.Auth.Login,
                            Password = u.Auth.Password
                        })
                        .ToList();
                    dataGrid.ItemsSource = users;
                    break;

                case "Roles":
                    var roles = _context.Roles
                        .Select(r => new
                        {
                            r.RoleID,
                            r.RoleName
                        })
                        .ToList();
                    dataGrid.ItemsSource = roles;
                    break;

                case "Products":
                    var products = _context.Products
                        .Include(p => p.Warehouse)
                        .Select(p => new
                        {
                            p.ProductID,
                            p.Name,
                            p.PricePerUnit,
                            WarehouseName = p.Warehouse.Name
                        })
                        .ToList();
                    dataGrid.ItemsSource = products;
                    break;

                case "Warehouses":
                    var warehouses = _context.Warehouses
                        .Select(w => new
                        {
                            w.WarehouseID,
                            w.Name,
                            w.Location
                        })
                        .ToList();
                    dataGrid.ItemsSource = warehouses;
                    break;

                case "Orders":
                    var orders = _context.Orders
                        .Include(o => o.User)
                        .Include(o => o.Product)
                        .Select(o => new
                        {
                            o.OrderID,
                            o.OrderDate,
                            o.Quantity,
                            o.TotalPrice,
                            UserFullName = o.User.FullName,
                            ProductName = o.Product.Name
                        })
                        .ToList();
                    dataGrid.ItemsSource = orders;
                    break;

                case "Auths":
                    var auths = _context.Auths
                        .Select(a => new
                        {
                            a.AuthID,
                            a.Login,
                            a.Password
                        })
                        .ToList();
                    dataGrid.ItemsSource = auths;
                    break;

                default:
                    dataGrid.ItemsSource = null;
                    break;
            }
        }


        //обработчик ввода текста в TextBox для фильтрации
        private void OnFilterTextChanged(object sender, System.Windows.Input.KeyEventArgs e)
        {
            string filterText = filterTextBox.Text.ToLower();
            string selectedTable = tableComboBox.SelectedItem as string;

            if (string.IsNullOrEmpty(filterText) || string.IsNullOrEmpty(selectedTable))
                return;

            switch (selectedTable)
            {
                case "Roles":
                    var filteredRoles = _context.Roles
                        .Where(r => r.RoleName.ToLower().Contains(filterText))
                        .ToList();
                    dataGrid.ItemsSource = filteredRoles;
                    break;

                case "Auths":
                    var filteredAuths = _context.Auths
                        .Where(a => a.Login.ToLower().Contains(filterText))
                        .ToList();
                    dataGrid.ItemsSource = filteredAuths;
                    break;

                case "Users":
                    var filteredUsers = _context.Users
                        .Include(u => u.Role)
                        .Include(u => u.Auth)
                        .Where(u => u.FullName.ToLower().Contains(filterText) ||
                                    u.PhoneNumber.Contains(filterText) ||
                                    u.Email.ToLower().Contains(filterText) ||
                                    u.Role.RoleName.ToLower().Contains(filterText) ||
                                    u.Auth.Login.ToLower().Contains(filterText))
                        .Select(u => new
                        {
                            u.UserID,
                            u.FullName,
                            u.PhoneNumber,
                            u.Email,
                            RoleName = u.Role.RoleName,
                            Login = u.Auth.Login,
                            Password = u.Auth.Password
                        })
                        .ToList();
                    dataGrid.ItemsSource = filteredUsers;
                    break;

                case "Warehouses":
                    var filteredWarehouses = _context.Warehouses
                        .Where(w => w.Name.ToLower().Contains(filterText) ||
                                    w.Location.ToLower().Contains(filterText))
                        .ToList();
                    dataGrid.ItemsSource = filteredWarehouses;
                    break;

                case "Products":
                    var filteredProducts = _context.Products
                        .Where(p => p.Name.ToLower().Contains(filterText) ||
                                    p.PricePerUnit.ToString().Contains(filterText))
                        .ToList();
                    dataGrid.ItemsSource = filteredProducts;
                    break;

                case "Orders":
                    var filteredOrders = _context.Orders
                        .Where(o => o.OrderDate.ToString().Contains(filterText) ||
                                    o.TotalPrice.ToString().Contains(filterText))
                        .ToList();
                    dataGrid.ItemsSource = filteredOrders;
                    break;

                default:
                    dataGrid.ItemsSource = null;
                    break;
            }
        }
        public void GeneratePdfReport()
        {
            var users = _context.Users
                .Include(u => u.Role)
                .Include(u => u.Auth)
                .Select(u => new
                {
                    u.UserID,
                    u.FullName,
                    u.PhoneNumber,
                    u.Email,
                    RoleName = u.Role.RoleName,
                    Login = u.Auth.Login,
                    Password = u.Auth.Password
                })
                .ToList();

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                FileName = "UsersReport.pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                string filePath = saveFileDialog.FileName;

                Document document = new Document(PageSize.A4);

                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));

                document.Open();

                BaseFont baseFont = BaseFont.CreateFont("c:\\windows\\fonts\\arial.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                Font titleFont = new Font(baseFont, 16, Font.BOLD);
                Font dateFont = new Font(baseFont, 12, Font.NORMAL);
                Font headerFont = new Font(baseFont, 10, Font.BOLD);
                Font bodyFont = new Font(baseFont, 10, Font.NORMAL);

                document.Add(new Paragraph("Таблица Пользователей ООО \"ТОПКАРТ\"", titleFont));
                document.Add(new Paragraph($"Дата создания отчета: {DateTime.Now:dd.MM.yyyy HH:mm:ss}", dateFont));
                document.Add(new Paragraph(" "));

                PdfPTable table = new PdfPTable(7);
                table.WidthPercentage = 100;

                AddCell(table, "UserID", headerFont);
                AddCell(table, "ФИО", headerFont);
                AddCell(table, "Телефон", headerFont);
                AddCell(table, "Email", headerFont);
                AddCell(table, "Роль", headerFont);
                AddCell(table, "Логин", headerFont);
                AddCell(table, "Пароль", headerFont);

                foreach (var user in users)
                {
                    AddCell(table, user.UserID.ToString(), bodyFont);
                    AddCell(table, user.FullName, bodyFont);
                    AddCell(table, user.PhoneNumber, bodyFont);
                    AddCell(table, user.Email, bodyFont);
                    AddCell(table, user.RoleName, bodyFont);
                    AddCell(table, user.Login, bodyFont);
                    AddCell(table, user.Password, bodyFont);
                }

                document.Add(table);

                document.Close();

                MessageBox.Show($"Отчет успешно сгенерирован: {filePath}");
            }
        }
        private void AddCell(PdfPTable table, string text, Font font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                Padding = 5
            };
            table.AddCell(cell);
        }

        private void GeneratePDFbutton_Click(object sender, RoutedEventArgs e)
        {
            GeneratePdfReport();
        }

        private void ConnectWithDeveloper_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Чтобы связаться с разработчком, напишите в телеграмм: @retexav");
        }
    }
}