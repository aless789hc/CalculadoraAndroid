namespace HolaAndroid
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        /*private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }*/

        private void OnCalcularClick(object? sender, EventArgs e) {
            try
            {
                
                int x = Convert.ToInt32(Numero1.Text);
                int y = Convert.ToInt32(Numero2.Text);
                int suma = x + y;

                ResultadoLabel.Text = "Resultado" + suma.ToString();

            }
            catch (FormatException) {
                ResultadoLabel.Text = "Eror, ingrese solo numeros enteros";
            
            }
            

        }

       /* private void Reiniciar(object? sender, EventArgs e) {
            count = 0;

            CounterBtn.Text = $"Click me";
        }*/
    }
}
