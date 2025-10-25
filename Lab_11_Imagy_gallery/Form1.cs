using System;
using System.Windows.Forms;

namespace Lab_11_Imagy_gallery
{
    public partial class Form1 : Form
    {
        int currentIndex = 1;

        private readonly object[] images =
        {
            Properties.Resources.Снимок_экрана__1_
        };
        public Form1()
        {
            InitializeComponent();
            ShowImage();
        }

        private void buttonNext(object sender, EventArgs e)
        {
            currentIndex++;
            if (currentIndex >= images.Length) 
                currentIndex = 0;
            ShowImage();
        }

        private void buttonBack(object sender, EventArgs e)
        {
            currentIndex--;
            if (currentIndex < 0) currentIndex = images.Length - 1;
            ShowImage();
        }

        private void ShowImage()
        {
            pictureBox1.Image = (System.Drawing.Image)images[currentIndex];
        }
    }
}
