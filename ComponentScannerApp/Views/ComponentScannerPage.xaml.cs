namespace ComponentScannerApp.Views
{
    public partial class ComponentScannerPage : ContentPage
    {
        public ComponentScannerPage(MainView mainView)
        {
            InitializeComponent();
            MainView.BindingContext = mainView.BindingContext;
        }
    }
}