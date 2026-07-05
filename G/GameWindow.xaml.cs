using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using G.Model;
using G.Model.FinancialSystem;

namespace G
{
    public partial class GameWindow : Window
    {
        private Game _game;


        public GameWindow(Game game)
        {
            InitializeComponent();
            _game = game;
        }


        private void MoveButtonClick(object sender, RoutedEventArgs e)
        {
            _game.MakeAMove();
        }

    }
}
