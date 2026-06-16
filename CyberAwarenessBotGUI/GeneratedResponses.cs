using System;
using System.Collections.Generic;
using System.Text;

namespace CyberAwarenessBotGUI
{
    internal class GeneratedResponses
    {

        private Random random;

        private List<string> passwordResponses;

        private List<string> phishingResponses;

        private List<string> privacyResponses;
        
        private List<string> safeBrowsingResponses;

        //(GeeksforGeeks, 2025)




        // Constructor to initialize the response lists and random generator
        public GeneratedResponses()
        {
            random = new Random();

            passwordResponses = new List<string>()
            {
                "Use at least 12 characters with a mix of letters, numbers, and symbols.",
                "Avoid using personal information like birthdays in your password.",
                "Use a unique password for every account to stay safe and secure."
            };


            phishingResponses = new List<string>()
            {
                "Be careful with emails that request personal details.",
                "Don’t open links from unknown or suspicious senders.",
                "Always check the sender’s email address before responding.",
                "Legitimate banks will never ask for your password via email.",
                "Avoid opening unexpected email attachments."

            };

            privacyResponses = new List<string>()
            {
                "Share as little personal information online as possible.",
                "Regularly check and update your social media privacy settings.",
                "Think carefully before posting anything publicly on the internet."
            };

            safeBrowsingResponses = new List<string>()
            {
                "Don’t click on links that look suspicious or come from unknown sources.",
                "Make sure websites are secure by checking for “https” in the address.",
                "Regularly update your browser and antivirus software for better protection."
            };

            // (GeeksforGeeks, 2025) 




        }


        // This method takes a list of responses and returns a random one from the list
        private string GetRandomResponse(List<string> responses)
        {
            int index = random.Next(responses.Count);
            return responses[index];
        }

        // This method takes the user's input and checks for keywords to determine which topic they are asking about, then returns a random response from the appropriate list
        public string GetResponse(string response)
        {

            if(string.IsNullOrEmpty(response))
            {
                return "Please ask me a cybersecurity question";
            }

           
            switch (response)
            {

                case "password":
                    return GetRandomResponse(passwordResponses);

                case "privacy":
                    return GetRandomResponse(privacyResponses);

                case "safe browsing":
                    return GetRandomResponse(safeBrowsingResponses);

                case "phishing":
                    return GetRandomResponse(phishingResponses);    

                default:
                    return "Sorry, I don't have information on that topic.";
            }
        }





    }
}


/* REFERENCE LIST
 * 
 * GeeksforGeeks (2025) Dictionary in C#. [Online]. Available at: https://www.geeksforgeeks.org/c-sharp/dictionary-in-c-sharp/
 [Accessed 1 May 2026].
 */