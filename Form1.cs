namespace XOX_Game
{
    public partial class Form1 : Form
    {
        string current = "X";
        int moves = 0;
        bool gameOver = false;
        public Form1()
        {
            InitializeComponent();
            Button[] hamisi = { button1, button2, button3,
                                button4, button5, button6,
                                button7, button8, button9 };
            foreach (Button b in hamisi)
            {
                b.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                b.Click += Cell_Click;
            }

            btnNew.Click += btnNew_Click;
            NewGame();
        }
        bool Eyni(Button a, Button b, Button c)
        {
            return a.Text != "" && a.Text == b.Text && b.Text == c.Text;
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            NewGame();

        }
        bool Qalibvar()
        {
            Button[][] xetler =
            {
                new[] { button1, button2, button3 },
                new[] { button4, button5, button6 },
                new[] { button7, button8, button9 },
                new[] { button1, button4, button7 },
                new[] { button2, button5, button8 },
                new[] { button3, button6, button9 },
                new[] { button1, button5, button9 },
                new[] { button3, button5, button7 }
            };

            foreach (Button[] x in xetler)
            {
                if (Eyni(x[0], x[1], x[2]))
                {
                    x[0].BackColor = Color.Cyan;
                    x[1].BackColor = Color.Cyan;
                    x[2].BackColor = Color.Cyan;
                    return true;
                }
            }
            return false;
        }

        private void NewGame()
        {
            Button[] hamisi = { button1, button2, button3,
                                button4, button5, button6,
                                button7, button8, button9 };
            foreach (Button b in hamisi)
            {
                b.Text = "";
                b.BackColor = Color.White;
            }

            current = "X";
            moves = 0;
            gameOver = false;
            lblTurn.Text = "X";
        }
        private void Form1_Load(object sender, EventArgs e)
        { }
        
        private void Cell_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (gameOver || btn.Text != "") return;

            btn.Text = current;
            moves++;

            if (Qalibvar())
            {
                gameOver = true;
                lblTurn.Text = "Oyun növbəsi: -";
                MessageBox.Show(current + " qalib oldu!", "Oyun bitdi");
                NewGame();
                return;
            }

            if (moves == 9)
            {
                gameOver = true;
                lblTurn.Text = "Oyun növbəsi: -";
                MessageBox.Show("Yer qalmadı, bərabərlik!", "Oyun bitdi");
                NewGame();
                return;
            }

            current = (current == "X") ? "O" : "X";
            lblTurn.Text = "Oyun növbəsi: " + current;
        }

    }
}
