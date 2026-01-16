using static System.Net.WebRequestMethods;

namespace HolaMundo.Imagen
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        
        // Arreglo de imagenes
        string[] imagenes = new string[]
        {
            "https://images.pexels.com/photos/459762/pexels-photo-459762.jpeg",
            "https://images.pexels.com/photos/163064/play-stone-network-networked-interactive-163064.jpeg",
            "https://images.pexels.com/photos/371924/pexels-photo-371924.jpeg",
            "https://images.pexels.com/photos/278918/pexels-photo-278918.jpeg",
            "https://images.pexels.com/photos/54101/magic-cube-cube-puzzle-play-54101.jpeg",
            "https://images.pexels.com/photos/1637439/pexels-photo-1637439.jpeg"
        };

        private void CounterBtn_Clicked(object sender, EventArgs e)
        {
            // Seleccionado una imagen aleatoria
            string imagenAleatoria = imagenes[new Random().Next(imagenes.Length)];

            ImagenBot.Source = imagenAleatoria;
        }
    }
}
