namespace BookStore
{
    partial class BookEditForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookEditForm));
            bookEditTextBox = new TextBox();
            titleTextBox = new TextBox();
            titleInput = new TextBox();
            authorInput = new TextBox();
            authorTextBox = new TextBox();
            genreTextBox = new TextBox();
            genreComboBox = new ComboBox();
            studDiscYesButton = new RadioButton();
            studDiscNoButton = new RadioButton();
            studDiscTextBox = new TextBox();
            deleteButton = new Button();
            cancelButton = new Button();
            saveButton = new Button();
            SuspendLayout();
            // 
            // bookEditTextBox
            // 
            bookEditTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            bookEditTextBox.BackColor = Color.Linen;
            bookEditTextBox.BorderStyle = BorderStyle.None;
            bookEditTextBox.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            bookEditTextBox.Location = new Point(230, 30);
            bookEditTextBox.Name = "bookEditTextBox";
            bookEditTextBox.Size = new Size(491, 36);
            bookEditTextBox.TabIndex = 0;
            bookEditTextBox.Text = "Редактирование книги";
            bookEditTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // titleTextBox
            // 
            titleTextBox.BackColor = Color.Linen;
            titleTextBox.BorderStyle = BorderStyle.None;
            titleTextBox.Location = new Point(192, 117);
            titleTextBox.Name = "titleTextBox";
            titleTextBox.Size = new Size(129, 20);
            titleTextBox.TabIndex = 1;
            titleTextBox.Text = "Название";
            titleTextBox.TextAlign = HorizontalAlignment.Right;
            // 
            // titleInput
            // 
            titleInput.Location = new Point(336, 114);
            titleInput.Name = "titleInput";
            titleInput.Size = new Size(361, 27);
            titleInput.TabIndex = 2;
            // 
            // authorInput
            // 
            authorInput.Location = new Point(336, 165);
            authorInput.Name = "authorInput";
            authorInput.Size = new Size(361, 27);
            authorInput.TabIndex = 4;
            // 
            // authorTextBox
            // 
            authorTextBox.BackColor = Color.Linen;
            authorTextBox.BorderStyle = BorderStyle.None;
            authorTextBox.Location = new Point(192, 168);
            authorTextBox.Name = "authorTextBox";
            authorTextBox.Size = new Size(129, 20);
            authorTextBox.TabIndex = 3;
            authorTextBox.Text = "Автор";
            authorTextBox.TextAlign = HorizontalAlignment.Right;
            // 
            // genreTextBox
            // 
            genreTextBox.BackColor = Color.Linen;
            genreTextBox.BorderStyle = BorderStyle.None;
            genreTextBox.Location = new Point(192, 225);
            genreTextBox.Name = "genreTextBox";
            genreTextBox.Size = new Size(129, 20);
            genreTextBox.TabIndex = 5;
            genreTextBox.Text = "Жанр";
            genreTextBox.TextAlign = HorizontalAlignment.Right;
            // 
            // genreComboBox
            // 
            genreComboBox.FormattingEnabled = true;
            genreComboBox.Location = new Point(336, 222);
            genreComboBox.Name = "genreComboBox";
            genreComboBox.Size = new Size(360, 28);
            genreComboBox.TabIndex = 6;
            // 
            // studDiscYesButton
            // 
            studDiscYesButton.AutoSize = true;
            studDiscYesButton.Location = new Point(418, 288);
            studDiscYesButton.Name = "studDiscYesButton";
            studDiscYesButton.Size = new Size(149, 24);
            studDiscYesButton.TabIndex = 7;
            studDiscYesButton.TabStop = true;
            studDiscYesButton.Text = "Предоставляется";
            studDiscYesButton.UseVisualStyleBackColor = true;
            // 
            // studDiscNoButton
            // 
            studDiscNoButton.AutoSize = true;
            studDiscNoButton.Location = new Point(615, 288);
            studDiscNoButton.Name = "studDiscNoButton";
            studDiscNoButton.Size = new Size(170, 24);
            studDiscNoButton.TabIndex = 8;
            studDiscNoButton.TabStop = true;
            studDiscNoButton.Text = "Не предоставляется";
            studDiscNoButton.UseVisualStyleBackColor = true;
            // 
            // studDiscTextBox
            // 
            studDiscTextBox.BackColor = Color.Linen;
            studDiscTextBox.BorderStyle = BorderStyle.None;
            studDiscTextBox.Location = new Point(162, 288);
            studDiscTextBox.Name = "studDiscTextBox";
            studDiscTextBox.Size = new Size(210, 20);
            studDiscTextBox.TabIndex = 9;
            studDiscTextBox.Text = "Скидка для студентов";
            studDiscTextBox.TextAlign = HorizontalAlignment.Right;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.Moccasin;
            deleteButton.Cursor = Cursors.Hand;
            deleteButton.Location = new Point(397, 344);
            deleteButton.Name = "deleteButton";
            deleteButton.RightToLeft = RightToLeft.No;
            deleteButton.Size = new Size(192, 35);
            deleteButton.TabIndex = 10;
            deleteButton.Text = "Удалить книгу";
            deleteButton.UseVisualStyleBackColor = false;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.Linen;
            cancelButton.BackgroundImageLayout = ImageLayout.None;
            cancelButton.FlatStyle = FlatStyle.Popup;
            cancelButton.ForeColor = Color.Black;
            cancelButton.Location = new Point(254, 422);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(215, 46);
            cancelButton.TabIndex = 11;
            cancelButton.Text = "Назад";
            cancelButton.UseVisualStyleBackColor = false;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.Linen;
            saveButton.BackgroundImageLayout = ImageLayout.None;
            saveButton.FlatStyle = FlatStyle.System;
            saveButton.ForeColor = Color.Black;
            saveButton.Location = new Point(509, 420);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(218, 49);
            saveButton.TabIndex = 12;
            saveButton.Text = "Сохранить";
            saveButton.UseVisualStyleBackColor = false;
            // 
            // BookEditForm
            // 
            BackColor = Color.Linen;
            ClientSize = new Size(985, 509);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);
            Controls.Add(deleteButton);
            Controls.Add(studDiscTextBox);
            Controls.Add(studDiscNoButton);
            Controls.Add(studDiscYesButton);
            Controls.Add(genreComboBox);
            Controls.Add(genreTextBox);
            Controls.Add(authorInput);
            Controls.Add(authorTextBox);
            Controls.Add(titleInput);
            Controls.Add(titleTextBox);
            Controls.Add(bookEditTextBox);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "BookEditForm";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox bookEditTextBox;
        private TextBox titleTextBox;
        private TextBox titleInput;
        private TextBox authorInput;
        private TextBox authorTextBox;
        private TextBox genreTextBox;
        private ComboBox genreComboBox;
        private RadioButton studDiscYesButton;
        private RadioButton studDiscNoButton;
        private TextBox studDiscTextBox;
        private Button deleteButton;
        private Button cancelButton;
        private Button saveButton;
    }
}