using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace CyberAwarenessBotGUI
{
    internal class topicManager
    {


        // This class is responsible for managing the different topics that the chatbot can discuss with the user.
        // It contains a method called ManageTopic that takes the user's input and the conversation memory as parameters.
        // The method checks if the input contains certain keywords related to specific topics (password, privacy, phishing, safe browsing)
        // and updates the current topic in the conversation memory accordingly.
        // It also retrieves and returns a response related to the identified topic using the GeneratedResponses class.
        private GeneratedResponses responses = new GeneratedResponses();
        private string ManageTopic(string input, ConversationMemory con)
        {

            if (input.Contains("password"))
            {
                con.CurrentTopic = "password";
                return responses.GetResponse("password");
            }
            else if (input.Contains("privacy"))
            {
                con.CurrentTopic = "privacy";
                return responses.GetResponse("privacy");
            }
            else if (input.Contains("phishing"))
            {
                con.CurrentTopic = "phishing";
                return responses.GetResponse("phishing");
            }
            else if (input.Contains("safe browsing"))
            {
                con.CurrentTopic = "safe browsing";
                return responses.GetResponse("safe browsing");
            }

            return null;
        }



            }
        }

