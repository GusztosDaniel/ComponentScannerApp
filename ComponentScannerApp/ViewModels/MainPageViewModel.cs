using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ComponentScannerApp.Models;
using ComponentScannerApp.Services;

namespace ComponentScannerApp.ViewModels
{
    public partial class MainPageViewModel : ViewModelBase
    {
        private readonly CropSelectorManager _cropManager;

        [ObservableProperty]
        private ImageSource? _capturedImageSource;

        [ObservableProperty]
        private string _componentResultText = string.Empty;

        [ObservableProperty]
        private string _damageResultText = string.Empty;

        [ObservableProperty]
        private bool _isCheckDamagesEnabled;

        [ObservableProperty]
        private bool _isAnalyzing;

        [ObservableProperty]
        private bool _isCheckingDamages;

        private byte[]? _imageBytes;
        private bool _componentAnalysisCompleted;
        private string? _identifiedComponent;

        public bool IsCropSelectorVisible => _cropManager.IsVisible;
        public double SelectorWidth => _cropManager.SelectorWidth;
        public double SelectorHeight => _cropManager.SelectorHeight;
        public Thickness SelectorMargin => _cropManager.GetMargin();

        public MainPageViewModel(CropSelectorManager cropManager)
        {
            _cropManager = cropManager;
        }

        [RelayCommand]
        private async Task TakePhotoAsync()
        {
            try
            {
                var photo = await MediaPicker.CapturePhotoAsync();

                if (photo != null)
                {
                    using var stream = await photo.OpenReadAsync();
                    _imageBytes = await ImageProcessor.LoadImageBytesAsync(stream);
                    CapturedImageSource = ImageSource.FromStream(() => new MemoryStream(_imageBytes));
                    ResetAnalysis();
                }
            }
            catch (Exception ex)
            {
                await ShowErrorAsync("Hiba a fotó készítésekor", ex.Message);
            }
        }

        [RelayCommand]
        private async Task PickPhotoAsync()
        {
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Válassz egy képet",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    using var stream = await result.OpenReadAsync();
                    _imageBytes = await ImageProcessor.LoadImageBytesAsync(stream);
                    CapturedImageSource = ImageSource.FromStream(() => new MemoryStream(_imageBytes));
                    ResetAnalysis();
                }
            }
            catch (Exception ex)
            {
                await ShowErrorAsync("Hiba a fotó kiválasztásakor", ex.Message);
            }
        }

        [RelayCommand]
        private async Task AnalyzeImageAsync()
        {
            if (_imageBytes == null)
            {
                ComponentResultText = "Kérlek tölts fel vagy készíts egy képet először.";
                return;
            }

            try
            {
                IsAnalyzing = true;
                ComponentResultText = "Elemzés folyamatban...";
                await Task.Delay(100);

                await Task.Run(() =>
                {
                    var input = new ComponentIdentifier.ModelInput
                    {
                        ImageSource = _imageBytes
                    };

                    var result = ComponentIdentifier.PredictAllLabels(input);
                    var topResult = result.OrderByDescending(x => x.Value).First();
                    _identifiedComponent = topResult.Key;

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        ComponentResultText = AnalysisResultFormatter.FormatComponentAnalysis(result);
                        _componentAnalysisCompleted = true;
                        IsCheckDamagesEnabled = true;
                        IsAnalyzing = false;
                    });
                });
            }
            catch (Exception ex)
            {
                ComponentResultText = $"Hiba a kép elemzésekor: {ex.Message}";
                IsAnalyzing = false;
            }
        }

        [RelayCommand]
        private async Task AnalyzeProblemAsync()
        {
            if (_imageBytes == null)
            {
                DamageResultText = "Kérlek tölts fel vagy készíts egy képet először.";
                return;
            }

            if (!_componentAnalysisCompleted)
            {
                DamageResultText = "Kérlek először elemezd az alkatrészt a sérülések ellenőrzése előtt.";
                return;
            }

            try
            {

                IsCheckingDamages = true;
                DamageResultText = "Sérülések elemzése folyamatban...";

                // This makes sure the UI definitely updates
                await Task.Delay(100);

                // run the model as background thread
                await Task.Run(() =>
                {
                    var input = new ProblemIdentifier.ModelInput
                    {
                        ImageSource = _imageBytes
                    };

                    var result = ProblemIdentifier.PredictAllLabels(input);

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        DamageResultText = AnalysisResultFormatter.FormatDamageAnalysis(result, _identifiedComponent);
                        IsCheckingDamages = false;
                    });
                });
            }
            catch (Exception ex)
            {
                DamageResultText = $"Hiba a sérülések elemzésekor: {ex.Message}";
                IsCheckingDamages = false;
            }
        }

        public void ToggleCropSelector()
        {
            if (_imageBytes == null) return;
            _cropManager.ShowSelector();
            OnPropertyChanged(nameof(IsCropSelectorVisible));
        }

        public byte[]? ExecuteCrop()
        {
            if (_imageBytes == null) return null;

            var croppedBytes = _cropManager.Crop(_imageBytes);

            if (croppedBytes != null)
            {
                _imageBytes = croppedBytes;
                CapturedImageSource = ImageSource.FromStream(() => new MemoryStream(_imageBytes));

                _cropManager.Reset();

                OnPropertyChanged(nameof(IsCropSelectorVisible));
                OnPropertyChanged(nameof(SelectorWidth));
                OnPropertyChanged(nameof(SelectorHeight));
                OnPropertyChanged(nameof(SelectorMargin));

                ResetAnalysis();
            }

            return croppedBytes;
        }

        public void StartDrag() => _cropManager.StartDrag();

        public void UpdateDrag(double totalX, double totalY, double containerWidth, double containerHeight)
        {
            _cropManager.UpdateDragPosition(totalX, totalY, containerWidth, containerHeight);
            OnPropertyChanged(nameof(SelectorMargin));
        }

        public void StartResize() => _cropManager.StartResize();

        public void UpdateResize(double totalX, double totalY, double containerWidth, double containerHeight)
        {
            _cropManager.UpdateResizeSize(totalX, totalY, containerWidth, containerHeight);
            OnPropertyChanged(nameof(SelectorWidth));
            OnPropertyChanged(nameof(SelectorHeight));
        }

        public void EndResize() => _cropManager.EndResize();

        public bool IsResizing => _cropManager.IsResizing;

        public void UpdateImageDisplaySize(double width, double height)
        {
            _cropManager.UpdateImageSize(width, height);
        }

        private void ResetAnalysis()
        {
            _componentAnalysisCompleted = false;
            IsCheckDamagesEnabled = false;
            ComponentResultText = string.Empty;
            DamageResultText = string.Empty;
            _identifiedComponent = null;
            IsAnalyzing = false;
            IsCheckingDamages = false;
        }

        private static async Task ShowErrorAsync(string title, string message)
        {
            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert("Hiba", $"{title}: {message}", "OK");
            }
        }
    }
}