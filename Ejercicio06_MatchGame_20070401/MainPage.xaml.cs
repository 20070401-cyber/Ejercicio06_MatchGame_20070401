using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;

namespace Ejercicio06_MatchGame_20070401
{
    public partial class MainPage : ContentPage
    {
        Dictionary<Label, string> emojiAsignado = new Dictionary<Label, string>();

        List<Label> allLabels = new List<Label>();
        Label labelClicked1 = null;
        Label labelClicked2 = null;

        IDispatcherTimer timer;
        int fractionsOfSecondsElapsed = 0;
        int matchesFound = 0;

        public MainPage()
        {
            InitializeComponent();

            foreach (var child in mainGrid.Children)
            {
                if (child is Label label && label != timeLabel)
                {
                    allLabels.Add(label);
                }
            }

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(0.1);
            timer.Tick += Timer_Tick;

            SetUpGame();
        }

        void SetUpGame()
        {
            List<string> animalEmoji = new List<string>()
            {
                "🐙", "🐙",
                "🐡", "🐡",
                "🐘", "🐘",
                "🐳", "🐳",
                "🐪", "🐪",
                "🦕", "🦕",
                "🦘", "🦘",
                "🦔", "🦔"
            };

            Random random = new Random();
            emojiAsignado.Clear();

            foreach (var label in allLabels)
            {
                int index = random.Next(animalEmoji.Count);
                string nextEmoji = animalEmoji[index];

                emojiAsignado[label] = nextEmoji;
                label.Text = "?";

                animalEmoji.RemoveAt(index);
            }

            labelClicked1 = null;
            labelClicked2 = null;
            matchesFound = 0;
            fractionsOfSecondsElapsed = 0;

            timeLabel.Text = "Time: 0.0";
            timer.Start();
        }

        void Label_Tapped(object sender, EventArgs e)
        {
            if (matchesFound == allLabels.Count / 2) return;

            var label = (Label)sender;

            if (label == labelClicked1) return;
            if (label.Text != "?") return;

            label.Text = emojiAsignado[label];

            if (labelClicked1 == null)
            {
                labelClicked1 = label;
            }
            else
            {
                labelClicked2 = label;

                if (emojiAsignado[labelClicked1] == emojiAsignado[labelClicked2])
                {
                    matchesFound++;
                    labelClicked1 = null;
                    labelClicked2 = null;
                }
                else
                {
                    var l1 = labelClicked1;
                    var l2 = labelClicked2;

                    labelClicked1 = null;
                    labelClicked2 = null;

                    Dispatcher.StartTimer(TimeSpan.FromSeconds(0.5), () =>
                    {
                        l1.Text = "?";
                        l2.Text = "?";
                        return false;
                    });
                }
            }
        }

        void TimeLabel_Tapped(object sender, EventArgs e)
        {
            if (matchesFound == allLabels.Count / 2)
            {
                SetUpGame();
            }
        }

        void Timer_Tick(object sender, EventArgs e)
        {
            fractionsOfSecondsElapsed++;
            timeLabel.Text = $"Time: {fractionsOfSecondsElapsed / 10.0:F1}";

            if (matchesFound == allLabels.Count / 2)
            {
                timer.Stop();
                timeLabel.Text += " - Play Again?";
            }
        }
    }
}