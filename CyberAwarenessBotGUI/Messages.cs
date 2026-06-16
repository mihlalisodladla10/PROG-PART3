using System;
using System.Collections.Generic;
using System.Text;

namespace CyberAwarenessBotGUI
{
    
    internal class Messages
    {
        public string Content { get; set; }
        public string Sender { get; set; }

        public Messages(string sender, string contnet)
        {
            Sender = sender;    
            Content = contnet;
        }

        public override string ToString()
        {
            return Sender + ": " + Content;
        }
    }
}
