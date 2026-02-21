namespace BookStore
{
    public partial class BookCardForm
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
            booksGrid = new DataGridView();
            cardTitle = new TextBox();
            authorTextBox = new TextBox();
            genreTextBox = new TextBox();
            discountYesButton = new RadioButton();
            discountNoButton = new RadioButton();
            authorComboBox = new ComboBox();
            genreComboBox = new ComboBox();
            menuStrip1 = new MenuStrip();
            addToolMenu = new ToolStripMenuItem();
            changeToolMenu = new ToolStripMenuItem();
            removeToolMenu = new ToolStripMenuItem();
            closeToolMenu = new ToolStripMenuItem();
            discTextBox = new TextBox();
            titleComboBox = new ComboBox();
            titleTextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)booksGrid).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // booksGrid
            // 
            booksGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            booksGrid.BackgroundColor = Color.LemonChiffon;
            booksGrid.ColumnHeadersHeight = 29;
            booksGrid.Location = new Point(22, 73);
            booksGrid.Name = "booksGrid";
            booksGrid.RowHeadersWidth = 51;
            booksGrid.Size = new Size(726, 443);
            booksGrid.TabIndex = 0;
            // 
            // cardTitle
            // 
            cardTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cardTitle.BackColor = Color.Linen;
            cardTitle.BorderStyle = BorderStyle.None;
            cardTitle.Cursor = Cursors.SizeWE;
            cardTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cardTitle.ForeColor = Color.Black;
            cardTitle.Location = new Point(822, 73);
            cardTitle.Name = "cardTitle";
            cardTitle.ReadOnly = true;
            cardTitle.Size = new Size(200, 36);
            cardTitle.TabIndex = 3;
            cardTitle.Text = "Карточка";
            // 
            // authorTextBox
            // 
            authorTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            authorTextBox.BackColor = Color.Linen;
            authorTextBox.BorderStyle = BorderStyle.None;
            authorTextBox.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            authorTextBox.Location = new Point(822, 205);
            authorTextBox.Name = "authorTextBox";
            authorTextBox.ReadOnly = true;
            authorTextBox.Size = new Size(200, 23);
            authorTextBox.TabIndex = 4;
            authorTextBox.Text = "Автор";
            // 
            // genreTextBox
            // 
            genreTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            genreTextBox.BackColor = Color.Linen;
            genreTextBox.BorderStyle = BorderStyle.None;
            genreTextBox.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            genreTextBox.Location = new Point(822, 250);
            genreTextBox.Name = "genreTextBox";
            genreTextBox.ReadOnly = true;
            genreTextBox.Size = new Size(200, 23);
            genreTextBox.TabIndex = 5;
            genreTextBox.Text = "Жанр";
            // 
            // discountYesButton
            // 
            discountYesButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            discountYesButton.Cursor = Cursors.Hand;
            discountYesButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            discountYesButton.Location = new Point(822, 360);
            discountYesButton.Name = "discountYesButton";
            discountYesButton.Size = new Size(215, 24);
            discountYesButton.TabIndex = 6;
            discountYesButton.Text = "Предоставляется";
            // 
            // discountNoButton
            // 
            discountNoButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            discountNoButton.Cursor = Cursors.Hand;
            discountNoButton.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            discountNoButton.Location = new Point(822, 403);
            discountNoButton.Name = "discountNoButton";
            discountNoButton.Size = new Size(319, 24);
            discountNoButton.TabIndex = 7;
            discountNoButton.Text = "Не предоставляется";
            // 
            // authorComboBox
            // 
            authorComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            authorComboBox.Cursor = Cursors.Hand;
            authorComboBox.Location = new Point(882, 200);
            authorComboBox.Name = "authorComboBox";
            authorComboBox.Size = new Size(280, 28);
            authorComboBox.TabIndex = 1;
            authorComboBox.SelectedIndexChanged += authorComboBox_SelectedIndexChanged;
            // 
            // genreComboBox
            // 
            genreComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            genreComboBox.Cursor = Cursors.Hand;
            genreComboBox.Location = new Point(882, 245);
            genreComboBox.Name = "genreComboBox";
            genreComboBox.Size = new Size(280, 28);
            genreComboBox.TabIndex = 2;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { addToolMenu, changeToolMenu, removeToolMenu, closeToolMenu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1202, 28);
            menuStrip1.TabIndex = 8;
            // 
            // addToolMenu
            // 
            addToolMenu.Name = "addToolMenu";
            addToolMenu.Size = new Size(90, 24);
            addToolMenu.Text = "Добавить";
            addToolMenu.Click += addToolMenu_Click;
            // 
            // changeToolMenu
            // 
            changeToolMenu.Name = "changeToolMenu";
            changeToolMenu.Size = new Size(125, 24);
            changeToolMenu.Text = "Редактировать";
            changeToolMenu.Click += changeToolMenu_Click;
            // 
            // removeToolMenu
            // 
            removeToolMenu.Name = "removeToolMenu";
            removeToolMenu.Size = new Size(79, 24);
            removeToolMenu.Text = "Удалить";
            removeToolMenu.Click += removeToolMenu_Click;
            // 
            // closeToolMenu
            // 
            closeToolMenu.Name = "closeToolMenu";
            closeToolMenu.Size = new Size(67, 24);
            closeToolMenu.Text = "Выйти";
            closeToolMenu.Click += closeToolMenu_Click;
            // 
            // discTextBox
            // 
            discTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            discTextBox.BackColor = Color.Linen;
            discTextBox.BorderStyle = BorderStyle.None;
            discTextBox.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            discTextBox.Location = new Point(823, 314);
            discTextBox.Name = "discTextBox";
            discTextBox.Size = new Size(170, 23);
            discTextBox.TabIndex = 9;
            discTextBox.Text = "Скидка студентам";
            // 
            // titleComboBox
            // 
            titleComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            titleComboBox.Cursor = Cursors.Hand;
            titleComboBox.Location = new Point(882, 156);
            titleComboBox.Name = "titleComboBox";
            titleComboBox.Size = new Size(280, 28);
            titleComboBox.TabIndex = 10;
            // 
            // titleTextBox
            // 
            titleTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            titleTextBox.BackColor = Color.Linen;
            titleTextBox.BorderStyle = BorderStyle.None;
            titleTextBox.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            titleTextBox.Location = new Point(793, 161);
            titleTextBox.Name = "titleTextBox";
            titleTextBox.ReadOnly = true;
            titleTextBox.Size = new Size(200, 23);
            titleTextBox.TabIndex = 11;
            titleTextBox.Text = "Название";
            // 
            // BookCardForm
            // 
            BackColor = Color.Linen;
            ClientSize = new Size(1202, 552);
            Controls.Add(titleComboBox);
            Controls.Add(titleTextBox);
            Controls.Add(discTextBox);
            Controls.Add(booksGrid);
            Controls.Add(authorComboBox);
            Controls.Add(genreComboBox);
            Controls.Add(cardTitle);
            Controls.Add(authorTextBox);
            Controls.Add(genreTextBox);
            Controls.Add(discountYesButton);
            Controls.Add(discountNoButton);
            Controls.Add(menuStrip1);
            Name = "BookCardForm";
            Text = "Book Card";
            ((System.ComponentModel.ISupportInitialize)booksGrid).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        internal System.Windows.Forms.DataGridView booksGrid;
        internal System.Windows.Forms.TextBox cardTitle;
        internal System.Windows.Forms.TextBox authorTextBox;
        internal System.Windows.Forms.TextBox genreTextBox;
        internal System.Windows.Forms.RadioButton discountYesButton;
        internal System.Windows.Forms.RadioButton discountNoButton;
        internal System.Windows.Forms.MenuStrip menuStrip1;
        internal System.Windows.Forms.ToolStripMenuItem addToolMenu;
        internal System.Windows.Forms.ToolStripMenuItem changeToolMenu;
        internal System.Windows.Forms.ToolStripMenuItem removeToolMenu;
        internal System.Windows.Forms.ToolStripMenuItem closeToolMenu;
        internal System.Windows.Forms.ComboBox authorComboBox;
        internal System.Windows.Forms.ComboBox genreComboBox;
        private TextBox discTextBox;
        internal ComboBox titleComboBox;
        internal TextBox titleTextBox;
    }
}