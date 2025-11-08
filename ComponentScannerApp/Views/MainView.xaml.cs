using ComponentScannerApp.ViewModels;

namespace ComponentScannerApp.Views
{
    public partial class MainView : ContentView
    {
        private MainPageViewModel? _viewModel;

        public MainView()
        {
            InitializeComponent();
            var capturedImage = this.FindByName<Image>("CapturedImage");
            if (capturedImage != null)
            {
                capturedImage.SizeChanged += OnCapturedImageSizeChanged;
            }
        }

        public MainView(MainPageViewModel viewModel) : this()
        {
            _viewModel = viewModel;
            BindingContext = viewModel;
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (BindingContext is MainPageViewModel viewModel)
            {
                _viewModel = viewModel;
            }
        }

        private async void OnCropImageClicked(object sender, EventArgs e)
        {
            if (_viewModel?.CapturedImageSource == null)
            {
                await DisplayError("Hiba! Nincs kép amit meglehetne vágni!");
                return;
            }

            if (!_viewModel.IsCropSelectorVisible)
            {
                _viewModel.ToggleCropSelector();
                return;
            }

            var croppedBytes = _viewModel.ExecuteCrop();

            if (croppedBytes == null)
            {
                await DisplayError("Hiba a kép vágása során.");
            }
        }

        private void OnCropSelectorUpdated(object sender, PanUpdatedEventArgs e)
        {
            if (_viewModel == null || _viewModel.IsResizing) return;

            var capturedImage = this.FindByName<Image>("CapturedImage");
            if (capturedImage == null || capturedImage.Width <= 0 || capturedImage.Height <= 0)
                return;

            switch (e.StatusType)
            {
                case GestureStatus.Started:
                    _viewModel.StartDrag();
                    break;

                case GestureStatus.Running:
                    _viewModel.UpdateDrag(
                        e.TotalX,
                        e.TotalY,
                        capturedImage.Width,
                        capturedImage.Height
                    );
                    break;
            }
        }

        private void OnResizeUpdated(object sender, PanUpdatedEventArgs e)
        {
            if (_viewModel == null) return;

            var capturedImage = this.FindByName<Image>("CapturedImage");
            if (capturedImage == null || capturedImage.Width <= 0 || capturedImage.Height <= 0)
                return;

            switch (e.StatusType)
            {
                case GestureStatus.Started:
                    _viewModel.StartResize();
                    break;

                case GestureStatus.Running:
                    _viewModel.UpdateResize(
                        e.TotalX,
                        e.TotalY,
                        capturedImage.Width,
                        capturedImage.Height
                    );
                    break;

                case GestureStatus.Completed:
                case GestureStatus.Canceled:
                    _viewModel.EndResize();
                    break;
            }
        }

        private void OnCapturedImageSizeChanged(object? sender, EventArgs e)
        {
            if (sender is Image capturedImage && _viewModel != null)
            {
                _viewModel.UpdateImageDisplaySize(capturedImage.Width, capturedImage.Height);
            }
        }

        private async Task DisplayError(string message)
        {
            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert("Hiba", message, "OK");
            }
        }
    }
}