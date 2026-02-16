using System.Drawing.Text;

namespace Mausbeweger
{
    public partial class Form1 : Form
    {
        private bool moveRight = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            timerCursorPosition.Interval = 1000;
            timerCursorPosition.Start();
        }

        private void timerCursorPosition_Tick(object sender, EventArgs e)
        {

            if (moveRight)
            {
                Cursor.Position = new Point(Cursor.Position.X + 1, Cursor.Position.Y);
                moveRight = false;
            }
            else
            {
                Cursor.Position = new Point(Cursor.Position.X - 1, Cursor.Position.Y);
                moveRight = true;
            }


        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timerCursorPosition.Stop();
        }
    }
}
