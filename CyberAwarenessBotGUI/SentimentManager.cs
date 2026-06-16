using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace CyberAwarenessBotGUI
{
    internal class SentimentManager
    {

        // This class is responsible for analyzing the sentiment of user input and generating appropriate responses based on that sentiment.
        public string AnalyzeSentiment(string input)
        {

            input = input.ToLower();

            if (input.Contains("worried"))
                return "negative";

            if (input.Contains("frustrated"))
            {
                return "frustrated";
            }

            if(input.Contains("curious"))
            {
                return "curious";
            }

            return "neutral";

           
        }


        // This method takes the sentiment and the chatbot's response and modifies the response based on the sentiment to make it more empathetic and engaging for the user.
        public string ProcessSentiment(string sentiment, string response)
        {
            if( sentiment == "negative")
            {
                return "It's completely understandable to feel that way. Scammers can be very convincing.\n\n" + response;

            }

            if(sentiment == "frustrated")
            {
                return "I understand this can be frustrating. " +
                    "Let’s break it down simply.\n\n" + response;
            }

            if(sentiment == "curious")
            {
                return "Great question! Here’s something useful:\n\n" + response;
            }

            return response;
        }
            
    }
}
