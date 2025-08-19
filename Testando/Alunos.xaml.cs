namespace Testando;

public partial class Alunos : ContentPage
{
    public Alunos()
    {
        InitializeComponent();
    }

    private bool isMarked = false;

    private void XButton_Clicked(object sender, EventArgs e)
    {
        //código para que ao clickar na checkbox, ela possa trocar a cor de fundo para vermelho
        //dependendo da checkbox que for selecionada

        isMarked = !isMarked; // Inverte o estado

        if (isMarked)
        {
            AlunoFrame.BackgroundColor = Colors.Red;
            AlunoLabel.TextColor = Colors.White;
        }
        else
        {
            AlunoFrame.BackgroundColor = Colors.White;
            AlunoLabel.TextColor = Colors.Black;
        }
    }
    private void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (e.Value) // Se a CheckBox for marcada
        {
            // Aplica estilo da CheckBox
            AlunoFrame.BackgroundColor = Colors.Blue;
            AlunoLabel.TextColor = Colors.White;

            // Desativa a ImageButton se estiver ativa
            if (isMarked)
            {
                isMarked = false;
                // Volta ao estilo padrão da ImageButton
                AlunoFrame.BackgroundColor = Colors.Blue; // mantém o estilo da CheckBox
                AlunoLabel.TextColor = Colors.White;
            }
        }
        else // Se desmarcada
        {
            AlunoFrame.BackgroundColor = Colors.White;
            AlunoLabel.TextColor = Colors.Black;
        }
    }

    private void CheckBox_CheckedChanged_1(object sender, CheckedChangedEventArgs e)
    {

        // Impõe o estilo da CheckBox imediatamente
        AlunoFrame.BackgroundColor = Colors.White;
        AlunoLabel.TextColor = Colors.Black;

        // Se quiser manter a lógica de cor azul quando marcada, pode ajustar assim:
        if (e.Value) // Se marcada
        {
            AlunoFrame.BackgroundColor = Colors.Blue;
            AlunoLabel.TextColor = Colors.White;
        }
    }
}