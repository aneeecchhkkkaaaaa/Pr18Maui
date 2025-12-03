using Microsoft.Maui.Graphics.Text;
using System.Threading;

namespace Pr18Maui
{
    public partial class MainPage : ContentPage
    {
        Player player;
        Monster monster;
        Game game = new Game();
        string[] infoHero;
        string[] infoMonster;
        string[] resultIterationGame;
        public MainPage()
        {
            InitializeComponent();
        }

        private void NewGame_Clicked(object sender, EventArgs e)
        {
            AttackButton.IsEnabled = true;
            AttackButton.BackgroundColor = new Color(75, 0, 130);
            AttackButton.TextColor = new Color(255, 255, 255);
            HealthButton.IsEnabled = true;
            HealthButton.BackgroundColor = new Color(75, 0, 130);
            HealthButton.TextColor = new Color(255, 255, 255);
            SuperAttackButton.IsEnabled = true;
            SuperAttackButton.BackgroundColor = new Color(75, 0, 130);
            SuperAttackButton.TextColor = new Color(255, 255, 255);

            player = new Player(100, "Игрок", 5, 6, 12, 2f);
            monster = new Monster(80, "Монстр", 5, 10);

            ConsoleLabel.Text = "Новая битва началась!";
            NewGameButton.IsEnabled = false;
        }

    }

}
