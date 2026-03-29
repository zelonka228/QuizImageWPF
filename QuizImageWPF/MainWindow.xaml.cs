using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace QuizImageWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Random rnd = new Random();

        List<string> words = new List<string>();
        List<string> images = new List<string>();

        int currentIndex;

        public MainWindow()
        {
            InitializeComponent();

            var lines = File.ReadAllLines("data.txt");

            foreach (var line in lines)
            {
                var parts = line.Split('|');

                words.Add(parts[0]);
                images.Add(parts[1]);
            }

            NextWord();
        }

        void NextWord()
        {
            currentIndex = rnd.Next(words.Count);

            WordImage.Source = new BitmapImage(new Uri(images[currentIndex]));

            ResultLabel.Text = "";
            AnswerBox.Text = "";
        }

        void CheckAnswer()
        {
            string user = AnswerBox.Text.ToLower();
            string correct = words[currentIndex].ToLower();

            if (user == correct)
                ResultLabel.Text = "Верно!";
            else
                ResultLabel.Text = "Неправильно! " + correct;
        }

        private void Check_Click(object sender, RoutedEventArgs e)
        {
            CheckAnswer();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            NextWord();
        }
    }
}