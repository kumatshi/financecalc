using System.Windows;

namespace AIApp
{
    public partial class MainWindow : Window
    {
        private readonly TextAnalyzer _textAnalyzer;

        public MainWindow()
        {
            InitializeComponent();
            _textAnalyzer = new TextAnalyzer();
        }

        private void AnalyzeButton_Click(object sender, RoutedEventArgs e)
        {
            var input = InputTextBox.Text;
            if (!string.IsNullOrWhiteSpace(input))
            {
                var result = _textAnalyzer.Predict(input);
                ResultTextBlock.Text = $"Analysis Result: {result}";
            }
            else
            {
                ResultTextBlock.Text = "Please enter some text.";
            }
        }
    }
}
