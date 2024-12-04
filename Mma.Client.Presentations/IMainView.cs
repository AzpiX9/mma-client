using Mma.Client.Domains;

namespace Mma.Client.Presentations;

public interface IMainView
{
    string RoomName { get; set; }

    string OccupationColor { get; set; }

    string DateOf { get; set; }

    IList<ILocalEvent> Items { get; set; }

    IList<LineSlot> WorkingDay { get; set; }

    DateTimeOffset? DateChosenFrom { get; set; }

    event EventHandler<EventArgs> DateChosenChanged;

    event EventHandler<EventArgs> EventCreated;

    public LocalEvent EventCreating { get; set; }

    public string ErrorMessage { get; set; }

    public (string, int) UserMatricule { get ; set ; }
}
