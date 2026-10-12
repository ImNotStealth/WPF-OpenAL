using OpenALWrapper;
using System.Diagnostics;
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

namespace WPF_OpenAL
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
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
                Trace.WriteLine("Init ALFW: Success");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int iState;

            uint[] uiBuffer = new uint[1];
            ALFW.GenBuffers(uiBuffer);

            Trace.WriteLine(uiBuffer[0]);

            if (!ALFW.LoadWaveToBuffer("Spiderman.wav", uiBuffer[0]))
                Trace.WriteLine("Failed to load Test.wav");

            uint[] uiSource = new uint[1];
            ALFW.GenSources(uiSource);
            Trace.WriteLine(uiSource[0]);

            ALFW.Sourcei(uiSource[0], ALFW.AL_BUFFER, (int)uiBuffer[0]);
            ALFW.Sourcei(uiSource[0], ALFW.AL_LOOPING, 1);

            ALFW.SourcePlay(uiSource[0]);
        }
    }
}