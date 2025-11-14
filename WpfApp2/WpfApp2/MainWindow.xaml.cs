using System.Windows;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        private readonly DataAccess dataAccess = new DataAccess();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ДобавитьОбъект_Click(object sender, RoutedEventArgs e)
        {
            var объект = new ОбъектНедвижимости { Адрес = "г. Москва, ул. Ленина", Цена = 6000000, Площадь = 85, ДоступенДляПросмотра = true };
            dataAccess.ДобавитьОбъект(объект);
            MessageBox.Show("Объект добавлен!");
        }

        private void ДобавитьАгента_Click(object sender, RoutedEventArgs e)
        {
            var агент = new Агент { Имя = "Иван Иванов", Телефон = "1234567890", Email = "ivan@example.com" };
            dataAccess.ДобавитьАгента(агент);
            MessageBox.Show("Агент добавлен!");
        }

        private void СоздатьСделку_Click(object sender, RoutedEventArgs e)
        {
            var сделка = new Сделка { ОбъектId = 1, АгентId = 1, КлиентId = 1, Дата = DateTime.Now, Цена = 6500000 };
            dataAccess.СоздатьСделку(сделка);
            MessageBox.Show("Сделка создана!");
        }

        private void ОбновитьКлиента_Click(object sender, RoutedEventArgs e)
        {
            var клиент = new Клиент { Id = 1, Имя = "Петр Петров", Телефон = "0987654321", Email = "petr@example.com" };
            dataAccess.ОбновитьКлиента(клиент);
            MessageBox.Show("Информация о клиенте обновлена!");
        }

        private void ПоказатьОбъекты_Click(object sender, RoutedEventArgs e)
        {
            var объекты = dataAccess.ПолучитьДоступныеОбъекты();
            MessageBox.Show($"Найдено объектов: {объекты.Count}");
        }
    }
}