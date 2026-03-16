using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;

namespace WinFormsAppChatBot
{
    public partial class SettingsForm : System.Windows.Forms.Form
    {
        public string BotName; // Поле для хранения имени бота
        public RichTextBox chatBox; // Ссылка на основной RichTextBox для управления диалогом
        public Form mainForm;

        private Random rand = new Random();

        private Color[] случайныеФоны = {
            Color.FromArgb(45, 55, 75),      // Темно-синий
            Color.FromArgb(60, 40, 80),      // Фиолетовый
            Color.FromArgb(30, 70, 50),      // Темно-зеленый
            Color.FromArgb(70, 40, 30),      // Коричневый
            Color.FromArgb(20, 50, 80),      // Ночной океан
            Color.FromArgb(80, 60, 40),      // Песочный
            Color.FromArgb(40, 60, 90),      // Стальной
            Color.FromArgb(25, 45, 65),      // Космос
            Color.FromArgb(55, 35, 70),      // Баклажан
            Color.FromArgb(35, 65, 55),      // Лесной
            Color.FromArgb(248, 249, 250),   // Светло-серый
            Color.FromArgb(255, 245, 230)    // Кремовый
        };

        public SettingsForm(string currentBotName, RichTextBox mainChatBox, Form mainFormForm)
        {
            InitializeComponent(); // Инициализация компонентов формы
            chatBox = mainChatBox; // Ссылка на основной RichTextBox для управления диалогом
            txtBotName.Text = currentBotName; // Установка текущего имени бота в текстовое поле при загрузке формы
            mainForm = mainFormForm;


        }
        // Обработка клика по кнопке "Ок"
        private void CancerButton_Click(object sender, EventArgs e)
        {
            BotName = txtBotName.Text.Trim(); // Получаем имя бота из текстового поля и удаляем лишние пробелы
            if (string.IsNullOrEmpty(BotName)) BotName = "ChatBot"; // Если имя бота пустое, устанавливаем значение по умолчанию
            this.DialogResult = DialogResult.OK; // Устанавливаем результат диалога как OK, чтобы сообщить основной форме, что настройки были сохранены
            this.Close(); // Закрываем форму настроек
        }
        // Обработка клика по кнопке "Очистить диалог"
        private void ClearButton_Click(object sender, EventArgs e)
        {
            chatBox.Clear();
        }
        // Обработка клика по кнопке "Загрузить диалог"
        private void LoadButton_Click(object sender, EventArgs e)
        {
            if (File.Exists("chat.rtf"))
            {
                try
                {
                    chatBox.LoadFile("chat.rtf", RichTextBoxStreamType.RichText);
                    // Загружаем диалог из файла "chat.rtf" в формате Rich Text
                    MessageBox.Show("Загружено!");
                }
                catch
                {
                    MessageBox.Show("Ошибка!");
                }
            }
            else MessageBox.Show("Файл не найден!");
        }
        // Обработка клика по кнопке "Сохранить диалог"
        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                chatBox.SaveFile("chat.rtf", RichTextBoxStreamType.RichText);
                // Сохраняем текущий диалог в файл "chat.rtf" в формате Rich Text
                MessageBox.Show("Сохранено!");
            }
            catch
            {
                MessageBox.Show("Ошибка сохранения!");
            }
        }

        private void BackgroundButton_Click(object sender, EventArgs e)
        {
            // Случайный фон
            int index = rand.Next(случайныеФоны.Length);
            chatBox.BackColor = случайныеФоны[index];
            mainForm.BackColor = случайныеФоны[index];
            this.BackColor = случайныеФоны[index];

        }
    }
}
