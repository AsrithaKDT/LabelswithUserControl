using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace LabelswithUserControl.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public ObservableCollection<CameraViewModel> Cameras { get; }

        public MainWindowViewModel()
        {
            Cameras = new ObservableCollection<CameraViewModel>
            {
                new("avares://LabelswithUserControl/Assets/Tiles.png"),
                new("avares://LabelswithUserControl/Assets/Tiles.png"),
                new("avares://LabelswithUserControl/Assets/Tiles.png"),
                new("avares://LabelswithUserControl/Assets/Tiles.png")
            };
        }

        [RelayCommand]
        private void Pin(CameraViewModel camera)
        {
            foreach (var cam in Cameras)
                cam.IsPinned = false;

            camera.IsPinned = true;
        }

    }
   
}
