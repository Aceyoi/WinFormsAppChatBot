namespace WinFormsAppChatBot
{
    partial class Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        public void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form));
            InputText = new TextBox();
            SendButton = new Button();
            RichTextBox = new RichTextBox();
            ExitButton = new Button();
            SettingsButton = new Button();
            label = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // InputText
            // 
            resources.ApplyResources(InputText, "InputText");
            InputText.Name = "InputText";
            // 
            // SendButton
            // 
            resources.ApplyResources(SendButton, "SendButton");
            SendButton.Name = "SendButton";
            SendButton.UseVisualStyleBackColor = true;
            SendButton.Click += SendButton_Click;
            // 
            // RichTextBox
            // 
            RichTextBox.BorderStyle = BorderStyle.None;
            resources.ApplyResources(RichTextBox, "RichTextBox");
            RichTextBox.Name = "RichTextBox";
            // 
            // ExitButton
            // 
            ExitButton.BackColor = Color.White;
            resources.ApplyResources(ExitButton, "ExitButton");
            ExitButton.Name = "ExitButton";
            ExitButton.UseVisualStyleBackColor = false;
            ExitButton.Click += ExitButton_Click;
            // 
            // SettingsButton
            // 
            SettingsButton.BackColor = Color.White;
            resources.ApplyResources(SettingsButton, "SettingsButton");
            SettingsButton.Name = "SettingsButton";
            SettingsButton.UseVisualStyleBackColor = false;
            SettingsButton.Click += SettingsButton_Click;
            // 
            // label
            // 
            resources.ApplyResources(label, "label");
            label.BackColor = Color.White;
            label.Name = "label";
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.BackColor = Color.White;
            label1.Name = "label1";
            // 
            // Form
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(SettingsButton);
            Controls.Add(label);
            Controls.Add(ExitButton);
            Controls.Add(RichTextBox);
            Controls.Add(SendButton);
            Controls.Add(InputText);
            Controls.Add(label1);
            Name = "Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox InputText;
        private Button SendButton;
        private Label label;
        private Button SettingsButton;
        public Button ExitButton;
        public RichTextBox RichTextBox;
        private Label label1;
    }
}
