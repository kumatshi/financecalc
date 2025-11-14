using System.Windows;

namespace WpfApp4
{
    public partial class MainWindow : Window
    {
      

        public MainWindow()
        {
            InitializeComponent();
        }

      

    
        public class ОбъектНедвижимости
        {
            public int Id { get; set; }
            public string Адрес { get; set; }
            public decimal Цена { get; set; }
            public decimal Площадь { get; set; }
            public bool ДоступенДляПросмотра { get; set; }
        }

        // Агент
        public class Агент
        {
            public int Id { get; set; }
            public string Имя { get; set; }
            public string Телефон { get; set; }
            public string Email { get; set; }
        }

        // Клиент
        public class Клиент
        {
            public int Id { get; set; }
            public string Имя { get; set; }
            public string Телефон { get; set; }
            public string Email { get; set; }
        }

        // Просмотр
        public class Просмотр
        {
            public int Id { get; set; }
            public int ОбъектId { get; set; }
            public int КлиентId { get; set; }
            public DateTime Дата { get; set; }
        }

        // Сделка
        public class Сделка
        {
            public int Id { get; set; }
            public int ОбъектId { get; set; }
            public int АгентId { get; set; }
            public int КлиентId { get; set; }
            public DateTime Дата { get; set; }
            public decimal Цена { get; set; }
        }

    }
}