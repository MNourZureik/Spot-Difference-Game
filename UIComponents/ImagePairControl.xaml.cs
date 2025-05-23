using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using SpotDifferenceGame.Constants;
using SpotDifferenceGame.Enums;

namespace SpotDifferenceGame.UIComponents
{
    public partial class ImagePairControl : UserControl
    {
        // Dependency Property for Level
        public static readonly DependencyProperty LevelProperty =
            DependencyProperty.Register(
                "Level",
                typeof(DifficultyLevelsEnum?),
                typeof(ImagePairControl),
                new PropertyMetadata(null, OnLevelChanged));

        private static void OnLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as ImagePairControl;
            control?.LoadImages((DifficultyLevelsEnum?)e.NewValue);
        }

        public DifficultyLevelsEnum? Level
        {
            get => (DifficultyLevelsEnum?)GetValue(LevelProperty);
            set => SetValue(LevelProperty, value);
        }

        // Dependency Property for FirstImagePath
        public static readonly DependencyProperty FirstImagePathProperty =
            DependencyProperty.Register(
                "firstPath",
                typeof(string),
                typeof(ImagePairControl),
                new PropertyMetadata(null, OnFirstImagePathChanged));

        private static void OnFirstImagePathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((ImagePairControl)d).LoadFromCustomPaths();
        }

        public string firstPath
        {
            get => (string)GetValue(FirstImagePathProperty);
            set => SetValue(FirstImagePathProperty, value);
        }

        // Dependency Property for SecondImagePath
        public static readonly DependencyProperty SecondImagePathProperty =
            DependencyProperty.Register(
                "secondPath",
                typeof(string),
                typeof(ImagePairControl),
                new PropertyMetadata(null, OnSecondImagePathChanged));

        private static void OnSecondImagePathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((ImagePairControl)d).LoadFromCustomPaths();
        }

        public string secondPath
        {
            get => (string)GetValue(SecondImagePathProperty);
            set => SetValue(SecondImagePathProperty, value);
        }

        public ImagePairControl()
        {
            InitializeComponent();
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
                        string assemblyName = typeof(ImagePairControl).Assembly.GetName().Name;

                        leftImage.Source = new BitmapImage(
                            new Uri($"pack://application:,,,/{assemblyName};component{images[0]}", UriKind.Absolute));

                        rightImage.Source = new BitmapImage(
                            new Uri($"pack://application:,,,/{assemblyName};component{images[1]}", UriKind.Absolute));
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
                Console.WriteLine("Hello from Custom Paths !!!---------------------------------------------------------------");
                Console.WriteLine($"first path : {firstPath} --- second Path : {secondPath}");
                leftImage.Source = new BitmapImage(new Uri(firstPath));
                rightImage.Source = new BitmapImage(new Uri(secondPath));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading custom images: " + ex.Message);
            }
        }
    }
}