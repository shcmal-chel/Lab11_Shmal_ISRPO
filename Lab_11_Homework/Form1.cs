using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Lab_11_Homework
{
    public partial class Form1 : Form
    {
        private List<string> words = new List<string>
        {
            "кот", "собака", "дом", "автомат","коктейль","компьютер","башня","зелье","ломбард"

        };
        private Random random = new Random();
        private int correctWords = 0;
        private int incorrectWords = 0;
        private string currentWord = "";
        public Form1()
        {
            InitializeComponent();
            GetNewWord();
            textBox1.KeyDown += TextBox1_KeyDown;
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CheckAnswer();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void GetNewWord()
        {
            currentWord = words[random.Next(words.Count)];
            label4.Text = currentWord;
            textBox1.Text = "";
            textBox1.Focus();
        }

        private void CheckAnswer()
        {
            string userInput = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(userInput))
                return;

            if (userInput.ToLower() == currentWord.ToLower())
            {
                correctWords++;
                label3.Text = $"Правильно слов {correctWords}";
            }
            else
            {
                incorrectWords++;
                label2.Text = $"Неправильно слов {incorrectWords}";
            }

            GetNewWord();
        }
    }
}
