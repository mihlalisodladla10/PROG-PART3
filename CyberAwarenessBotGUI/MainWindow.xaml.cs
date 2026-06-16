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

namespace CyberAwarenessBotGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private ChatBot bot;
        public MainWindow()
        {
            InitializeComponent();

            bot = new ChatBot();

            bot.StartChat();

            txtAsciiArt.Text = @"   ___     _                                 _ _          
  / __|  _| |__  ___ _ _ ___ ___ __ _  _ _ _(_) |_ _  _   
 | (_| || | '_ \/ -_) '_(_-</ -_) _| || | '_| |  _| || |  
  \___\_, |_.__/\___|_| /__/\___\__|\_,_|_| |_|\__|\_, |  
    _ |__/                                   ___   |__/   
   /_\__ __ ____ _ _ _ ___ _ _  ___ ______  | _ ) ___| |_ 
  / _ \ V  V / _` | '_/ -_) ' \/ -_|_-<_-<  | _ \/ _ \  _|
 /_/ \_\_/\_/\__,_|_| \___|_||_\___/__/__/  |___/\___/\__|
                                                          ";
        }


        private void btnSubmit_Click(object sender, RoutedEventArgs e)
        {
            string name = txtName.Text;
            string question = txtQuestion.Text;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter your name. ");
                return;
            }

            if(string.IsNullOrWhiteSpace(question))
            {
                MessageBox.Show("Please enter a question. ");
                return;
            }

            // storing the user's name


            //display the users message
            lstChat.Items.Add("User: " + question);
            lstChat.Items.Add("");

            // Get response
            string response = bot.SendMessage(question);

            // Displaying the response
            lstChat.Items.Add("Chatbot: " + response); 
            lstChat.Items.Add("");  
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            lstChat.Items.Clear();

            lstChat.Items.Add("The chat has been cleared.");
        }

        private void lstChat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}