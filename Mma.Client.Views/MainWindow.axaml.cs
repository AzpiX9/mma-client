using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Mma.Client.Domains.objects;
using Mma.Client.Presentations;

namespace Mma.Client.Views;

public partial class MainWindow : Window, IMainView, INotifyPropertyChanged
{
    public new event PropertyChangedEventHandler PropertyChanged;
    private string _occupationColor;

    private readonly ObservableCollection<LocalEvent> _events = new()
    {
        new("AAAAAA",DateTime.Now.AddHours(-1), DateTime.Now.AddHours(2)),
        new("BBBBBB",DateTime.Now.AddHours(4), DateTime.Now.AddHours(6)),
        new("CCCCCC",DateTime.Now.AddHours(8), DateTime.Now.AddHours(10)),
    };

    private readonly ObservableCollection<LineSlot> _workingDays = new();

    public MainWindow()
    {
        InitializeComponent();
    }

    public string RoomName
    {
        get => RoomLabel.Text;
        set
        {
            RoomLabel.Text = value;
            TitleReservation.Text = $"Demande de réservation pour {value}";
        }
    }

    public string OccupationColor
    {
        get => _occupationColor;
        set
        {
            _occupationColor = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(OccupationColor)));
        }
    }

    public string DateOf
    {
        get => DateOfReservation.Text;
        set => DateOfReservation.Text = value;

    }

    public IList<LocalEvent> Items
    {
        get => _events;
        set
        {
            _events.Clear();
            foreach (var newEvent in value)
            {
                _events.Add(newEvent);
            }
        }
    }

    public IList<LineSlot> WorkingDay
    {
        get => _workingDays;
        set
        {
            _workingDays.Clear();
            foreach (var workingColor in value)
            {
                _workingDays.Add(workingColor);
            }
        }
    }

    private void OnCreateNewEvent(object? sender, RoutedEventArgs e)
    {

        Console.WriteLine($"OnCreateNewEvent called With {MatriculeGiven.Text},{DateGiven}({BeginFrom.SelectedTime}-{EndFrom.SelectedTime})");
    }
}
