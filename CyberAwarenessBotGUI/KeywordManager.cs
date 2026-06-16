using CyberAwarenessBotGUI;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace CyberAwarenessBotGUI
{
    internal class KeywordManager
    {


        // This class is responsible for managing keywords and phrases that the chatbot will recognize in user input.
        // It contains arrays of keywords for different categories such as
        // conversation, confusion, phishing, password, privacy, safe browsing, greetings, basic responses, purpose questions,
        // guidance questions, hacker questions, and fraud questions.
        // The ContainsKeyWord method checks if a given input string contains any of the keywords from a specified array.


        public string[] conversationQuestions = 
            { "give me another tip", "explain more", "tell me more", "another tip" };


            public string[] confusionQuestion = 
            { "i dont understand", "what", "huh", "explain again", "im confused" };

        public string[] phishingQuestions = { "phishing" };



        public string[] passwordQuestions = { "password" };


        public string[] privacyQuestions = { "privacy" };



        public string[] safeBrowsingQuestions = 
            { "safe browsing", "browsing safely" };

         public string[] greetings = 
            { "hi", "hey", "hello", "good morning", "good evening" };


        public string[] basicResponse = 
            { "how are you", " how is your day", " are you okay" };



        //return "Im sorry I did not understand your question please try again";

        public string[] purposeQuestions = 
            { "whats your purpose", "what do you do" };



        public string[] guidanceQuestions =
            { "help", "what can i ask you about" };





   public string[] hackerQuestions = 
            { "hackers", "hacking" };


    public string[] fraudQuestions = 
            { "scam", "fraud" };


        // This method checks if the input string contains any of the keywords from the specified array and returns true if it does, otherwise it returns false.
        public bool ContainsKeyWord(string input, string[] keyword)
        {
            foreach (string word in keyword)
            {
                if (input.Contains(word))
                {
                    return true;
                }
            }

            return false;

        }










    }
    }
