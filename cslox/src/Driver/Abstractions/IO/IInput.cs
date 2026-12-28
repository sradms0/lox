namespace Lox.Driver.Abstractions.IO;

/// <summary>
/// Takes and handles text-input.
/// </summary>
public interface IInput
{
    /// <summary>
    /// Reads a line of text.
    /// </summary>
    /// <returns>The line to read.</returns>
    string? ReadLine();
}
