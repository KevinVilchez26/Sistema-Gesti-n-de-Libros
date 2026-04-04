$word = New-Object -ComObject Word.Application
$word.Visible = $false
$doc = $word.Documents.Add()
$selection = $word.Selection

function Add-Title {
    param([string]$text)
    $selection.Font.Name = "Calibri"
    $selection.Font.Size = 16
    $selection.Font.Bold = $true
    $selection.Font.Color = 10040115 # RGB approx for a nice blue
    $selection.TypeText($text)
    $selection.TypeParagraph()
    $selection.Font.Color = -16777216 # Automatic black
    $selection.Font.Size = 11
    $selection.Font.Bold = $false
}

function Add-Subtitle {
    param([string]$text)
    $selection.TypeParagraph()
    $selection.Font.Name = "Calibri"
    $selection.Font.Size = 14
    $selection.Font.Bold = $true
    $selection.Font.Color = -16777216
    $selection.TypeText($text)
    $selection.TypeParagraph()
    $selection.Font.Size = 11
    $selection.Font.Bold = $false
}

function Add-Text {
    param([string]$text)
    $selection.Font.Name = "Calibri"
    $selection.Font.Size = 11
    $selection.TypeText($text)
    $selection.TypeParagraph()
}

function Add-Code {
    param([string]$text)
    $selection.TypeParagraph()
    
    $selection.Font.Name = "Consolas"
    $selection.Font.Size = 10
    $selection.ParagraphFormat.Shading.BackgroundPatternColor = 15132390
    
    $lines = $text -split "`n"
    foreach ($line in $lines) {
        $selection.TypeText($line.TrimEnd("`r"))
        $selection.TypeParagraph()
    }
    
    $selection.ParagraphFormat.Shading.BackgroundPatternColor = -16777216
    $selection.Font.Name = "Calibri"
    $selection.Font.Size = 11
    $selection.TypeParagraph()
}

Add-Title "Los 4 Principios de la Programación Orientada a Objetos (POO)"
Add-Text "A continuación se presentan y explican los 4 principios fundamentales de la POO, identificados dentro del código fuente del proyecto Sistema de Gestión de Libros."

Add-Subtitle "1. Encapsulamiento"
Add-Text "Concepto: El encapsulamiento es el ocultamiento del estado interno de una clase y la restricción de que las interacciones se realicen únicamente a través de propiedades y métodos públicos expuestos."
Add-Text "Captura de Código (de Models\Prestamo.cs):"
$code1 = @"
public class Prestamo
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int LibroId { get; set; }
    public DateTime FechaPrestamo { get; set; }
    public DateTime? FechaDevolucion { get; set; }
    // ...
}
"@
Add-Code $code1
Add-Text "Explicación: En la clase Prestamo, se utilizan propiedades auto-implementadas ('get; set;'). Esto es un mecanismo directo de encapsulamiento en C# donde el campo de almacenamiento real (privado) es creado, mantenido oculto, y protegido internamente por el compilador, permitiendo su acceso mediante un canal público."

Add-Subtitle "2. Abstracción"
Add-Text "Concepto: La abstracción es el principio mediante el cual se ocultan los detalles complejos de implementación y se muestran únicamente las operaciones esenciales e interfaces de uso de un objeto."
Add-Text "Captura de Código (de Forms\UsuarioForm.cs):"
$code2 = @"
public class UsuarioForm : Form
{
    // ... campos privados ...
    public UsuarioForm()
    {
        InitializeComponent();
        CargarUsuarios();
    }
    // ... métodos complejos ocultos ...
}
"@
Add-Code $code2
Add-Text "Explicación: El constructor público UsuarioForm() provee una forma sencilla de crear el formulario, abstrayendo a quien llame a esta clase de toda la complejidad interna. La creación de la interfaz gráfica y los controles (InitializeComponent) y el acceso a la base de datos subyacente (CargarUsuarios) son procesos complejos implementados como métodos privados, completamente ocultos (abstraídos) de las otras partes del programa."

Add-Subtitle "3. Herencia"
Add-Text "Concepto: La herencia permite que una nueva clase derive de una clase base ya existente, obteniendo (heredando) todas sus propiedades, campos y métodos, lo que permite una masiva reutilización de código."
Add-Text "Captura de Código (de Forms\LoginForm.cs):"
$code3 = @"
using System.Windows.Forms;

namespace LibrarySystem.Forms
{
    public class LoginForm : Form
    {
        // ...
    }
}
"@
Add-Code $code3
Add-Text "Explicación: La clase LoginForm utiliza la sintaxis ': Form' para heredar de la clase base Form proveída por el framework de Windows Forms. Al hacer esto, LoginForm automáticamente hereda cientos de métodos, eventos y propiedades gráficas preexistentes (como ShowDialog(), Resize, y toda la estructura de ventanas de Windows) sin que el programador tenga que desarrollarlas desde cero."

Add-Subtitle "4. Polimorfismo"
Add-Text "Concepto: El polimorfismo es la habilidad de utilizar el mismo interfaz o método genérico para operar objetos de diferentes tipos o clases."
Add-Text "Captura de Código (de Forms\UsuarioForm.cs):"
$code4 = @"
// Suscripción de evento
btnGuardar.Click += BtnGuardar_Click;

// Manejador del evento utilizando firma polimórfica
private void BtnGuardar_Click(object? sender, EventArgs e)
{
    if (string.IsNullOrWhiteSpace(txtNombre.Text))
    {
        // ...
    }
}
"@
Add-Code $code4
Add-Text "Explicación: El parámetro 'sender' del método manejador de eventos tiene el tipo 'object'. En C#, todas las clases derivan polimórficamente de la clase base 'object'. Esto es un claro ejemplo de 'polimorfismo paramétrico', ya que el manejador de eventos puede ser invocado automáticamente y de manera unificada por cualquier tipo de control (un botón, un formulario, un TextBox, etc) y todo funcionará de acuerdo con la misma definición del delegado EventHandler."

$savePath = "c:\DOCUMENTOS CLASES 4TO\UNHSJM - Alfabetización Tecnológica\Sistema-Gesti-n-de-Libros\Principios_POO_SistemaLibros.docx"
$doc.SaveAs([ref]$savePath, [ref]16)
$doc.Close([ref]$false)
$word.Quit()
Write-Host "Document created at $savePath"

