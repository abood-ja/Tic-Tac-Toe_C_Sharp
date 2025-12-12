using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private int turn=0;
        private bool gameOver = false;
        public Form1()
        {
            InitializeComponent();
        }
        private void draw()
        {
            lblTurn.Text = "Game Over";
            lblWinner.Text = "Draw";
            turn = 0;
            gameOver = true;
        }
        private void win(string winner)
        {
            if (winner == "X")
            {
                lblWinner.Text = "Player 1";
                lblTurn.Text = "Game Over";
            }
            else
            {
                lblWinner.Text = "Player 2";
                lblTurn.Text = "Game Over";
            }
            gameOver = true;

        }
        private void checkWinner()
        {
            if (pic1.Tag.ToString() == pic2.Tag.ToString() && pic2.Tag.ToString() == pic3.Tag.ToString()&&pic1.Tag.ToString()!="?")
            {
                win(pic1.Tag.ToString());
            }
            else if (pic4.Tag.ToString() == pic5.Tag.ToString() && pic5.Tag.ToString() == pic6.Tag.ToString() && pic6.Tag.ToString() != "?")
            {
                win(pic4.Tag.ToString());
            }
            else if (pic7.Tag.ToString() == pic8.Tag.ToString() && pic8.Tag.ToString() == pic9.Tag.ToString() && pic9.Tag.ToString() != "?")
            {
                win(pic7.Tag.ToString());
            }
            else if (pic1.Tag.ToString() == pic4.Tag.ToString() && pic4.Tag.ToString() == pic7.Tag.ToString() && pic7.Tag.ToString() != "?")
            {
                win(pic1.Tag.ToString());
            }
            else if (pic2.Tag.ToString() == pic5.Tag.ToString() && pic5.Tag.ToString() == pic8.Tag.ToString() && pic8.Tag.ToString() != "?")
            {
                win(pic2.Tag.ToString());
            }
            else if (pic3.Tag.ToString() == pic6.Tag.ToString() && pic6.Tag.ToString() == pic9.Tag.ToString() && pic9.Tag.ToString() != "?")
            {
                win(pic3.Tag.ToString());
            }
            else if (pic1.Tag.ToString() == pic5.Tag.ToString() && pic5.Tag.ToString() == pic9.Tag.ToString() && pic9.Tag.ToString() != "?")
            {
                win(pic1.Tag.ToString());
            }
            else if (pic3.Tag.ToString() == pic5.Tag.ToString() && pic5.Tag.ToString() == pic7.Tag.ToString() && pic7.Tag.ToString() != "?")
            {
                win(pic3.Tag.ToString());
            }
            else if(pic1.Tag.ToString()!="?"&& pic2.Tag.ToString() != "?" && pic3.Tag.ToString() != "?"
                && pic4.Tag.ToString() != "?" && pic5.Tag.ToString() != "?" && pic6.Tag.ToString() != "?"
                && pic7.Tag.ToString() != "?" && pic8.Tag.ToString() != "?" && pic9.Tag.ToString() != "?")
            {
                draw();
            }

        }
        
        private void checkTurn()
        {
            if (this.turn == 0)
            {
                turn = 1;
                lblTurn.Text = "Player 2";
            }
            else if (this.turn == 1)
            {
                turn = 0;
                lblTurn.Text = "Player 1";
            }
        }
        private void btnRestart_Click(object sender, EventArgs e)
        {
            string restartImage = "C:\\Users\\abood\\Github\\Tic-Tac-Toe_CSharp\\Images\\question-mark-96.png";
            string restartTag = "?";
            pic1.Image = Image.FromFile(restartImage);
            pic2.Image = Image.FromFile(restartImage);
            pic3.Image = Image.FromFile(restartImage);
            pic4.Image = Image.FromFile(restartImage);
            pic5.Image = Image.FromFile(restartImage);
            pic6.Image = Image.FromFile(restartImage);
            pic7.Image = Image.FromFile(restartImage);
            pic8.Image = Image.FromFile(restartImage);
            pic9.Image = Image.FromFile(restartImage);
            pic1.Tag = restartTag;
            pic2.Tag = restartTag;
            pic3.Tag = restartTag;
            pic4.Tag = restartTag;
            pic5.Tag = restartTag;
            pic6.Tag = restartTag;
            pic7.Tag = restartTag;
            pic8.Tag = restartTag;
            pic9.Tag = restartTag;
            lblWinner.Text = "In Progress";
            gameOver = false;

            checkTurn();

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color white = Color.White;
            Pen pen1 = new Pen(white);
            pen1.Width = 12;
            pen1.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen1.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            e.Graphics.DrawLine(pen1, 280, 180, 580, 180);
            e.Graphics.DrawLine(pen1, 280, 280, 580, 280);
            e.Graphics.DrawLine(pen1, 380, 80  , 380, 380);
            e.Graphics.DrawLine(pen1, 480, 80, 480, 380);

        }

        private void pic_Click(object sender, EventArgs e)
        {
            PictureBox pic = (PictureBox)sender;
            if (pic.Tag.ToString() != "?"||gameOver)
                return;
            if (turn == 0)
            {
                pic.Image = Image.FromFile(@"C:\Users\abood\Github\Tic-Tac-Toe_CSharp\Images\X.png");
                pic.Tag = "X";

            }
            else
            {
                pic.Image = Image.FromFile(@"C:\Users\abood\Github\Tic-Tac-Toe_CSharp\Images\O.png");
                pic.Tag = "O";

            }
            checkTurn();
            checkWinner();

        }

   
       

        private void pic_MouseHover(object sender, EventArgs e)
        {
            PictureBox pic = (PictureBox)sender;
            pic.Cursor = Cursors.Hand;
        }

       
    }
}
