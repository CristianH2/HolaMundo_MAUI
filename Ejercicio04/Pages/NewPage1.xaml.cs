namespace Ejercicio04.Pages;

public partial class NewPage1 : ContentPage
{
	public NewPage1()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		string nombre = BindingContext as string;
		if (!string.IsNullOrEmpty(nombre))
		{
            LabelNombre.Text = $"Bienvenido, {nombre}!";
		}
	}
}