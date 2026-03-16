namespace WinFormsAppChatBot
{
    public partial class Form : System.Windows.Forms.Form
    {
        private string botName = "ChatBot"; // Инициализация имени бота

        public Form()
        {
            InitializeComponent(); // Инициализация компонентов формы
            RichTextBox.ReadOnly = true; // Только чтение для чата
            InputText.KeyDown += InputText_KeyDown; // Enter для отправки

            RichTextBox.BackColor = System.Drawing.Color.White;
            RichTextBox.BorderStyle = BorderStyle.FixedSingle;
            RichTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);

            AddMessage(botName, "Привет! Напиши что-нибудь."); // Начальное сообщение от бота
        }
        // Обработка нажатия Enter в текстовом поле
        private void InputText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // Если нажата клавиша Enter
            {
                ProcessInput();
            }
        }
        // Обработка клика по кнопке "Отправить"
        private void SendButton_Click(object sender, EventArgs e)
        {
            ProcessInput();
        }
        // Основной метод для обработки ввода пользователя и генерации ответа бота
        private void ProcessInput()
        {
            string message = InputText.Text; // Получаем текст из поля ввода
            if (string.IsNullOrEmpty(message)) return;

            AddMessage("Ты", message); // Добавляем сообщение пользователя в чат
            InputText.Clear();

            string messagebot = GetAnswer(message); // Получаем ответ бота на основе введенного текста
            AddMessage(botName, messagebot);
            RichTextBox.ScrollToCaret();
        }
        // Метод для добавления сообщения в RichTextBox с разным цветом для пользователя и бота
        private void AddMessage(string user, string txt)
        {
            RichTextBox.SelectionStart = RichTextBox.TextLength;
            RichTextBox.SelectionLength = 0;
            RichTextBox.AppendText("\n"); // Отступ между сообщениями

            if (user == botName)
            {
                RichTextBox.SelectionAlignment = HorizontalAlignment.Left;
                RichTextBox.SelectionBackColor = System.Drawing.Color.FromArgb(220, 220, 220);
                RichTextBox.SelectionColor = System.Drawing.Color.Black;
            }
            else
            {
                RichTextBox.SelectionAlignment = HorizontalAlignment.Right;
                RichTextBox.SelectionBackColor = System.Drawing.Color.FromArgb(50, 150, 255);
                RichTextBox.SelectionColor = System.Drawing.Color.White;
            }

            RichTextBox.AppendText($"{user}: {txt}\n"); // Добавляем текст сообщения

        }
        // Метод для генерации ответа бота на основе ключевых слов в введенном тексте
        private string GetAnswer(string txt)
        {
            txt = txt.ToLower().Trim(); // Приводим текст к нижнему регистру и удаляем лишние пробелы для удобства обработки

            switch (true)
            {
                case bool _ when txt.Contains("привет"):
                    return "Привет! Как дела?";

                case bool _ when txt.Contains("как дела"):
                    return "Отлично, спасибо!";

                case bool _ when txt.Contains("пока"):
                    return "Пока! Удачи!";

                case bool _ when txt.Contains("время"):
                    return $"Сейчас {DateTime.Now:HH:mm}";

                case bool _ when txt.Contains("имя"):
                    return "Я простой чат-бот на C#.";

                case bool _ when txt.Contains("федя кто"):
                    return "Гондон конечно))).";

                default:
                    return "Извини, не понял. Попробуй: привет, как дела, время или пока.";
            }
        }
        // Обработка клика по кнопке "Выход"
        private void ExitButton_Click(object sender, EventArgs e)
        {
            Close();
        }
        // Обработка клика по кнопке "Настройки"
        private void SettingsButton_Click(object sender, EventArgs e)
        {
            SettingsForm settings = new SettingsForm(botName, RichTextBox, this); // Передаем текущее имя бота в форму настроек
            if (settings.ShowDialog(this) == DialogResult.OK) // Если пользователь нажал ОК в форме настроек
            {
                botName = settings.BotName; // Обновляем имя бота на основе введенного в форме настроек
            }
        }
    }
}
