using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace Notepad
{
    public partial class MainWindow : Window
    {
        private SStack<string> undoStack = new SStack<string>();
        private SStack<string> redoStack = new SStack<string>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void FixButton_Click(object sender, RoutedEventArgs e)
        {
            undoStack.Push(new TextRange(MainTextBox.Document.ContentStart, MainTextBox.Document.ContentEnd).Text);
            redoStack = new SStack<string>(); 
        }

        private void UndoButton_Click(object sender, RoutedEventArgs e)
        {
            if (!undoStack.IsEmpty)
            {
                string currentState = new TextRange(MainTextBox.Document.ContentStart, MainTextBox.Document.ContentEnd).Text;
                redoStack.Push(currentState); 
                string previousState = undoStack.Pop();
                MainTextBox.Document.Blocks.Clear();
                MainTextBox.AppendText(previousState);
            }
        }

        private void BoldButton_Click(object sender, RoutedEventArgs e)
        {
            ToggleTextWeight(FontWeights.Bold);
        }

        private void ItalicButton_Click(object sender, RoutedEventArgs e)
        {
            ToggleTextStyle(FontStyles.Italic);
        }

        private void UnderlineButton_Click(object sender, RoutedEventArgs e)
        {
            TextRange range = new TextRange(MainTextBox.Selection.Start, MainTextBox.Selection.End);
            if (!string.IsNullOrWhiteSpace(range.Text))
            {
                object currentDecorations = range.GetPropertyValue(Inline.TextDecorationsProperty);
                if (currentDecorations == DependencyProperty.UnsetValue || currentDecorations == null || currentDecorations != TextDecorations.Underline)
                    range.ApplyPropertyValue(Inline.TextDecorationsProperty, TextDecorations.Underline);
                else
                    range.ApplyPropertyValue(Inline.TextDecorationsProperty, null);
            }
        }

        private void ToggleTextWeight(FontWeight weight)
        {
            TextRange range = new TextRange(MainTextBox.Selection.Start, MainTextBox.Selection.End);
            if (!string.IsNullOrWhiteSpace(range.Text))
            {
                object currentWeight = range.GetPropertyValue(TextElement.FontWeightProperty);
                if (currentWeight is FontWeight fw && fw == weight)
                    range.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Normal);
                else
                    range.ApplyPropertyValue(TextElement.FontWeightProperty, weight);
            }
        }

        private void ToggleTextStyle(FontStyle style)
        {
            TextRange range = new TextRange(MainTextBox.Selection.Start, MainTextBox.Selection.End);
            if (!string.IsNullOrWhiteSpace(range.Text))
            {
                object currentStyle = range.GetPropertyValue(TextElement.FontStyleProperty);
                if (currentStyle is FontStyle fs && fs == style)
                    range.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Normal);
                else
                    range.ApplyPropertyValue(TextElement.FontStyleProperty, style);
            }
        }
    }

    public class SStack<T>
    {
        private Node<T> _top;
        public bool IsEmpty => _top == null;

        public void Push(T item)
        {
            var newNode = new Node<T>(item) { Previous = _top };
            _top = newNode;
        }

        public T Pop()
        {
            if (IsEmpty) throw new InvalidOperationException("Stack is empty");
            T value = _top.Value;
            _top = _top.Previous;
            return value;
        }
    }

    public class Node<T>
    {
        public T Value { get; set; }
        public Node<T> Previous { get; set; }

        public Node(T value)
        {
            Value = value;
        }
    }
}
