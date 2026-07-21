namespace MyFirstMauiApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            // Update the visible count and a message label instead of changing the button text
            CountLabel.Text = count.ToString();

            if (count == 1)
                MessageLabel.Text = $"First click: Count: {count}";
            else if (count == 2)
                MessageLabel.Text = $"Second click: Count: {count}";
            else if (count == 3)
                MessageLabel.Text = $"Third click: Count: {count}";
            else
                MessageLabel.Text = $"Count: {count}";

            SemanticScreenReader.Announce(MessageLabel.Text);
        }
    }
}
