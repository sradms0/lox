using Lox.Driver.Core.IO;

namespace Lox.Tests.Integration.ExitHandlerExecutable;

/// <summary>
/// Passes its first argument to <see cref="ExitHandler"/>, for integration testing.
/// </summary>
public static class Program
{
    /// <summary>
    /// The entry-point for testing the <see cref="ExitHandler"/>.
    /// </summary>
    /// <param name="args">Expects the exit code as the first argument.</param>
    public static void Main(string[] args)
    {
        var exitCode = int.Parse(args[0]);
        new ExitHandler().Exit(exitCode);
    }
}

