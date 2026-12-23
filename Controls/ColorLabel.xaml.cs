using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EjerciciosUserControl.Controls
{
    public partial class ColorLabel : UserControl
    {
        public static readonly DependencyProperty TextoProperty =
            DependencyProperty.Register(nameof(Texto), typeof(string),
                typeof(ColorLabel), new PropertyMetadata(""));

        public static readonly DependencyProperty ColorDeFondoProperty =
            DependencyProperty.Register(nameof(ColorDeFondo), typeof(SolidColorBrush),
                typeof(ColorLabel), new PropertyMetadata(Brushes.LightGray));

        public string Texto
        {
            get { return (string)GetValue(TextoProperty); }
            set { SetValue(TextoProperty, value); }
        }

        public SolidColorBrush ColorDeFondo
        {
            get { return (SolidColorBrush)GetValue(ColorDeFondoProperty); }
            set { SetValue(ColorDeFondoProperty, value); }
        }

        public ColorLabel()
        {
            InitializeComponent();
        }
    }
}
