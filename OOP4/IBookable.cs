namespace OOP4;

/// <summary>
/// Contract for objects that support booking and cancellation.
/// </summary>
public interface IBookable
{
    bool Book();
    bool Cancel();
    bool IsBooked { get; }
}
