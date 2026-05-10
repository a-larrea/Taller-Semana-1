using System.IO;
using System.Linq;

namespace alarreaT1.Views;

public partial class vRegistro : ContentPage
{
    public vRegistro()
    {
        InitializeComponent();
    }

    private async void btnEnviar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtIdentificacion.Text) ||
            string.IsNullOrWhiteSpace(TxtApellidos.Text) ||
            string.IsNullOrWhiteSpace(TxtNombres.Text) ||
            string.IsNullOrWhiteSpace(TxtTelefono.Text) ||
            string.IsNullOrWhiteSpace(TxtCorreo.Text) ||
            string.IsNullOrWhiteSpace(TxtConfirmarCorreo.Text))
        {
            await DisplayAlert("Error", "Debe completar todos los campos.", "Aceptar");
            return;
        }

        if (!TxtIdentificacion.Text.All(char.IsDigit))
        {
            await DisplayAlert("Error", "La cédula debe contener solo números.", "Aceptar");
            return;
        }

        if (!TxtTelefono.Text.All(char.IsDigit))
        {
            await DisplayAlert("Error", "El teléfono debe contener solo números.", "Aceptar");
            return;
        }

        if (!TxtApellidos.Text.Replace(" ", "").All(char.IsLetter))
        {
            await DisplayAlert("Error", "Los apellidos deben contener solo letras.", "Aceptar");
            return;
        }

        if (!TxtNombres.Text.Replace(" ", "").All(char.IsLetter))
        {
            await DisplayAlert("Error", "Los nombres deben contener solo letras.", "Aceptar");
            return;
        }

        if (TxtCorreo.Text != TxtConfirmarCorreo.Text)
        {
            await DisplayAlert("Error", "Los correos no coinciden.", "Aceptar");
            return;
        }

        string contenido =
            "FORMULARIO DE INSCRIPCIÓN\n\n" +
            $"Cédula: {TxtIdentificacion.Text}\n" +
            $"Apellidos: {TxtApellidos.Text}\n" +
            $"Nombres: {TxtNombres.Text}\n" +
            $"Teléfono: {TxtTelefono.Text}\n" +
            $"Correo: {TxtCorreo.Text}\n" +
            "Carrera: INFORMÁTICA\n" +
            "Modalidad: EN LÍNEA\n" +
            "Campus: Campus Matriz - Francisco Pizarro E4-142 y Marieta de Veintimilla\n";

        string ruta = Path.Combine(FileSystem.AppDataDirectory, "inscripcion.txt");

        File.WriteAllText(ruta, contenido);

        await DisplayAlert("Correcto",
            $"La inscripción fue guardada en:\n{ruta}",
            "Aceptar");
    }
}