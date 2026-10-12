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
    }
}