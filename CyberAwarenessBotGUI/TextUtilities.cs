using System;
using System.Collections.Generic;
using System.Text;

namespace CyberAwarenessBotGUI
{
    internal class TextUtilities
    {
        public static void Type(string p_input, int p_delay)
        {
            char[] letters = p_input.ToCharArray();

            foreach (char c in letters)
            {
                Console.Write(c);
                Thread.Sleep(p_delay);
            }
            Console.WriteLine("\n");

            // (logicandchaos, 2023)
        }
    }
}

/* REFERENCE LIST
    * 
    * logicandchaos (2023) Animate Text in C# Console Applications: A Step-by-Step Tutorial. Available at: https://logicandchaos.itch.io/endless-prose/devlog/488908/animate-text-in-c-console-applications-a-step-by-step-tutorial
    (Accessed 27 March 2026).
    */


