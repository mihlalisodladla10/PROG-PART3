using System;
using System.Collections.Generic;
using System.Text;

namespace CyberAwarenessBotGUI
{
    internal class ChatBot : chatManager
    {

        private List<Messages> chatHistory = new List<Messages>();
        private User currentUserSession;
        private BotResponseHandler responseManager;
        private SoundManager soundManager;



        public ChatBot()
        {
            currentUserSession = new User();
            responseManager = new BotResponseHandler();
            soundManager = new SoundManager();
        }


        // Play the greeting sound
        public void StartChat()
        {
            ShowBaseInfo();

            soundManager.PlayGreeting();
        }

        // Setting the username
        public void SetUserName(string name)
        {
            currentUserSession.Name = name;
        }

        // Getting chatbot response
        public string SendMessage(string userInput)
        {

            //storing the users message
            chatHistory.Add(new Messages("You:", userInput));


            ResponsesDelegate d = responseManager.GetResponse;

            string response = responseManager.GetResponse(userInput, currentUserSession.Name);

            // storing the bots message
            chatHistory.Add(new Messages("Bot", response));

            return response;
        }
        // Overriding the welcome message to make it more personalized
        public override string GetWelcomeMessage(string userName)
        {
            return "Welcome " + userName + " I am your Cybersecurity awareness bot";
        }

        public delegate string ResponsesDelegate(string userInput,string userName);


        // this method is used to handle the messages and get the response from the bot using the delegate
        public string HandleMessages(ResponsesDelegate handle, string userInput,string userName)
        {
            return handle(userInput,userName);   
        }

    }
}
