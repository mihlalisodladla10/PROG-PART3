using System;
using System.Collections.Generic;
using System.Text;

namespace CyberAwarenessBotGUI
{
    internal class ConversationMemory
    {
        public string CurrentTopic { get; set; }
        public string UserName { get; set; } 
        public string UserTopic { get; set; }   
        public string ConversationSession { get; set; }
        public string UserSentiment { get; set; }







        // This method checks if the user's input contains any of the key topics related to cybersecurity awareness
        public bool isTopicSet(string input)
        {
            string lower = input.ToLower();

            return lower.Contains("phishing") || 
                lower.Contains("passwords") ||
                lower.Contains("privacy") || 
                lower.Contains("safe browsing");
        }
    }
}
