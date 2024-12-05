using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Mma.Client.Domains;
using Mma.Client.Presentations;

namespace Mma.Client.Views;

public partial class MainWindow : Window, IMainView, INotifyPropertyChanged
{
    public new event PropertyChangedEventHandler PropertyChanged;
    private string _occupationColor;

    private readonly ObservableCollection<ILocalEvent> _events = new()
    {
        new LocalEvent("AAAAAA",DateTime.Now.AddHours(-1), DateTime.Now.AddHours(2)),
        new LocalEvent("BBBBBB",DateTime.Now.AddHours(4), DateTime.Now.AddHours(6)),
        new LocalEvent("CCCCCC",DateTime.Now.AddHours(8), DateTime.Now.AddHours(10)),
    };

    private readonly ObservableCollection<LineSlot> _workingDays = new();

    public MainWindow()
    {
        InitializeComponent();
    }

    public string RoomName
    {
        get => RoomLabel.Text ?? "XXX";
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
        get => DateOfReservation.Text ?? "1/1/1970";
        set => DateOfReservation.Text = value;
    }

    public IList<ILocalEvent> Items
    {
        get => _events;
        set
        {
            _events.Clear();
            foreach (var newEvent in value)
            {
                _events.Add(newEvent);
            }
            PropertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(Items)));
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
            PropertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(WorkingDay)));
        }
    }

    public DateTimeOffset? DateChosenFrom
    {
        get => DateChosen.SelectedDate ?? DateTimeOffset.Now;
        set => DateChosen.SelectedDate = value;
    }

    public event EventHandler<EventArgs> DateChosenChanged;

    public event EventHandler<EventArgs> EventCreated;

    private void OnCreateNewEvent(object? sender, RoutedEventArgs e)
    {
        foreach (var item in ServicesChosen.SelectedItems)
        {
            if (item is ListBoxItem listBoxItem)
            {
                Console.WriteLine(listBoxItem.Content);
            }
        }
        if (DateGiven.SelectedDate == null || BeginFrom.SelectedTime == null || EndFrom.SelectedTime == null)
        {
            return;
        }

        EventCreating = new LocalEvent(SummaryGiven.Text ?? "NoNameGiven",
            DateGiven.SelectedDate.Value.Date.Add(BeginFrom.SelectedTime.Value),
            DateGiven.SelectedDate.Value.Date.Add(EndFrom.SelectedTime.Value));



        EventCreated.Invoke(sender, e);

    }

    private void DateChosen_OnSelectedDateChanged(object? sender, DatePickerSelectedValueChangedEventArgs e)
    {
        DateChosenFrom = DateChosen.SelectedDate;
        DateChosenChanged.Invoke(this, EventArgs.Empty);
    }

    public LocalEvent EventCreating
    {
        get; set;
    }

    public string ErrorMessage
    {
        get => ErrorDisplay.Text ?? "Generic Error message";
        set => ErrorDisplay.Text = value;
    }


    public (string,int) UserMatricule
    {
        get => ((string, int))(MatriculeGiven.Text ?? "X000000",NumberPeopleGiven.Value ?? 1);
        set
        {
            MatriculeGiven.Text = value.Item1;
            NumberPeopleGiven.Value = value.Item2;
        }
    }


    private void SelectingItemsControl_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        PropertyChanged.Invoke(this, new PropertyChangedEventArgs(nameof(WorkingDay)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Items)));
    }
}
