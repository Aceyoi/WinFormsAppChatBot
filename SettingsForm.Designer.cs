namespace WinFormsAppChatBot
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form1 Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary> 
        private void InitializeComponent()
        {
            SaveButton = new Button();
            button2 = new Button();
            ClearButton = new Button();
            LoadButton = new Button();
            CancerButton = new Button();
            txtBotName = new TextBox();
            label = new Label();
            BackgroundButton = new Button();
            SuspendLayout();
            // 
            // SaveButton
            // 
            SaveButton.Location = new Point(23, 41);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(264, 23);
            SaveButton.TabIndex = 0;
            SaveButton.Text = "Сохранить диалог";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // button2
            // 
            button2.Location = new Point(360, 70);
            button2.Name = "button2";
            button2.Size = new Size(8, 8);
            button2.TabIndex = 1;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // ClearButton
            // 
            ClearButton.Location = new Point(23, 99);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(264, 23);
            ClearButton.TabIndex = 2;
            ClearButton.Text = "Очистить диалог";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // LoadButton
            // 
            LoadButton.Location = new Point(23, 70);
            LoadButton.Name = "LoadButton";
            LoadButton.Size = new Size(264, 23);
            LoadButton.TabIndex = 3;
            LoadButton.Text = "Загрузить диалог";
            LoadButton.UseVisualStyleBackColor = true;
            LoadButton.Click += LoadButton_Click;
            // 
            // CancerButton
            // 
            CancerButton.Location = new Point(23, 504);
            CancerButton.Name = "CancerButton";
            CancerButton.Size = new Size(264, 36);
            CancerButton.TabIndex = 4;
            CancerButton.Text = "Ок";
            CancerButton.UseVisualStyleBackColor = true;
            CancerButton.Click += CancerButton_Click;
            // 
            // txtBotName
            // 
            txtBotName.Location = new Point(88, 12);
            txtBotName.Name = "txtBotName";
            txtBotName.Size = new Size(199, 23);
            txtBotName.TabIndex = 5;
            // 
            // label
            // 
            label.AutoSize = true;
            label.BackColor = Color.White;
            label.Location = new Point(23, 12);
            label.MinimumSize = new Size(0, 23);
            label.Name = "label";
            label.Size = new Size(59, 23);
            label.TabIndex = 6;
            label.Text = "Имя бота";
            label.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BackgroundButton
            // 
            BackgroundButton.Location = new Point(23, 128);
            BackgroundButton.Name = "BackgroundButton";
            BackgroundButton.Size = new Size(264, 23);
            BackgroundButton.TabIndex = 7;
            BackgroundButton.Text = "Поменять фон";
            BackgroundButton.UseVisualStyleBackColor = true;
            BackgroundButton.Click += BackgroundButton_Click;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(299, 552);
            Controls.Add(BackgroundButton);
            Controls.Add(label);
            Controls.Add(txtBotName);
            Controls.Add(CancerButton);
            Controls.Add(LoadButton);
            Controls.Add(ClearButton);
            Controls.Add(button2);
            Controls.Add(SaveButton);
            Name = "SettingsForm";
            Text = "Настройки";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button SaveButton;
        private Button button2;
        private Button ClearButton;
        private Button LoadButton;
        private Button CancerButton;
        private TextBox txtBotName;
        private Label label;
        private Button BackgroundButton;
    }
}