using MajiangCheckin.Core.Models;

namespace MajiangCheckin.Core.Interfaces;

/// <summary>
/// High-level interface for Majiang Soul game automation.
/// </summary>
public interface IMajiangClient : IDisposable
{
    /// <summary>
    /// Initialize the browser and navigate to the game.
    /// </summary>
    Task<OperationResult> InitializeAsync();

    /// <summary>
    /// Log in to Majiang Soul with provided credentials.
    /// </summary>
    Task<OperationResult> LoginAsync(string username, string password);

    /// <summary>
    /// Perform daily check-in (Story 1.3 will implement this).
    /// </summary>
    Task<OperationResult> CheckInAsync();
}
