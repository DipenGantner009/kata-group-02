namespace TaskList.ValueObjects;

public class Deadline
{
    public Deadline(DateTime date)
    {
        Date = date;
    }
    
    public DateTime Date { get; private set; }
}