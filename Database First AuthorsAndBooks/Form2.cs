using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Database_First_AuthorsAndBooks
{
    public partial class Form2 : Form
    {
        object Value;
        bool Add;
        public Form2(object value, bool add)
        {
            InitializeComponent();
            Value = value;
            Add = add;
            if (Value is Author)
            {
                if (!Add)
                {
                    Text = "Редагування автора";
                    label1.Text = "Введіть ім'я автора :";
                    Author author = (Value as Author)!;
                    textBox1.Text = author.FullName;
                }
                else
                {
                    Text = "Додавання автора";
                    label1.Text = "Введіть ім'я автора :";
                }
            }
            else if (Value is Book)
            {
                if (!Add)
                {
                    Text = "Редагування книги";
                    label1.Text = "Введіть назву книги :";
                    Book book = (Value as Book)!;
                    textBox1.Text = book.Name;
                }
                else
                {
                    Text = "Додавання книги";
                    label1.Text = "Введіть назву книги :";
                }
            }
        }

        private void Click_OkAdd(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                if (Value is Author)
                {
                    Author author = (Value as Author)!;
                    author.FullName = textBox1.Text;
                }
                else if (Value is Book)
                {
                    Book book = (Value as Book)!;
                    book.Name = textBox1.Text;
                }
            }
            else
                MessageBox.Show("Заповніть поле", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
    }
}
