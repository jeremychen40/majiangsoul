namespace MajiangCheckin.Core.Interfaces;

/// <summary>
/// Interface for sending user notifications.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Send a success notification.
    /// </summary>
    /// <param name="title">Notification title</param>
    /// <param name="message">Notification message</param>
    Task SendSuccessAsync(string title, string message);

    /// <summary>
    /// Send a failure notification.
    /// </summary>
    /// <param name="title">Notification title</param>
    /// <param name="message">Notification message</param>
    Task SendFailureAsync(string title, string message);

    /// <summary>
    /// Send a generic information notification.
    /// </summary>
    /// <param name="title">Notification title</param>
    /// <param name="message">Notification message</param>
    Task SendInfoAsync(string title, string message);
}
