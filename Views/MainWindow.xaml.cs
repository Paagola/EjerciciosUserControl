using System.Windows;

namespace EjerciciosUserControl.Views
{
    public partial class MainWindow : Window
    {
        public string PrecioPremium { get; set; } = "€89.99";

        public string Cantidad { get; set; } = "12";
        public string Stock { get; set; } = "250";

        public string CodigoPostal { get; set; } = "";
        public string PINUsuario { get; set; } = "";

        public double Latitud { get; set; } = 42.81;
        public double Longitud { get; set; } = -1.64;

        public MainWindow()
        {
            InitializeComponent();

            // Los Binding de los ejemplos utilizan las propiedades de esta ventana.
            DataContext = this;
        }
    }
}
