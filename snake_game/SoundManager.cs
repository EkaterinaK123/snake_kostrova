using System;
using System.IO;
using System.Media;

namespace snake_game
{
    /// <summary>
    /// Управляет звуками и фоновой музыкой игры.
    /// Использует SoundPlayer для эффектов и MediaPlayer для музыки.
    /// </summary>
    public class SoundManager
    {
        private SoundPlayer _sndEat;
        private SoundPlayer _sndBonus;
        private SoundPlayer _sndPortal;
        private SoundPlayer _sndCrash;

        /// <summary>Плеер для фоновой музыки (встроен в .NET Framework).</summary>
        private System.Windows.Media.MediaPlayer _mediaPlayer;

        /// <summary>Включён ли звук.</summary>
        public bool Enabled { get; set; } = true;

        private int _volume = 50;
        /// <summary>Громкость (от 0 до 100).</summary>
        public int Volume
        {
            get => _volume;
            set
            {
                _volume = value;
                if (_mediaPlayer != null) _mediaPlayer.Volume = _volume / 100.0;
            }
        }

        /// <summary>
        /// Загружает звуковые файлы из папки Sound.
        /// </summary>
        public void Load()
        {
            try
            {
                string path = AppDomain.CurrentDomain.BaseDirectory + "Sound\\";

                if (File.Exists(path + "eat.wav")) { _sndEat = new SoundPlayer(path + "eat.wav"); _sndEat.Load(); }
                if (File.Exists(path + "ding.wav")) { _sndBonus = new SoundPlayer(path + "ding.wav"); _sndBonus.Load(); }
                if (File.Exists(path + "portal.wav")) { _sndPortal = new SoundPlayer(path + "portal.wav"); _sndPortal.Load(); }
                if (File.Exists(path + "crash.wav")) { _sndCrash = new SoundPlayer(path + "crash.wav"); _sndCrash.Load(); }

                // Загрузка фоновой музыки
                if (File.Exists(path + "music.wav"))
                {
                    _mediaPlayer = new System.Windows.Media.MediaPlayer();
                    _mediaPlayer.Open(new Uri(path + "music.wav"));
                    _mediaPlayer.MediaEnded += (s, e) =>
                    {
                        _mediaPlayer.Position = TimeSpan.Zero;
                        _mediaPlayer.Play();
                    };
                    Volume = _volume; // применяем громкость
                }
            }
            catch { }
        }

        /// <summary>Проигрывает звук поедания обычной еды.</summary>
        public void PlayEat() => Play(_sndEat);

        /// <summary>Проигрывает звук бонуса.</summary>
        public void PlayBonus() => Play(_sndBonus);

        /// <summary>Проигрывает звук портала.</summary>
        public void PlayPortal() => Play(_sndPortal);

        /// <summary>Проигрывает звук проигрыша.</summary>
        public void PlayCrash() => Play(_sndCrash);

        /// <summary>
        /// Запускает фоновую музыку.
        /// </summary>
        public void PlayMusic()
        {
            if (Enabled && Volume > 0 && _mediaPlayer != null)
            {
                _mediaPlayer.Volume = Volume / 100.0;
                _mediaPlayer.Play();
            }
        }

        /// <summary>
        /// Ставит фоновую музыку на паузу.
        /// </summary>
        public void PauseMusic()
        {
            _mediaPlayer?.Pause();
        }

        /// <summary>
        /// Останавливает фоновую музыку и сбрасывает её на начало.
        /// </summary>
        public void StopMusic()
        {
            if (_mediaPlayer != null)
            {
                _mediaPlayer.Stop();
                _mediaPlayer.Position = TimeSpan.Zero;
            }
        }

        /// <summary>
        /// Внутренний метод для проигрывания звуков.
        /// </summary>
        private void Play(SoundPlayer player)
        {
            if (!Enabled || Volume <= 0 || player == null) return;
            try { player.Play(); } catch { }
        }
    }
}