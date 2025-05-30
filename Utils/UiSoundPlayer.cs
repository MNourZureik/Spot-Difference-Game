using NAudio.Wave;
using System;
using System.Threading;
using System.Threading.Tasks;


namespace SpotDifferenceGame.Utils
{
    /// <summary>
    /// Plays three short UI sounds: Success, Wrong, and a Tick.
    /// </summary>
    public class UiSoundPlayer : IDisposable
    {
        // ---------- Public API ----------

        /// <summary>Master volume 0.0-1.0 (ignored when muted).</summary>
        public float Volume
        {
            get { return _volume; }
            set { _volume = Clamp(value, 0f, 1f); }
        }

        /// <summary>True ⇒ silence all playback without losing the Volume value.</summary>
        public bool IsMuted
        {
            get { return _isMuted; }
            set { _isMuted = value; }
        }

        public Task PlaySuccessAsync() { return PlayOneShotAsync(_successPath, EffectiveVolume()); }
        public Task PlayWrongAsync() { return PlayOneShotAsync(_wrongPath, EffectiveVolume()); }

        private WaveOutEvent _tickOut;
        private AudioFileReader _tickReader;
        private CancellationTokenSource _tickCts;
        public void StartTick()
        {
            if (_tickCts != null && !_tickCts.IsCancellationRequested)
                return; // Already playing — ignore or log
            _tickReader = new AudioFileReader(_tickPath) { Volume = EffectiveVolume() };
            _tickOut = new WaveOutEvent();
            _tickOut.Init(_tickReader);

            _tickCts = new CancellationTokenSource();
            _= Task.Run(async () =>
            {
                while (_tickCts != null && !_tickCts.IsCancellationRequested)
                {
                    _tickReader.Position = 0; // rewind
                    _tickReader.Volume = EffectiveVolume(); // <== Update volume before each play
                    _tickOut.Play();

                    while (_tickOut != null && _tickOut.PlaybackState != null && _tickOut.PlaybackState == PlaybackState.Playing &&
                           !_tickCts.IsCancellationRequested)
                    {
                        _tickReader.Volume = EffectiveVolume(); // <== Live update
                        await Task.Delay(100); // check volume ~10x per second
                    }

                    //await Task.Delay(1000, _tickCts.Token);
                }
            }, _tickCts.Token);
        }

        public void StopTick()
        {
            // Cancel playback loop
            if (_tickCts != null && !_tickCts.IsCancellationRequested)
            {
                _tickCts.Cancel();
            }

            // Wait a moment to allow the loop to exit gracefully
            Thread.Sleep(50);

            // Dispose safely (check null again in case of race condition)
            if (_tickOut != null)
            {
                _tickOut.Stop();
                _tickOut.Dispose();
                _tickOut = null;
            }

            if (_tickReader != null)
            {
                _tickReader.Dispose();
                _tickReader = null;
            }

            if (_tickCts != null)
            {
                _tickCts.Dispose();
                _tickCts = null;
            }
        }

        // ---------- Construction & disposal ----------

        public UiSoundPlayer(
            string successPath, string wrongPath, string tickPath,
            float initialVolume = 0.8f)
        {
            _successPath = successPath;
            _wrongPath = wrongPath;
            _tickPath = tickPath;
            _volume = Clamp(initialVolume, 0f, 1f);
        }

        public void Dispose() { StopTick(); }

        // ---------- Private fields ----------

        private readonly string _successPath;
        private readonly string _wrongPath;
        private readonly string _tickPath;

        private float _volume = 1f;
        private bool _isMuted;

        // ---------- Implementation helpers ----------

        private static Task PlayOneShotAsync(string path, float volume)
        {
            return Task.Run(() =>
            {
                try
                {
                    Console.WriteLine($"[DEBUG] Trying to play: {path} with volume: {volume}");

                    using (var reader = new AudioFileReader(path) { Volume = volume })
                    using (var output = new WaveOutEvent())
                    {
                        output.Init(reader);
                        output.Play();

                        Console.WriteLine("[DEBUG] Playback started");

                        while (output.PlaybackState == PlaybackState.Playing)
                        {
                            Thread.Sleep(1000);
                        }

                        Console.WriteLine("[DEBUG] Playback finished");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERROR] Failed to play sound '{path}': {ex.Message}");
                }
            });
        }

        private float EffectiveVolume() { return _isMuted ? 0f : _volume; }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
