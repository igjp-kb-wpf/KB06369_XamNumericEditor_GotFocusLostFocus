using Infragistics.Windows.Editors;
using System.Windows;
using System.Windows.Input;

namespace KB6369_SampleApp1
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void xamNumericEditor1_GotFocus(object sender, RoutedEventArgs e)
        {
            // XamNumericEditorの内部エディタにフォーカスが当たった場合、Trueとする。
            if (e.OriginalSource.GetType() != typeof(XamNumericEditor))
            {
                System.Diagnostics.Debug.WriteLine("GotFocus");
            }
        }

        private void xamNumericEditor1_LostFocus(object sender, RoutedEventArgs e)
        {
            // XamNumericEditorの内部エディタからフォーカスが外れた場合、Trueとする。
            // また、Escapeキー押下の操作を考慮に入れる。
            if (e.OriginalSource.GetType() != typeof(XamNumericEditor) && Keyboard.IsKeyDown(Key.Escape) == false
                || Keyboard.IsKeyDown(Key.Escape)
                )
            {
                System.Diagnostics.Debug.WriteLine("LostFocus");
            }
        }
    }
}
