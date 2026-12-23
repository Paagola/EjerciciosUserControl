using System.Windows;
using System.Windows.Controls;

namespace EjerciciosUserControl.Controls
{
    public partial class CoordinateDisplay : UserControl
    {
        public static readonly DependencyProperty TituloProperty =
            DependencyProperty.Register(nameof(Titulo), typeof(string),
                typeof(CoordinateDisplay), new PropertyMetadata(""));

        public static readonly DependencyProperty CoordenadaXProperty =
            DependencyProperty.Register(nameof(CoordenadaX), typeof(double),
                typeof(CoordinateDisplay), new PropertyMetadata(0.0));

        public static readonly DependencyProperty CoordenadaYProperty =
            DependencyProperty.Register(nameof(CoordenadaY), typeof(double),
                typeof(CoordinateDisplay), new PropertyMetadata(0.0));

        public string Titulo
        {
            get { return (string)GetValue(TituloProperty); }
            set { SetValue(TituloProperty, value); }
        }

        public double CoordenadaX
        {
            get { return (double)GetValue(CoordenadaXProperty); }
            set { SetValue(CoordenadaXProperty, value); }
        }

        public double CoordenadaY
        {
            get { return (double)GetValue(CoordenadaYProperty); }
            set { SetValue(CoordenadaYProperty, value); }
        }

        public CoordinateDisplay()
        {
            InitializeComponent();
        }
    }
}
