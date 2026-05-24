using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;

namespace SurveyFormWpf
{
    public partial class MainWindow : Window
    {
        // Масив питань для опитування.
        private readonly string[] questions =
        {
            "Як вас звати?",
            "Скільки вам років?",
            "Якою операційною системою ви користуєтесь?",
            "Що вам подобається у графічних застосунках?",
            "Які побажання ви маєте щодо покращення програми?"
        };

        // Список відповідей користувача.
        private readonly List<string> answers = new List<string>();

        // Індекс поточного питання.
        private int currentQuestionIndex = 0;

        public MainWindow()
        {
            InitializeComponent();
            ShowCurrentQuestion();
        }

        private void ShowCurrentQuestion()
        {
            // Виведення поточного питання на екран.
            QuestionTextBlock.Text = $"Питання {currentQuestionIndex + 1} з {questions.Length}: {questions[currentQuestionIndex]}";

            // Очищення текстового поля.
            AnswerTextBox.Clear();
            AnswerTextBox.Focus();

            // Зміна тексту кнопки для останнього питання.
            if (currentQuestionIndex == questions.Length - 1)
            {
                NextButton.Content = "Зберегти";
            }
            else
            {
                NextButton.Content = "Далі";
            }
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            string userAnswer = AnswerTextBox.Text.Trim();

            // Перевірка на порожню відповідь.
            if (string.IsNullOrWhiteSpace(userAnswer))
            {
                MessageBox.Show(
                    "Будь ласка, введіть відповідь перед переходом далі.",
                    "Помилка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );

                return;
            }

            // Додавання відповіді до списку.
            answers.Add($"{questions[currentQuestionIndex]}: {userAnswer}");

            // Якщо питання останнє, записуємо відповіді у файл.
            if (currentQuestionIndex == questions.Length - 1)
            {
                SaveAnswersToFile();
                ResetSurvey();
            }
            else
            {
                currentQuestionIndex++;
                ShowCurrentQuestion();
            }
        }

        private void SaveAnswersToFile()
        {
            // Отримання шляху до папки "Документи".
            string documentsFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string filePath = Path.Combine(documentsFolder, "survey_answers.txt");

            // Збереження відповідей у текстовий файл.
            using (StreamWriter writer = new StreamWriter(filePath, true, Encoding.UTF8))
            {
                writer.WriteLine("Дата проходження опитування: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                writer.WriteLine();

                foreach (string answer in answers)
                {
                    writer.WriteLine(answer);
                }

                writer.WriteLine(new string('-', 60));
                writer.WriteLine();
            }

            MessageBox.Show(
                "Відповіді успішно збережено у файл:\n" + filePath,
                "Збереження виконано",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        private void ResetSurvey()
        {
            // Повернення програми до початкового стану.
            answers.Clear();
            currentQuestionIndex = 0;
            ShowCurrentQuestion();
        }
    }
}