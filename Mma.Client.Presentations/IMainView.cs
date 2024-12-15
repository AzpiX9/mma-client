using System.Collections.ObjectModel;

namespace Mma.Client.Presentations;

public interface IMainView
{
    string RoomName { get; set; }

    string OccupationColor { get; set; }

    string DateOf { get; set; }

    IList<LocalEventViewModel> Items { get; set; }

    IList<LineSlotViewModel> WorkingDay { get; set; }

    DateTimeOffset? DateChosenFrom { get; set; }

    event EventHandler<EventArgs>? DateChosenChanged;

    event EventHandler<EventArgs>? EventCreated;

    public BookingInput EventCreating { get; set; }

    public string ErrorMessage { get; set; }

    public (string, int) UserMatricule { get ; set ; }

    public IList<string>? SelectedServices {get; set; }

    public ObservableCollection<string> PossibleServices { get; set; }
}
