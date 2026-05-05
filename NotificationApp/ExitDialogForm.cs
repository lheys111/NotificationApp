using System;
using System.Drawing;
using System.Windows.Forms;

namespace NotificationApp
{
    public partial class ExitDialogForm : Form
    {
        private Random _random = new Random();
        private int _clickCount = 0;

        public ExitDialogForm()
        {
            InitializeComponent();
        }

        public int NoClickCount
        {
            get { return _clickCount; }
            set
            {
                _clickCount = value;
                UpdateText();
            }
        }

        private void UpdateText()
        {
            if (_clickCount >= 3)
                lblQuestion.Text = "Ну пожалуйста, закрой!";
            if (_clickCount >= 5)
                lblQuestion.Text = "Я так просто не сдамся!";
            if (_clickCount >= 7)
                lblQuestion.Text = "Ты меня не победишь!";

            if (_clickCount >= 3)
                btnNo.Text = "НЕТ!";
        }

        public void MoveToRandomPosition()
        {
            var screen = Screen.PrimaryScreen.WorkingArea;
            int x = _random.Next(0, screen.Width - this.Width);
            int y = _random.Next(0, screen.Height - this.Height);
            this.Location = new Point(x, y);
        }
    }
}