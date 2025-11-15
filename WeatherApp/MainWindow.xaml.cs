using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace WeatherApp
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer animationTimer;
        private double sunScale = 1.0;
        private bool scaleGrowing = true;
        private double rainOffset = 0;
        public MainWindow()
        {
            InitializeComponent();
            SetupAnimations();
            ShowSunnyWeather(); 
        }
        private void SetupAnimations()
        {
            animationTimer = new DispatcherTimer();
            animationTimer.Interval = TimeSpan.FromMilliseconds(50);
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }
        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (sun.Visibility == Visibility.Visible)
            {
                if (scaleGrowing)
                {
                    sunScale += 0.02;
                    if (sunScale >= 1.2) scaleGrowing = false;
                }
                else
                {
                    sunScale -= 0.02;
                    if (sunScale <= 0.8) scaleGrowing = true;
                }
                sun.RenderTransform = new System.Windows.Media.ScaleTransform(sunScale, sunScale, 50, 50);
            }
            if (rainCanvas.Visibility == Visibility.Visible)
            {
                rainOffset += 2;
                if (rainOffset > 20) rainOffset = 0;
                rainCanvas.RenderTransform = new System.Windows.Media.TranslateTransform(0, rainOffset);
            }
        }
        private void ShowSunnyWeather()
        {
            sun.Visibility = Visibility.Visible;
            cloud.Visibility = Visibility.Collapsed;
            rainCanvas.Visibility = Visibility.Collapsed;
            tempText.Text = "+25°C";
            descText.Text = "Солнечно";
        }
        private void ShowCloudyWeather()
        {
            sun.Visibility = Visibility.Collapsed;
            cloud.Visibility = Visibility.Visible;
            rainCanvas.Visibility = Visibility.Collapsed;
            DoubleAnimation cloudAnim = new DoubleAnimation();
            cloudAnim.From = 10;
            cloudAnim.To = 30;
            cloudAnim.Duration = TimeSpan.FromSeconds(2);
            cloudAnim.AutoReverse = true;
            cloudAnim.RepeatBehavior = RepeatBehavior.Forever;
            cloud.BeginAnimation(Canvas.LeftProperty, cloudAnim);

            tempText.Text = "+18°C";
            descText.Text = "Облачно";
        }

        private void ShowRainyWeather()
        {
           
            sun.Visibility = Visibility.Collapsed;
            cloud.Visibility = Visibility.Visible;
            rainCanvas.Visibility = Visibility.Visible;
            tempText.Text = "+15°C";
            descText.Text = "Дождь";
        }
        private void Sunny_Click(object sender, RoutedEventArgs e)
        {
            ShowSunnyWeather();
        }

        private void Cloudy_Click(object sender, RoutedEventArgs e)
        {
            ShowCloudyWeather();
        }

        private void Rainy_Click(object sender, RoutedEventArgs e)
        {
            ShowRainyWeather();
        }
    }
}