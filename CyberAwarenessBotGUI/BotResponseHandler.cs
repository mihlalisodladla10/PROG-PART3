using System;
using System.Collections.Generic;
using System.Text;

namespace CyberAwarenessBotGUI
{
    internal class BotResponseHandler 
    {
       
        private GeneratedResponses generatedResponses;
        private ConversationMemory conversation;
        private SentimentManager sentimentHandler;
        private KeywordManager keywords;

        // Constructor to initialize the response handler and its components
        public BotResponseHandler()
        {
           
            generatedResponses = new GeneratedResponses();
            conversation = new ConversationMemory();
            sentimentHandler = new SentimentManager();
            keywords = new KeywordManager();


        }

        // Returns a chatbot response
        public string GetResponse(string userInput, string userName)
        {
            userInput = userInput.ToLower();

            //Detecting sentiment first
            conversation.UserSentiment = sentimentHandler.AnalyzeSentiment(userInput);


            if (userInput.Contains("worried") || userInput.Contains("frustrated"))
            {
                conversation.UserSentiment = "negative";
            }
            else if (userInput.Contains("curious"))
            {
                conversation.UserSentiment = "curious";
            }


            if (userInput.Contains("i am interested in"))
            {
                if (userInput.Contains("privacy"))
                {
                    conversation.UserTopic = "privacy";
                    conversation.CurrentTopic = "privacy";

                    return "Great! I'll remember you're interested in privacy. It's a crucial part of staying safe online";
                }

                if (userInput.Contains("password"))
                {
                    conversation.UserTopic = "password";
                    conversation.CurrentTopic = "password";
                    conversation.ConversationSession = "followup";

                    return "Good! I'll remember you're interested in password security. It is a vital part of protecting your information online";

                }

                if (userInput.Contains("phishing"))
                {
                    conversation.UserTopic = "phishing";
                    conversation.CurrentTopic = "phishing";
                    conversation.ConversationSession = "followup";
                    return "Nice! I'll remember you're interested in phishing awareness. This helps to stay vigilant online";
                }

                if (userInput.Contains("safe browsing"))
                {
                    conversation.UserTopic = "safe browsing";
                    conversation.CurrentTopic = "safe browsing";
                    conversation.ConversationSession = "followup";

                    return "Great! I'll remember you're interested in safe browsing. This is cruical in staying safe online";





                }
            }


            if (keywords.ContainsKeyWord(userInput, keywords.conversationQuestions))
            {
                if (!string.IsNullOrEmpty(conversation.CurrentTopic))
                {
                    conversation.ConversationSession = "followup";


                    return "Since you are learning about " + conversation.CurrentTopic + ", here is an in depth detail: " + generatedResponses.GetResponse(conversation.CurrentTopic);
                }
                return "Please ask me a question about cybersecurity related topics first";
            }

            if (userInput.StartsWith("my name is"))
            {
                conversation.UserName = userInput.Replace("my name is", "").Trim();

                return "Nice to meet you " + conversation.UserName + "!";
            }


                if (keywords.ContainsKeyWord(userInput, keywords.confusionQuestion))
                {
                    conversation.ConversationSession = "confused";

                    if (!string.IsNullOrEmpty(conversation.CurrentTopic))
                    {
                        return "Not an issue. Let me explain it again " + generatedResponses.GetResponse(conversation.CurrentTopic);
                    }
                    return "What current topic are confused about ? (password, privacy, phishing....)";
                }


               
                if (keywords.ContainsKeyWord(userInput, keywords.phishingQuestions))
                {
                    conversation.CurrentTopic = "phishing";

                string sentiment = sentimentHandler.AnalyzeSentiment(userInput);
                string phishingResponse = generatedResponses.GetResponse("phishing");

                return sentimentHandler.ProcessSentiment(sentiment, phishingResponse);
            }

                

                if (keywords.ContainsKeyWord(userInput, keywords.passwordQuestions))
                {
                    conversation.CurrentTopic = "password";


                string sentiment = sentimentHandler.AnalyzeSentiment(userInput);
                string passwordResponse = generatedResponses.GetResponse("password");


                return sentimentHandler.ProcessSentiment(sentiment, passwordResponse);
            }

                if (keywords.ContainsKeyWord(userInput, keywords.privacyQuestions))
                {
                    conversation.CurrentTopic = "privacy";

                string sentiment = sentimentHandler.AnalyzeSentiment(userInput);
                string privacyResponse = generatedResponses.GetResponse("privacy");

                return sentimentHandler.ProcessSentiment(sentiment, privacyResponse);
            }

                

                if (keywords.ContainsKeyWord(userInput, keywords.safeBrowsingQuestions))
                {
                    conversation.CurrentTopic = "safe browsing";

                string sentiment = sentimentHandler.AnalyzeSentiment(userInput);
                string safeBrowsingResponse = generatedResponses.GetResponse("safe browsing");

                return sentimentHandler.ProcessSentiment(sentiment, safeBrowsingResponse);
            }
            




            if (keywords.ContainsKeyWord(userInput, keywords.greetings))
            {
                return "Hello " + userName + " How can I help you with cybersecurity today :) ";
            }

            

            if (keywords.ContainsKeyWord(userInput, keywords.basicResponse))
            {
                return "I am doing well, thank you for asking! How can I help you with cybersecurity today?";
            }


            if (keywords.ContainsKeyWord(userInput, keywords.purposeQuestions))
            {
                return "I am here to educate users about cybersecurity and the principles of staying safe online";
            }


          

            if (keywords.ContainsKeyWord(userInput, keywords.guidanceQuestions))
            {
                return "You can ask me about questions password security, phishing, and more cybersecurity topics!";
            }

            if (keywords.ContainsKeyWord(userInput, keywords.hackerQuestions))
            {
                return "Hackers are individuals who use their technical skills to gain unauthorized access to computer systems or networks. " +
                    "They may do this for various reasons, such as financial gain, political activism, or simply for the challenge. " +
                    "It's important to stay vigilant and protect your online information from potential hackers.";
            }

            

            if (keywords.ContainsKeyWord(userInput, keywords.fraudQuestions))
            {
                return "Online scams and frauds are deceptive schemes designed to trick individuals into giving away personal information, money, or access to their accounts. " +
                    "Common types of online scams include phishing emails, fake websites, and fraudulent phone calls. " +
                    "To protect yourself from online scams, be cautious when sharing personal information, verify the legitimacy of websites and emails, and never give out sensitive information to untrusted sources.";
            }

            //(GeeksforGeeks, 2025)

            
            return "I'm sorry " + userName + ", I did not understand your question. Please try asking about cybersecurity topics like passwords, phishing, or privacy.";

            

        }
    }
}


/* REFERENCE LIST
 * 
 * GeeksforGeeks (2025) C# Dictionary ContainsKey() Method. [Online]. Available at: https://www.geeksforgeeks.org/c-sharp/c-sharp-dictionary-containskey-method/
 [Accessed 2 May 2026].
 */
