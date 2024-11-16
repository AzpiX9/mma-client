namespace Mma.Client.Infrastructures;

public record EventDto
{
    private string _summary;
    private DateTime _startTime;
    private DateTime _endTime;

    public EventDto(string summary, DateTime startTime, DateTime endTime)
    {
        _summary = summary;
        _startTime = startTime;
        _endTime = endTime;
    }

    public string Summary
    {
        get => _summary;
        set => _summary = value;
    }

    public DateTime Start
    {
        get => _startTime;
        set => _startTime = value;
    }

    public DateTime End
    {
        get => _endTime;
        set => _endTime = value;
    }
}
