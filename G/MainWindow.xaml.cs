using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using G.Model;

namespace G
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartNewGameClick(object sender, RoutedEventArgs e)
        {
            GameWindow gameWindow = new GameWindow(new Game(16, 200000, 40000, 1, 55000));
            gameWindow.Show();
            this.Close();
        }
    }
}