using System.Windows;
using System.Windows.Controls;

namespace EjerciciosUserControl.Controls
{
    public partial class FixedLengthInput : UserControl
    {
        public static readonly DependencyProperty ValorProperty =
            DependencyProperty.Register(nameof(Valor), typeof(string),
                typeof(FixedLengthInput), new FrameworkPropertyMetadata("",
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static readonly DependencyProperty LongitudMáximaProperty =
            DependencyProperty.Register(nameof(LongitudMáxima), typeof(int),
                typeof(FixedLengthInput), new PropertyMetadata(8),
                valor => (int)valor > 0);

        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.Register(nameof(Placeholder), typeof(string),
                typeof(FixedLengthInput), new PropertyMetadata(""));

        public string Valor
        {
            get { return (string)GetValue(ValorProperty); }
            set { SetValue(ValorProperty, value); }
        }

        public int LongitudMáxima
        {
            get { return (int)GetValue(LongitudMáximaProperty); }
            set { SetValue(LongitudMáximaProperty, value); }
        }

        public string Placeholder
        {
            get { return (string)GetValue(PlaceholderProperty); }
            set { SetValue(PlaceholderProperty, value); }
        }

        public FixedLengthInput()
        {
            InitializeComponent();
        }
    }
}
