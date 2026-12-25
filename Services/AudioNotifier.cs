
using System;
using System.IO;
using System.Media;

namespace DvoikaTerminal2.Services
{
    public class AudioNotifier
    {
        private readonly SoundPlayer _card;
        private readonly SoundPlayer _success;
        private readonly SoundPlayer _error;

        public AudioNotifier()
        {
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Sounds");

            _card = LoadSound(Path.Combine(path, "card.wav"));
            _success = LoadSound(Path.Combine(path, "success.wav"));
            _error = LoadSound(Path.Combine(path, "error.wav"));
        }

        private SoundPlayer LoadSound(string path)
        {
            if (!File.Exists(path))
            {
                return new SoundPlayer();
            }

            try
            {
                SoundPlayer player = new SoundPlayer(path);
                player.Load();
                return player;
            }
            catch
            {
                return new SoundPlayer();
            }
        }

        public void PlayBeep()
        {
            try { _card.Play(); }
            catch { SystemSounds.Beep.Play(); }
        }

        public void PlaySuccess()
        {
            try { _success.Play(); }
            catch { SystemSounds.Asterisk.Play(); }
        }

        public void PlayError()
        {
            try { _error.Play(); }
            catch { SystemSounds.Hand.Play(); }
        }
    }
}
