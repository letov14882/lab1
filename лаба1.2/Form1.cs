using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace лаба1
{
    public partial class Form1 : Form
    {
        // Массив вопросов для опроса пользователя.
        private readonly string[] questions =
        {
            "Як вас звати?",
            "Скільки вам років?",
            "Якою операційною системою ви користуєтесь?",
            "Що вам подобається у графічних застосунках?",
            "Які побажання ви маєте щодо покращення програми?"
        };

        // Список для хранения ответов пользователя.
        private readonly List<string> answers = new List<string>();

        // Индекс текущего вопроса.
        private int currentQuestionIndex = 0;

        // Элементы интерфейса.
        private Label lblTitle;
        private Label lblQuestion;
        private TextBox txtAnswer;
        private Button btnNext;

        public Form1()
        {
            InitializeComponent();

            // Настройка внешнего вида формы.
            SetupForm();

            // Создание элементов интерфейса.
            CreateControls();

            // Отображение первого вопроса.
            ShowCurrentQuestion();
        }

        private void SetupForm()
        {
            // Основные параметры окна.
            this.Text = "Форма опитування";
            this.ClientSize = new Size(650, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Цвет фона формы.
            this.BackColor = Color.FromArgb(235, 240, 245);
        }

        private void CreateControls()
        {
            // Заголовок приложения.
            lblTitle = new Label();
            lblTitle.Text = "Форма опитування користувача";
            lblTitle.Location = new Point(30, 25);
            lblTitle.Size = new Size(590, 35);
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Текст текущего вопроса.
            lblQuestion = new Label();
            lblQuestion.Location = new Point(40, 90);
            lblQuestion.Size = new Size(570, 50);
            lblQuestion.Font = new Font("Arial", 12, FontStyle.Regular);
            lblQuestion.TextAlign = ContentAlignment.MiddleLeft;

            // Поле для ввода ответа.
            txtAnswer = new TextBox();
            txtAnswer.Location = new Point(40, 150);
            txtAnswer.Size = new Size(570, 100);
            txtAnswer.Font = new Font("Arial", 11, FontStyle.Regular);
            txtAnswer.Multiline = true;
            txtAnswer.ScrollBars = ScrollBars.Vertical;

            // Кнопка перехода к следующему вопросу.
            btnNext = new Button();
            btnNext.Text = "Далі";
            btnNext.Location = new Point(450, 280);
            btnNext.Size = new Size(160, 45);
            btnNext.Font = new Font("Arial", 11, FontStyle.Bold);
            btnNext.Click += BtnNext_Click;

            // Добавление элементов на форму.
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblQuestion);
            this.Controls.Add(txtAnswer);
            this.Controls.Add(btnNext);

            // Нажатие Enter будет активировать кнопку.
            this.AcceptButton = btnNext;
        }

        private void ShowCurrentQuestion()
        {
            // Вывод текущего вопроса на форму.
            lblQuestion.Text = $"Питання {currentQuestionIndex + 1} з {questions.Length}: {questions[currentQuestionIndex]}";

            // Очистка поля ответа.
            txtAnswer.Clear();
            txtAnswer.Focus();

            // Если вопрос последний, меняем текст кнопки.
            if (currentQuestionIndex == questions.Length - 1)
            {
                btnNext.Text = "Зберегти";
            }
            else
            {
                btnNext.Text = "Далі";
            }
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            string userAnswer = txtAnswer.Text.Trim();

            // Проверка, что пользователь ввел ответ.
            if (string.IsNullOrWhiteSpace(userAnswer))
            {
                MessageBox.Show(
                    "Будь ласка, введіть відповідь перед переходом далі.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Добавление ответа в список.
            answers.Add($"{questions[currentQuestionIndex]}: {userAnswer}");

            // Если это последний вопрос, сохраняем ответы в файл.
            if (currentQuestionIndex == questions.Length - 1)
            {
                SaveAnswersToFile();
                ResetSurvey();
            }
            else
            {
                // Переход к следующему вопросу.
                currentQuestionIndex++;
                ShowCurrentQuestion();
            }
        }

        private void SaveAnswersToFile()
        {
            // Файл будет сохранен в папке "Документы".
            string documentsFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string filePath = Path.Combine(documentsFolder, "survey_answers.txt");

            // Запись ответов в файл.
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
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void ResetSurvey()
        {
            // Очистка ответов и возврат к первому вопросу.
            answers.Clear();
            currentQuestionIndex = 0;
            ShowCurrentQuestion();
        }
    }
}