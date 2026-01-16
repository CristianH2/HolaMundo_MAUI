using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Microsoft.VisualBasic;
using System.Runtime.Intrinsics.X86;

namespace Ejercicio02
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            int numero1, numero2, suma;

            try
            {
                if (!int.TryParse(EntryNumero1.Text, out numero1))
                {
                    throw new Exception($"El {EntryNumero1.Text} no es un número");
                }
                if (!int.TryParse(EntryNumero2.Text, out numero2))
                {
                    throw new Exception($"El {EntryNumero2.Text} no es un número");
                }
                suma = numero1 + numero2;
                Toast.Make($"La suma es {suma}", ToastDuration.Long).Show();

            }
            catch (Exception ex)
            {
                Toast.Make($"Error: {ex.Message}", ToastDuration.Long).Show();
            }
        }
    }
}
