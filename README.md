# Ejercicios de UserControl

Proyecto WPF en C# (.NET 8) con los seis ejercicios de propiedades de dependencia.

## Cómo abrirlo

Abrir `EjerciciosUserControl.sln` en Visual Studio 2022, con la carga de trabajo de desarrollo de escritorio de .NET instalada, y pulsar F5.

## Controles

| Ejercicio | Control | Propiedades |
|---|---|---|
| 1 | ColorLabel | Texto, ColorDeFondo |
| 2 | PriceCard | Precio, Descripcion |
| 3 | NumericInput | Valor, MaxLength |
| 4 | AlertIndicator | MensajePrincipal, AlertaActiva, MensajeAdvertencia |
| 5 | FixedLengthInput | Valor, LongitudMáxima, Placeholder |
| 6 | CoordinateDisplay | Titulo, CoordenadaX, CoordenadaY |

Cada control tiene un archivo XAML con el diseño y otro C# con sus propiedades de dependencia. Los enlaces a las propiedades del propio control se hacen mediante `ElementName`. En MainWindow hay dos ejemplos de cada ejercicio para comprobar el funcionamiento.

## Cómo probarlo

- Escribir y pegar números, letras y espacios en los campos numéricos. La cantidad admite tres dígitos y el stock seis.
- Marcar y desmarcar la casilla de advertencia. El mensaje de alerta aparece y desaparece.
- Escribir en los campos de código postal y PIN hasta comprobar sus límites de ocho y cuatro caracteres. Al vaciar los campos vuelve a aparecer el texto de ayuda.

Los precios, las etiquetas y las coordenadas muestran distintas configuraciones del mismo UserControl. Las propiedades Valor usan enlaces TwoWay para actualizar el dato mientras se escribe. El texto de ayuda se implementa en XAML con un TextBlock superpuesto al campo de entrada.
