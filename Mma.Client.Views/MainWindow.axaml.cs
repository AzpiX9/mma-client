using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Mma.Client.Presentations;

namespace Mma.Client.Views;

public partial class MainWindow : Window, IMainView, INotifyPropertyChanged
{
    public new event PropertyChangedEventHandler? PropertyChanged;
    private string _occupationColor = "#000000";
    private ObservableCollection<string> _possibleServices = [];
    private IList<string> _services = [];

    private readonly ObservableCollection<LocalEventViewModel> _events =
    [
        new ("AAAAAA", TimeOnly.FromDateTime(DateTime.Now).AddHours(-1), TimeOnly.FromDateTime(DateTime.Now).AddHours(2)),
        new ("BBBBBB", TimeOnly.FromDateTime(DateTime.Now).AddHours(4), TimeOnly.FromDateTime(DateTime.Now).AddHours(6)),
    ];

    private readonly ObservableCollection<LineSlotViewModel> _workingDays = [];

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

    public IList<string>? SelectedServices
    {
        get => _services;
        set
        {
            if (Equals(value, _services) || (value is null))
            {
                return;
            }

            _services.Clear();
            _services = value;
        }
    }

    public string DateOf
    {
        get => DateOfReservation.Text ?? "1/1/1970";
        set => DateOfReservation.Text = value;
    }

    public IList<LocalEventViewModel> Items
    {
        get => _events;
        set
        {
            _events.Clear();
            foreach (var newEvent in value)
            {
                _events.Add(newEvent);
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Items)));
        }
    }


    public IList<LineSlotViewModel> WorkingDay
    {
        get => _workingDays;
        set
        {
            _workingDays.Clear();
            foreach (var workingColor in value)
            {
                _workingDays.Add(workingColor);
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(WorkingDay)));
        }
    }

    public DateTimeOffset? DateChosenFrom
    {
        get => DateChosen.SelectedDate ?? DateTimeOffset.Now;
        set => DateChosen.SelectedDate = value;
    }

    public event EventHandler<EventArgs>? DateChosenChanged;

    public event EventHandler<EventArgs>? EventCreated;

    private void OnCreateNewEvent(object? sender, RoutedEventArgs e)
    {
        var serviceMapped = new Dictionary<string, int>();
        var index = 1;
        foreach (var aService in _possibleServices)
        {
            serviceMapped.Add(aService,index);
            index++;
        }
        SelectedServices = ServicesChosen?.SelectedItems?.Cast<string>().ToList() ;
        var indices = SelectedServices?.Select(str => serviceMapped.TryGetValue(str, out var value) ? value : -1).ToList();
        SelectedServices = indices?.Select(indexe => indexe.ToString()).ToList();
        Console.WriteLine($"Selected services: {string.Join(", ", SelectedServices)}");
        if (DateGiven.SelectedDate == null || BeginFrom.SelectedTime == null || EndFrom.SelectedTime == null)
        {
            return;
        }

        EventCreating = new BookingInput(UserMatricule.Item1,DateOnly.FromDateTime(DateGiven.SelectedDate.Value.Date), TimeOnly.FromTimeSpan(BeginFrom.SelectedTime.Value),TimeOnly.FromTimeSpan(EndFrom.SelectedTime.Value),SummaryGiven.Text ?? "NoNameGiven",int.Parse(NumberPeopleGiven.Value.Value.ToString()),SelectedServices);


        EventCreated?.Invoke(sender, e);
        ServicesChosen?.SelectedItems?.Clear();
        SelectedServices.Clear();
    }

    private void DateChosen_OnSelectedDateChanged(object? sender, DatePickerSelectedValueChangedEventArgs e)
    {
        DateChosenFrom = DateChosen.SelectedDate;
        DateChosenChanged?.Invoke(this, EventArgs.Empty);
    }

    public BookingInput EventCreating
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

    public ObservableCollection<string> PossibleServices
    {
        get => _possibleServices;
        set
        {
            if (value == _possibleServices)
            {
                return;
            }

            _possibleServices.Clear();
            foreach (var elem in value)
            {
                _possibleServices.Add(elem);
            }
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PossibleServices)));
        }
    }


    private void SelectingItemsControl_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(WorkingDay)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Items)));
    }
}

