using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenALWrapper;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace WPF_OpenAL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public uint[] uiBuffer = new uint[1];
        uint[] uiSource = new uint[1];

        private DispatcherTimer _timer;
        private bool _isDragging;
        public MainWindow()
        {
            InitializeComponent();

            Trace.WriteLine("Init ALFW");
            ALFW.Init();
            if (!ALFW.InitOpenAL())
            {
                Trace.WriteLine("Init ALFW: Failed");
                ALFW.Shutdown();
            }
            else
            {
                Trace.WriteLine("Init ALFW: Success");
                ALFW.GenBuffers(uiBuffer);
                ALFW.GenSources(uiSource);
            }

            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }
        private static string FormatTime(double seconds)
        {
            int total = (int)seconds;         
            int min = total / 60;
            int sec = total % 60;
            return $"{min}:{sec:D2}";          
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (_isDragging) return;              
            if (ALFW.GetSourcei(uiSource[0], ALFW.AL_SOURCE_STATE) == ALFW.AL_PLAYING)
            {
                float duration = ALFW.GetLength(uiBuffer[0]);
                if (duration > 0)
                {
                    TimeSlider.Value = ALFW.GetOffsetSeconds(uiSource[0]) / duration;
                    double offset = ALFW.GetOffsetSeconds(uiSource[0]);

                    Timer.Content = $"{FormatTime(offset)} / {FormatTime(duration)}";
                }
                else
                {
                    TimeSlider.Value = 0;
                }
            }
            
        }


        private void Button_Click_Play(object sender, RoutedEventArgs e)
        {
            if (SongList.SelectedItem == null)
                return;

            ALFW.SourceStop(uiSource[0]);
            ALFW.Sourcei(uiSource[0], ALFW.AL_BUFFER, 0);

            string[] split = SongList.SelectedItem.ToString().Split(".");
            string extension = split[split.Length - 1];

            if (extension == "wav")
            {
                if (!ALFW.LoadWaveToBuffer(SongList.SelectedItem.ToString(), uiBuffer[0]))
                    Trace.WriteLine("Failed to load " + SongList.SelectedItem.ToString());
            }
            else if (extension == "ogg")
            {
                if (!ALFW.LoadOggToBuffer(SongList.SelectedItem.ToString(), uiBuffer[0]))
                    Trace.WriteLine("Failed to load " + SongList.SelectedItem.ToString());
            }
            ALFW.Sourcei(uiSource[0], ALFW.AL_BUFFER, (int)uiBuffer[0]);
            ALFW.Sourcei(uiSource[0], ALFW.AL_LOOPING, 1);

            ALFW.SourcePlay(uiSource[0]);
        }

        private void FileButton_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();

            dlg.DefaultExt = "*";
            dlg.Filter = "All files|*.*|Wave (*.wav)|*.wav|OGG Files (*.ogg)|*.ogg";
            dlg.Multiselect = true;
            Nullable<bool> result = dlg.ShowDialog();

            if (result == true)
            {
                foreach (string s in dlg.FileNames)
                {
                    SongList.Items.Add(s);
                }
            }
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.SaveFileDialog dlg = new Microsoft.Win32.SaveFileDialog();

            dlg.DefaultExt = ".json";
            dlg.Filter = "Json|*.*";
            dlg.Title = "Save playlist";
            Nullable<bool> result = dlg.ShowDialog();

            if (result == false)
                return;

            JObject json = new JObject
            {
                ["Tracks"] = JArray.FromObject(SongList.Items)
            };

            File.WriteAllText(dlg.FileName, json.ToString(Formatting.Indented));
        }

        private void ImportButton_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();

            dlg.DefaultExt = ".json";
            dlg.Filter = "Json|*.*";
            dlg.Title = "Open playlist";
            Nullable<bool> result = dlg.ShowDialog();

            if (result == false)
                return;

            JObject json = JObject.Parse(File.ReadAllText(dlg.FileName));

            if (json.GetValue("Tracks") == null)
                return;

            SongList.Items.Clear();
            foreach (string s in json.GetValue("Tracks").ToObject<List<string>>())
                SongList.Items.Add(s);
        }

        private void SongList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Trace.WriteLine(SongList.SelectedItem);
        }

        private void Button_Click_Pause(object sender, RoutedEventArgs e)
        {
            ALFW.SourcePause(uiSource[0]);
        }

        private void Button_Click_Stop(object sender, RoutedEventArgs e)
        {
            ALFW.SourceStop(uiSource[0]);
        }

        private void Button_Click_Resume(object sender, RoutedEventArgs e)
        {
            ALFW.SourcePlay(uiSource[0]);
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ALFW.Sourcef(uiSource[0], ALFW.AL_GAIN, (float)VolumeSlider.Value);

        }

        private void TimeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            ALFW.Sourcef(uiSource[0], ALFW.AL_SEC_OFFSET, (float)TimeSlider.Value * ALFW.GetLength(uiBuffer[0]));
        }
    }
}