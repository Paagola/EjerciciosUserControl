using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace EjerciciosUserControl.Controls
{
    public partial class NumericInput : UserControl
    {
        public static readonly DependencyProperty ValorProperty =
            DependencyProperty.Register(nameof(Valor), typeof(string),
                typeof(NumericInput), new FrameworkPropertyMetadata("",
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, null, LimpiarValor));

        public static readonly DependencyProperty MaxLengthProperty =
            DependencyProperty.Register(nameof(MaxLength), typeof(int),
                typeof(NumericInput), new PropertyMetadata(0),
                valor => (int)valor >= 0);

        public string Valor
        {
            get { return (string)GetValue(ValorProperty); }
            set { SetValue(ValorProperty, value); }
        }

        public int MaxLength
        {
            get { return (int)GetValue(MaxLengthProperty); }
            set { SetValue(MaxLengthProperty, value); }
        }

        public NumericInput()
        {
            InitializeComponent();
        }

        // Si el valor llega desde un Binding, también quitamos los caracteres que no son números.
        private static object LimpiarValor(DependencyObject control, object valor)
        {
            string texto = valor as string ?? "";
            return new string(texto.Where(char.IsDigit).ToArray());
        }

        private void EntradaDeTexto(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void PulsarTecla(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }

        private void PegarTexto(object sender, DataObjectPastingEventArgs e)
        {
            string textoPegado = e.DataObject.GetData(DataFormats.UnicodeText) as string;

            if (textoPegado == null || !textoPegado.All(char.IsDigit))
            {
                e.CancelCommand();
            }
        }
    }
}
