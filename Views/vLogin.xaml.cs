namespace alarreaT1.Views;

public partial class vLogin : ContentPage
{
    public vLogin()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        if (txtUsuario.Text == "admin" && txtClave.Text == "1234")
        {
            await Navigation.PushAsync(new vRegistro());
        }
        else
        {
            await DisplayAlert("Error", "Usuario o contraseña incorrectos", "Aceptar");
        }
    }
}