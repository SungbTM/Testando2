namespace Testando;


public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();

        Application.Current.MainPage = new MainPage();

    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (entryUsuario.Text == "admin" && entrySenha.Text == "123")
        {
            Application.Current.MainPage = new MainPage(); // ou qualquer outra página
        }
        else
        {
            await DisplayAlert("Erro", "Usuário ou senha inválidos", "OK");
        }
    }

}