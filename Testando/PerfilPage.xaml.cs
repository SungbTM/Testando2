namespace Testando;

public partial class PerfilPage : ContentPage
{
    public PerfilPage()
    {
        InitializeComponent();
    }

    private async void OnDeslogarClicked(object sender, EventArgs e)
    {
        // Volta para a tela de login
        Application.Current.MainPage = new LoginPage();
    }
}
