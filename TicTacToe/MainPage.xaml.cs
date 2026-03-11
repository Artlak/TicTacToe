using TicTacToeLogic;

namespace TicTacToe
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        int ganador;
        int[] victorias = {0, 0};
        bool ended = false;
        TicTacToeGame ttt = new TicTacToeGame();

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnGameClicked(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (ttt.jugada(GameGrid.GetColumn(button), GameGrid.GetRow(button)) != -1)
            {
                if (ttt.turno % 2 == 0)
                {
                    button.ImageSource = ImageSource.FromFile("img_o_rosa.png");
                }
                else
                {
                    button.ImageSource = ImageSource.FromFile("img_x_rosa.png");                    
                }
            }

            switch (ttt.Ganador())
            {
                case 1:
                    DeactivateGame();
                    ended = true;
                    victorias[0] += 1;
                    P1VText.Text = victorias[0].ToString();
                    break;
                case 2:
                    DeactivateGame();
                    ended = true;
                    victorias[1] += 1;
                    P1VText.Text = victorias[1].ToString();
                    break;
                default:
                    break;

            }

            if (!ended && IsOver())
            {
                TurnTitle.Text = "Empate";
                TurnText.Text = "Nadie gana";
            }
            else
            {
                if (ttt.turno % 2 == 0)
                {
                    TurnTitle.Text = "Turno";
                    TurnText.Text = "Jugador 1";
                }
                else
                {
                    TurnTitle.Text = "Turno";
                    TurnText.Text = "Jugador 2";
                }
            }
        }

        private void DeactivateGame()
        {
            foreach (Button b in GameGrid.Children)
            {
                b.IsEnabled = false;
            }
        }

        private bool IsOver()
        {
            foreach (Button b in GameGrid.Children)
            {
                if (b.IsEnabled) return false;
            }

            return true;
        }

        private void OnExitClicked(object sender, EventArgs e)
        {
            Application.Current?.Quit();
        }

        private void OnReloadClicked(object sender, EventArgs e)
        {
            ttt.Reiniciar();
            foreach (Button b in GameGrid.Children)
            {
                b.ImageSource = null;
                b.IsEnabled = true;
                TurnTitle.Text = "Turno";
                TurnText.Text = "Jugador 1";
                ttt.turno = 0;
            }
        }        
    }
}
