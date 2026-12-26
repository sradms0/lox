namespace Lox.Driver.Abstractions.IO;

/// <summary>
/// Handles graceful exiting operations.
/// </summary>
public interface IExitHandler
{
    /// <summary>
    /// Assists in a consumer's exiting of an operation.
    /// </summary>
    /// <param name="exitCode">The exit code to notify why a consumer exited its operation.</param>
    void Exit(int exitCode);
}
