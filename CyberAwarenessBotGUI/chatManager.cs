using System;
using System.Collections.Generic;
using System.Text;

namespace CyberAwarenessBotGUI
{
    internal class chatManager
    {
        public string BotName { get; set; } = "Cyber Awareness Bot";

        public virtual string GetWelcomeMessage(string userName)
        {
            return "Welcome " + userName + " to the CyberSecurity Bot :)";
        }

        public void ShowBaseInfo()
        {
            Console.WriteLine("Bot System Starting...");
        }


    }
}
