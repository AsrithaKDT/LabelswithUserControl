using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace LabelswithUserControl.ViewModels
{
    public partial class CameraViewModel : ViewModelBase
    {
        

        [ObservableProperty]
        private bool isPinned;

        [ObservableProperty]
        private string value1 = "23";

        [ObservableProperty]
        private string unit1 = "°C";

        [ObservableProperty]
        private string value2 = "45";

        [ObservableProperty]
        private string unit2 = "%";

        public Bitmap ImageSource { get; }

        public CameraViewModel(string imagePath)
        {
            ImageSource = new Bitmap(
                Avalonia.Platform.AssetLoader.Open(
                    new Uri(imagePath)));
        }


        [RelayCommand]
        private void TogglePin()
        {
            IsPinned = !IsPinned;
        }

    }
}
