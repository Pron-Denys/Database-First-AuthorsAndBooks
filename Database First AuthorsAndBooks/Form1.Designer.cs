namespace Database_First_AuthorsAndBooks
{
    partial class Form1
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
        private void InitializeComponent()
        {
            comboBox1 = new ComboBox();
            menuStrip1 = new MenuStrip();
            опціїToolStripMenuItem = new ToolStripMenuItem();
            додатиАвтораToolStripMenuItem = new ToolStripMenuItem();
            видалитиАвтораToolStripMenuItem = new ToolStripMenuItem();
            редагуватиАвтораToolStripMenuItem = new ToolStripMenuItem();
            додатиКнигуToolStripMenuItem = new ToolStripMenuItem();
            видалитиКнигуToolStripMenuItem = new ToolStripMenuItem();
            редагуватиКнигуToolStripMenuItem = new ToolStripMenuItem();
            listBox1 = new ListBox();
            checkBox1 = new CheckBox();
            button1 = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Location = new Point(12, 42);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(451, 28);
            comboBox1.TabIndex = 0;
            comboBox1.Tag = "";
            comboBox1.SelectedIndexChanged += Check_Author;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { опціїToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(475, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // опціїToolStripMenuItem
            // 
            опціїToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { додатиАвтораToolStripMenuItem, видалитиАвтораToolStripMenuItem, редагуватиАвтораToolStripMenuItem, додатиКнигуToolStripMenuItem, видалитиКнигуToolStripMenuItem, редагуватиКнигуToolStripMenuItem });
            опціїToolStripMenuItem.Name = "опціїToolStripMenuItem";
            опціїToolStripMenuItem.Size = new Size(60, 24);
            опціїToolStripMenuItem.Text = "Опції";
            // 
            // додатиАвтораToolStripMenuItem
            // 
            додатиАвтораToolStripMenuItem.Name = "додатиАвтораToolStripMenuItem";
            додатиАвтораToolStripMenuItem.Size = new Size(220, 26);
            додатиАвтораToolStripMenuItem.Text = "Додати автора";
            додатиАвтораToolStripMenuItem.Click += Click_AddAuthor;
            // 
            // видалитиАвтораToolStripMenuItem
            // 
            видалитиАвтораToolStripMenuItem.Name = "видалитиАвтораToolStripMenuItem";
            видалитиАвтораToolStripMenuItem.Size = new Size(220, 26);
            видалитиАвтораToolStripMenuItem.Text = "Видалити автора";
            видалитиАвтораToolStripMenuItem.Click += Click_RemoveAuthor;
            // 
            // редагуватиАвтораToolStripMenuItem
            // 
            редагуватиАвтораToolStripMenuItem.Name = "редагуватиАвтораToolStripMenuItem";
            редагуватиАвтораToolStripMenuItem.Size = new Size(220, 26);
            редагуватиАвтораToolStripMenuItem.Text = "Редагувати автора";
            редагуватиАвтораToolStripMenuItem.Click += Click_EditAuthor;
            // 
            // додатиКнигуToolStripMenuItem
            // 
            додатиКнигуToolStripMenuItem.Name = "додатиКнигуToolStripMenuItem";
            додатиКнигуToolStripMenuItem.Size = new Size(220, 26);
            додатиКнигуToolStripMenuItem.Text = "Додати книгу";
            додатиКнигуToolStripMenuItem.Click += Click_AddBook;
            // 
            // видалитиКнигуToolStripMenuItem
            // 
            видалитиКнигуToolStripMenuItem.Name = "видалитиКнигуToolStripMenuItem";
            видалитиКнигуToolStripMenuItem.Size = new Size(220, 26);
            видалитиКнигуToolStripMenuItem.Text = "Видалити книгу";
            видалитиКнигуToolStripMenuItem.Click += Click_RemoveBook;
            // 
            // редагуватиКнигуToolStripMenuItem
            // 
            редагуватиКнигуToolStripMenuItem.Name = "редагуватиКнигуToolStripMenuItem";
            редагуватиКнигуToolStripMenuItem.Size = new Size(220, 26);
            редагуватиКнигуToolStripMenuItem.Text = "Редагувати книгу";
            редагуватиКнигуToolStripMenuItem.Click += Click_EditBook;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 78);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(451, 144);
            listBox1.TabIndex = 2;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(192, 233);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(106, 24);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "Фільтрація";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.Click += Check_Author;
            // 
            // button1
            // 
            button1.Location = new Point(12, 263);
            button1.Name = "button1";
            button1.Size = new Size(451, 29);
            button1.TabIndex = 4;
            button1.Text = "Завершити роботу";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Click_End;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(475, 304);
            Controls.Add(button1);
            Controls.Add(checkBox1);
            Controls.Add(listBox1);
            Controls.Add(comboBox1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Автори та книги";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem опціїToolStripMenuItem;
        private ToolStripMenuItem додатиАвтораToolStripMenuItem;
        private ToolStripMenuItem видалитиАвтораToolStripMenuItem;
        private ToolStripMenuItem редагуватиАвтораToolStripMenuItem;
        private ToolStripMenuItem додатиКнигуToolStripMenuItem;
        private ToolStripMenuItem видалитиКнигуToolStripMenuItem;
        private ToolStripMenuItem редагуватиКнигуToolStripMenuItem;
        private ListBox listBox1;
        private CheckBox checkBox1;
        private Button button1;
    }
}
