using System;
using System.Collections.Generic;
using System.Text;
using System.Media;
using System.IO;

namespace CyberAwarenessBotGUI
{
    internal class SoundManager
    {
        //reference this

        public void PlayGreeting()
        {

            SoundPlayer player = new SoundPlayer("GreetingAudio.wav");

            player.Play();
        }
    }
}
