using SpotDifferenceGame.Algorithms;
using SpotDifferenceGame.Constants;
using SpotDifferenceGame.Enums;
using SpotDifferenceGame.Utils;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Image = System.Windows.Controls.Image;

namespace SpotDifferenceGame.GameUI
{
    public partial class GameStartPage : Page
    {
        // private DispatcherTimer _timer;
        private int _timeLeft;
        private bool _isGameEnd = false;

        private int _remainingAttempts = 0;
        private int _remainingDiffs = 0;

        private static int width = 530;
        private static int height = 350;

        public Algorithm _algorithm;
        private Bitmap _workingImg1;
        private Bitmap _workingImg2;
        private UiSoundPlayer _uiSoundPlayer;
        private int _diffs = -1;

        public GameModesEnum? Mode
        {
            get { return (GameModesEnum?)GetValue(ModeProperty); }
            set { SetValue(ModeProperty, value); }
        }

        public DifficultyLevelsEnum? Level
        {
            get { return (DifficultyLevelsEnum?)GetValue(LevelProperty); }
            set { SetValue(LevelProperty, value); }
        }

        public string firstPath
        {
            get => (string)GetValue(FirstImagePathProperty);
            set => SetValue(FirstImagePathProperty, value);
        }
        public string secondPath
        {
            get => (string)GetValue(SecondImagePathProperty);
            set => SetValue(SecondImagePathProperty, value);
        }

        public GameStartPage(GameModesEnum? mode, DifficultyLevelsEnum? level, string firstImagePath, string secondImagePath)
        {
            InitializeComponent();
            Mode = mode;
            Level = level;
            firstPath = firstImagePath;
            secondPath = secondImagePath;
            _uiSoundPlayer = new UiSoundPlayer(AppConstants.voices["success"], AppConstants.voices["wrong"], AppConstants.voices["tick"]);
            if (Level == DifficultyLevelsEnum.Custom)
                LoadFromCustomPaths();
            else
                LoadImages(Level);

            SetValues(Level, Mode);
        }


        public static readonly DependencyProperty ModeProperty =
            DependencyProperty.Register("Mode", typeof(GameModesEnum?), typeof(GameStartPage), new PropertyMetadata(null, OnModeChanged));

        public static readonly DependencyProperty LevelProperty =
            DependencyProperty.Register("Level", typeof(DifficultyLevelsEnum?), typeof(GameStartPage), new PropertyMetadata(null, OnLevelChanged));

        private static void OnModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((GameStartPage)d).UpdateDisplay();
        }

