using Mma.Client.Domains.objects;

namespace Mma.Client.Presentations;

public interface IMainView
{
    string RoomName { get; set; }

    string OccupationColor { get; set; }

    string DateOf { get; set; }

    IList<LocalEvent> Items { get; set; }

    IList<LineSlot> WorkingDay { get; set; }
}
