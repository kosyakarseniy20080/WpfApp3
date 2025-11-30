using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace HockeyTest
{
    public partial class MainWindow : Window
    {
        private List<Question> questions;
        private int currentQuestionIndex = 0;
        private int score = 0;
        private Dictionary<int, List<int>> userAnswers = new Dictionary<int, List<int>>();

        public MainWindow()
        {
            InitializeComponent();
            InitializeQuestions();
        }

        private void InitializeQuestions()
        {
            questions = new List<Question>
            {
                // Вопросы с одним правильным ответом (RadioButton)
                new Question(
                    "Сколько игроков от одной команды одновременно находится на ледовой площадке во время игры?",
                    new List<string> { "5", "6", "7", "8" },
                    new List<int> { 1 },
                    false
                ),
                new Question(
                    "Сколько периодов в регулярной хоккейной игре?",
                    new List<string> { "2", "3", "4", "5" },
                    new List<int> { 1 },
                    false
                ),
                new Question(
                    "Какова стандартная продолжительность периода в НХЛ?",
                    new List<string> { "15 минут", "20 минут", "25 минут", "30 минут" },
                    new List<int> { 1 },
                    false
                ),
                new Question(
                    "Как называется штраф, при котором игрок удаляется до конца игры?",
                    new List<string> { "Малый штраф", "Большой штраф", "Дисциплинарный штраф", "Матч-штраф" },
                    new List<int> { 3 },
                    false
                ),
                new Question(
                    "В каком году была основана НХЛ?",
                    new List<string> { "1917", "1924", "1930", "1942" },
                    new List<int> { 0 },
                    false
                ),
                new Question(
                    "Какой трофей вручается победителю плей-офф НХЛ?",
                    new List<string> { "Кубок Стэнли", "Кубок Кэмпбелла", "Приз Принца Уэльского", "Кубок Арта Росса" },
                    new List<int> { 0 },
                    false
                ),
                new Question(
                    "Сколько очков начисляется за победу в регулярном чемпионате НХЛ?",
                    new List<string> { "1 очко", "2 очка", "3 очка", "4 очка" },
                    new List<int> { 1 },
                    false
                ),

                // Вопросы с несколькими правильными ответами (CheckBox)
                new Question(
                    "Какие из перечисленных стран являются традиционно сильными в хоккее? (выберите все подходящие варианты)",
                    new List<string> { "Россия", "Канада", "Швеция", "Бразилия" },
                    new List<int> { 0, 1, 2 },
                    true
                ),
                new Question(
                    "Какие виды штрафов существуют в хоккее? (выберите все подходящие варианты)",
                    new List<string> { "Малый штраф", "Средний штраф", "Большой штраф", "Буллитный штраф" },
                    new List<int> { 0, 2 },
                    true
                ),
                new Question(
                    "Какие элементы экипировки обязательны для хоккеиста? (выберите все подходящие варианты)",
                    new List<string> { "Шлем", "Коньки", "Клюшка", "Защита горла" },
                    new List<int> { 0, 1, 2, 3 },
                    true
                ),
                new Question(
                    "Какие из этих турниров являются официальными чемпионатами мира по хоккею? (выберите все подходящие варианты)",
                    new List<string> { "Олимпийские игры", "Кубок Стэнли", "Чемпионат мира ИИХФ", "Кубок Канады" },
                    new List<int> { 0, 2 },
                    true
                ),
                new Question(
                    "Какие позиции существуют в хоккее? (выберите все подходящие варианты)",
                    new List<string> { "Вратарь", "Защитник", "Нападающий", "Полузащитник" },
                    new List<int> { 0, 1, 2 },
                    true
                ),
                new Question(
                    "Какие из этих российских хоккейных клубов выступают в КХЛ? (выберите все подходящие варианты)",
                    new List<string> { "ЦСКА", "Спартак", "СКА", "Динамо Москва" },
                    new List<int> { 0, 1, 2, 3 },
                    true
                ),
                new Question(
                    "Что может привести к назначению буллита в хоккее? (выберите все подходящие варианты)",
                    new List<string> { "Нарушение правила 'вне игры'", "Нарушение на игроке, вышедшем один на один", "Грубая игра против игрока, вышедшего один на один", "Бросок шайбы через все поле" },
                    new List<int> { 1, 2 },
                    true
                ),
                new Question(
                    "Какие технические элементы используются в хоккее? (выберите все подходящие варианты)",
                    new List<string> { "Силовой прием", "Финт", "Клюшка между ног", "Щелчок" },
                    new List<int> { 0, 1, 3 },
                    true
                )
            };
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            WelcomePanel.Visibility = Visibility.Collapsed;
            QuestionPanel.Visibility = Visibility.Visible;
            ShowQuestion(0);
        }

        private void ShowQuestion(int index)
        {
            currentQuestionIndex = index;
            var question = questions[index];

            QuestionNumberText.Text = $"Вопрос {index + 1} из {questions.Count}";
            QuestionText.Text = question.Text;

            AnswersPanel.Children.Clear();

            if (question.IsMultipleChoice)
            {
                // CheckBox для вопросов с несколькими ответами
                for (int i = 0; i < question.Options.Count; i++)
                {
                    CheckBox checkBox = new CheckBox
                    {
                        Content = question.Options[i],
                        FontSize = 12,
                        Margin = new Thickness(0, 5, 0, 5),
                        Tag = i
                    };

                    // Восстанавливаем предыдущие ответы пользователя
                    if (userAnswers.ContainsKey(index) && userAnswers[index].Contains(i))
                    {
                        checkBox.IsChecked = true;
                    }

                    AnswersPanel.Children.Add(checkBox);
                }
            }
            else
            {
                // RadioButton для вопросов с одним ответом
                for (int i = 0; i < question.Options.Count; i++)
                {
                    RadioButton radioButton = new RadioButton
                    {
                        Content = question.Options[i],
                        FontSize = 12,
                        Margin = new Thickness(0, 5, 0, 5),
                        Tag = i,
                        GroupName = $"Question{index}"
                    };

                    // Восстанавливаем предыдущий ответ пользователя
                    if (userAnswers.ContainsKey(index) && userAnswers[index].Count > 0 && userAnswers[index][0] == i)
                    {
                        radioButton.IsChecked = true;
                    }

                    AnswersPanel.Children.Add(radioButton);
                }
            }

            // Настройка видимости кнопок
            PrevButton.Visibility = index > 0 ? Visibility.Visible : Visibility.Collapsed;
            NextButton.Content = index == questions.Count - 1 ? "Завершить" : "Далее";
        }

        private void SaveCurrentAnswer()
        {
            var currentAnswers = new List<int>();

            if (questions[currentQuestionIndex].IsMultipleChoice)
            {
                foreach (CheckBox checkBox in AnswersPanel.Children)
                {
                    if (checkBox.IsChecked == true)
                    {
                        currentAnswers.Add((int)checkBox.Tag);
                    }
                }
            }
            else
            {
                foreach (RadioButton radioButton in AnswersPanel.Children)
                {
                    if (radioButton.IsChecked == true)
                    {
                        currentAnswers.Add((int)radioButton.Tag);
                        break;
                    }
                }
            }

            userAnswers[currentQuestionIndex] = currentAnswers;
        }

        private void PrevButton_Click(object sender, RoutedEventArgs e)
        {
            SaveCurrentAnswer();
            ShowQuestion(currentQuestionIndex - 1);
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            SaveCurrentAnswer();

            if (currentQuestionIndex == questions.Count - 1)
            {
                CalculateResults();
                QuestionPanel.Visibility = Visibility.Collapsed;
                ResultPanel.Visibility = Visibility.Visible;
            }
            else
            {
                ShowQuestion(currentQuestionIndex + 1);
            }
        }

        private void CalculateResults()
        {
            score = 0;

            for (int i = 0; i < questions.Count; i++)
            {
                if (userAnswers.ContainsKey(i))
                {
                    var userAnswer = userAnswers[i];
                    var correctAnswer = questions[i].CorrectAnswers;

                    // Проверяем, совпадают ли ответы
                    if (userAnswer.Count == correctAnswer.Count)
                    {
                        bool isCorrect = true;
                        foreach (var answer in userAnswer)
                        {
                            if (!correctAnswer.Contains(answer))
                            {
                                isCorrect = false;
                                break;
                            }
                        }

                        if (isCorrect)
                        {
                            score++;
                        }
                    }
                }
            }

            // Отображаем результаты
            double percentage = (double)score / questions.Count * 100;
            string resultMessage = percentage >= 80 ? "Отличный результат! Вы настоящий эксперт в хоккее!" :
                                percentage >= 60 ? "Хороший результат! Вы хорошо разбираетесь в хоккее!" :
                                percentage >= 40 ? "Неплохой результат! Есть что повторить." :
                                "Попробуйте еще раз! Хоккей - интересная игра!";

            ResultText.Text = resultMessage;
            ScoreText.Text = $"Вы набрали {score} из {questions.Count} баллов ({percentage:0}%)";
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            // Сброс всех данных
            currentQuestionIndex = 0;
            score = 0;
            userAnswers.Clear();

            ResultPanel.Visibility = Visibility.Collapsed;
            WelcomePanel.Visibility = Visibility.Visible;
        }
    }

    public class Question
    {
        public string Text { get; set; }
        public List<string> Options { get; set; }
        public List<int> CorrectAnswers { get; set; }
        public bool IsMultipleChoice { get; set; }

        public Question(string text, List<string> options, List<int> correctAnswers, bool isMultipleChoice)
        {
            Text = text;
            Options = options;
            CorrectAnswers = correctAnswers;
            IsMultipleChoice = isMultipleChoice;
        }
    }
}