        private static void OnLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((GameStartPage)d).UpdateDisplay();
            var control = d as GameStartPage;
            control?.LoadImages((DifficultyLevelsEnum?)e.NewValue);
        }

        // Dependency Property for FirstImagePath
        public static readonly DependencyProperty FirstImagePathProperty = DependencyProperty.Register("firstPath", typeof(string), typeof(GameStartPage), new PropertyMetadata(null, OnFirstImagePathChanged));

        private static void OnFirstImagePathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((GameStartPage)d).LoadFromCustomPaths();
        }

        // Dependency Property for SecondImagePath
        public static readonly DependencyProperty SecondImagePathProperty = DependencyProperty.Register("secondPath", typeof(string), typeof(GameStartPage), new PropertyMetadata(null, OnSecondImagePathChanged));

        private static void OnSecondImagePathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((GameStartPage)d).LoadFromCustomPaths();
        }


        /// /////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private (Bitmap, Bitmap) compressImages(Bitmap img1, Bitmap img2)
        {
            return (
                ImageProcessor.ProcessImage(img1, width, height),
                ImageProcessor.ProcessImage(img2, width, height)
            );
        }

        void initialClickingData(Bitmap img1, Bitmap img2)
        {
            (img1, img2) = compressImages(img1, img2);

            Debug.Print(img1.Width.ToString());
            Debug.Print(img2.Height.ToString());

            _algorithm = new Algorithm(img1, img2);
            _diffs = _algorithm.Regions.Count;
            _workingImg1 = img1;
            _workingImg2 = img2;
        }

        private void LoadImages(DifficultyLevelsEnum? level)
        {
            if (!level.HasValue || level == DifficultyLevelsEnum.Custom)
                return;

            if (AppConstants.Images.ContainsKey(level.Value))
            {
                var images = AppConstants.Images[level.Value];

                if (images.Count >= 2)
                {
                    try
                    {
                        string assemblyName = typeof(GameStartPage).Assembly.GetName().Name;

                        leftImage.Source = new BitmapImage(
                            new Uri($"pack://application:,,,/{assemblyName};component{images[0]}", UriKind.Absolute));

                        rightImage.Source = new BitmapImage(
                            new Uri($"pack://application:,,,/{assemblyName};component{images[1]}", UriKind.Absolute));

                        initialClickingData(ToBitmap((BitmapImage)leftImage.Source), ToBitmap((BitmapImage)rightImage.Source));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to load default images.");
                        Console.WriteLine("Error loading default images: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("No image data found for selected level.");
            }
        }

        private void LoadFromCustomPaths()
        {
            try
            {
                leftImage.Source = new BitmapImage(new Uri(firstPath));
                rightImage.Source = new BitmapImage(new Uri(secondPath));
                initialClickingData(ToBitmap((BitmapImage)leftImage.Source), ToBitmap((BitmapImage)rightImage.Source));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading custom images: " + ex.Message);
            }
        }

        private bool _isTimerRunning;
        private const double FramesPerSecond = 60.0;
        private DateTime _lastFrameTime;


        public void SetValues(DifficultyLevelsEnum? level, GameModesEnum? mode)
        {
            txtLevel.Text = level.Value.ToString();
            _remainingDiffs = GetDiffCount(Level.Value);
            txtDiffs.Text = _remainingDiffs.ToString();

            if (Mode == GameModesEnum.TimerMode)
            {
                StartFrameBasedTimer(GetTimeLimit((DifficultyLevelsEnum)level));
                _uiSoundPlayer.StartTick();

            }
            else if (Mode == GameModesEnum.AttemptsNumberMode)
            {
                _remainingAttempts = GetAttemptLimit(Level.Value);
                txtTimeOrAttempts.Text = $"Attempts left : {_remainingAttempts} attempts";
            }
        } 
    
        private void StartFrameBasedTimer(int totalSeconds)
        {
            _timeLeft = totalSeconds;
            _isTimerRunning = true;
            _lastFrameTime = DateTime.Now;

            CompositionTarget.Rendering += CompositionTarget_Rendering;
        }
        private void CompositionTarget_Rendering(object sender, EventArgs e)
        {
            if (!_isTimerRunning || _isGameEnd) return;

            var now = DateTime.Now;
            var elapsedFrames = (now - _lastFrameTime).TotalMilliseconds / (1000.0 / FramesPerSecond);

            if (elapsedFrames >= 60 && !_isGameEnd)
            {
                _timeLeft--;

                // Reset last frame counter
                _lastFrameTime = now;

                // Update display only when needed
                int minutes = _timeLeft / 60;
                int seconds = _timeLeft % 60;
                txtTimeOrAttempts.Text = $"Time: {minutes}:{seconds:D2}";

                // Play tick sound every 40 seconds
                if (_timeLeft % 40 == 0)
                {
                    _uiSoundPlayer.StartTick();
                }
            }

            // Check if time is up
            if (_timeLeft <= 0)
            {
                _isTimerRunning = false;
                CompositionTarget.Rendering -= CompositionTarget_Rendering;
                txtTimeOrAttempts.Text = "Time's up!";
                OnGameEnd(false);
            }
        }

        private void OnGameEnd(bool isWin)
        {
            _isGameEnd = true;
            string message = isWin ? "You Win !" : "You Lose !";
            _uiSoundPlayer.StopTick();
            var resultDialog = new GameResultDialog(message);
            bool? dialogResult = resultDialog.ShowDialog();

            if (dialogResult == true && resultDialog.IsRetry)
            {
                // User clicked 
                Frame frame = (Frame)Application.Current.MainWindow.Content;
                var gamePage = new GameMainPage();
                frame.Navigate(gamePage);
            }
            else
            {
                // User clicked Exit
                Application.Current.Shutdown();
            }

        }

        public void UpdateDisplay()
        {
            if (!Mode.HasValue || !Level.HasValue) return;

            txtLevel.Text = Level.Value.ToString();

            int diffCount = GetDiffCount(Level.Value);
            txtDiffs.Text = diffCount.ToString();

            if (Mode == GameModesEnum.TimerMode)
            {
                int time = GetTimeLimit(Level.Value);
                txtTimeOrAttempts.Text = $"  Time : {time} min";
            }
            else if (Mode == GameModesEnum.AttemptsNumberMode)
            {
                int attempts = GetAttemptLimit(Level.Value);
                txtTimeOrAttempts.Text = $"Attempts left : {attempts} attempts";
            }
        }

        public int GetDiffCount(DifficultyLevelsEnum level)
        {
            switch (level)
            {
                case DifficultyLevelsEnum.Easy: return 5;
                case DifficultyLevelsEnum.Medium: return 5;
                case DifficultyLevelsEnum.Hard: return 5;
                default: return _diffs;
            }
        }

        public int GetTimeLimit(DifficultyLevelsEnum level)
        {
            switch (level)
            {
                case DifficultyLevelsEnum.Easy: return 60;
                case DifficultyLevelsEnum.Medium: return 120;
                case DifficultyLevelsEnum.Hard: return 180;
                default: return _diffs * 15 ;
            }
        }

        public int GetAttemptLimit(DifficultyLevelsEnum level)
        {
            switch (level)
            {
                case DifficultyLevelsEnum.Easy: return 8;
                case DifficultyLevelsEnum.Medium: return 8;
                case DifficultyLevelsEnum.Hard: return 8;
                default: return _diffs * 2;
            }
        }

        public void updateRemainingAttempts()
        {
            txtTimeOrAttempts.Text = $"Attempts left : {_remainingAttempts} attempts";
        }


        public void updateRemainingDiffs()
        {
            txtDiffs.Text = _remainingDiffs.ToString();
        }

        // HANDLE CLICKING :
        private void UpdateImagesWithHighlight()
        {
            // Convert modified Bitmaps back to ImageSource
            leftImage.Source = ConvertBitmapToImageSource(_workingImg1);
            rightImage.Source = ConvertBitmapToImageSource(_workingImg2);
        }

        private ImageSource ConvertBitmapToImageSource(Bitmap bitmap)
        {
            var memory = new MemoryStream();
            bitmap.Save(memory, ImageFormat.Png);
            memory.Position = 0;

            var bitmapImage = new BitmapImage();
            bitmapImage.BeginInit();
            bitmapImage.StreamSource = memory;
            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            bitmapImage.EndInit();
            return bitmapImage;
        }

        private static Bitmap ToBitmap(BitmapImage bitmapImage)
        {
            using (var outStream = new MemoryStream())
            {
                // Save to MemoryStream in PNG format
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmapImage));

                encoder.Save(outStream);
                outStream.Position = 0;

                // Create a new Bitmap from the stream
                return new Bitmap(outStream);
            }
        }

        private void OnImageClick(object sender, MouseButtonEventArgs e)
        {
            Image img = sender as Image;
            var pos = e.GetPosition(img);

            // Convert pixel coordinates to integer values
            int x = (int)Math.Round(pos.X);
            int y = (int)Math.Round(pos.Y);

            // Adjust based on actual image size and control scaling if needed
            int space = 5; // search radius around click
            int regionId = _algorithm.RegionAt(x, y, space);

            if (regionId != 0)
            {
                UpdateImagesWithHighlight();
                _remainingDiffs--;
                _uiSoundPlayer.PlaySuccessAsync();
                updateRemainingDiffs();
                
                if (_remainingDiffs == 0)
                {
                    if (Mode == GameModesEnum.AttemptsNumberMode)
                    {
                        updateRemainingAttempts();
                    }
                    OnGameEnd(true);
                }
            }
            else _uiSoundPlayer.PlayWrongAsync();

            if (Mode == GameModesEnum.AttemptsNumberMode)
            {
                if (_remainingAttempts > 0)
                {
                    _remainingAttempts--;
                    if (_remainingAttempts == 0 && _remainingDiffs > 0)
                    {
                        updateRemainingAttempts();
                        OnGameEnd(false);
                        return;
                    } 
                    updateRemainingAttempts();
                }
            }
        }

    }
}