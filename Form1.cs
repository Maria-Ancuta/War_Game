using War_Game.Classes;

namespace War_Game
{
    public partial class Form1 : Form
    {
        private WarGame game;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            game = new WarGame("Jucator 1", "Jucator 2");
            game.DealCards();
            MessageBox.Show("Jocul a inceput! Cartile au fost impartite.");
        }

        private void btnPlayRound_Click(object sender, EventArgs e)
        {
            if (game == null) return;

            if (!game.IsGameOver())
            {
                string result = game.PlayRound();
                MessageBox.Show(result);
            }
            else
            {
                string winner = game.GetWinner();
                MessageBox.Show(winner);
            }
        }
    }
}
