using System.Windows;
using System.Windows.Controls;

namespace EjerciciosUserControl.Controls
{
    public partial class PriceCard : UserControl
    {
        public static readonly DependencyProperty PrecioProperty =
            DependencyProperty.Register(nameof(Precio), typeof(string),
                typeof(PriceCard), new PropertyMetadata(""));

        public static readonly DependencyProperty DescripcionProperty =
            DependencyProperty.Register(nameof(Descripcion), typeof(string),
                typeof(PriceCard), new PropertyMetadata(""));

        public string Precio
        {
            get { return (string)GetValue(PrecioProperty); }
            set { SetValue(PrecioProperty, value); }
        }

        public string Descripcion
        {
            get { return (string)GetValue(DescripcionProperty); }
            set { SetValue(DescripcionProperty, value); }
        }

        public PriceCard()
        {
            InitializeComponent();
        }
    }
}
