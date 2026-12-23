using System.Windows;
using System.Windows.Controls;

namespace EjerciciosUserControl.Controls
{
    public partial class AlertIndicator : UserControl
    {
        public static readonly DependencyProperty MensajePrincipalProperty =
            DependencyProperty.Register(nameof(MensajePrincipal), typeof(string),
                typeof(AlertIndicator), new PropertyMetadata(""));

        public static readonly DependencyProperty AlertaActivaProperty =
            DependencyProperty.Register(nameof(AlertaActiva), typeof(bool),
                typeof(AlertIndicator), new PropertyMetadata(false));

        public static readonly DependencyProperty MensajeAdvertenciaProperty =
            DependencyProperty.Register(nameof(MensajeAdvertencia), typeof(string),
                typeof(AlertIndicator), new PropertyMetadata(""));

        public string MensajePrincipal
        {
            get { return (string)GetValue(MensajePrincipalProperty); }
            set { SetValue(MensajePrincipalProperty, value); }
        }

        public bool AlertaActiva
        {
            get { return (bool)GetValue(AlertaActivaProperty); }
            set { SetValue(AlertaActivaProperty, value); }
        }

        public string MensajeAdvertencia
        {
            get { return (string)GetValue(MensajeAdvertenciaProperty); }
            set { SetValue(MensajeAdvertenciaProperty, value); }
        }

        public AlertIndicator()
        {
            InitializeComponent();
        }
    }
}
