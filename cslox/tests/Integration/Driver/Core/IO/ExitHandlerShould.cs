using System.Diagnostics;
using AwesomeAssertions;
using Lox.Driver.Core.IO;
using NUnit.Framework;

namespace Lox.Tests.Integration.Driver.Core.IO;

/// <summary>
/// <see cref="ExitHandler"/>  ntegration tests.
/// </summary>
public class ExitHandlerShould
{
    /// <summary>
    /// <see cref="ExitHandler.Exit"/> integration tests.
    /// <param name="expectedExitCode">The expected exit code for the handler to use.</param>
    /// </summary>
    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void Exit(int expectedExitCode)
    {
        // Arrange
        var exitHandlerExecutablePath = typeof(ExitHandlerExecutable.Program).Assembly.Location;
        var processStartInfo = new ProcessStartInfo("dotnet")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };

        processStartInfo.ArgumentList.Add(exitHandlerExecutablePath);
        processStartInfo.ArgumentList.Add(expectedExitCode.ToString());

        string? standardError = null;
        int? exitCodeResult = null;

        // Act (define)
        var startProcess = () =>
        {
            using var process = Process.Start(processStartInfo)!;
            process.WaitForExit();
            standardError = process.StandardError.ReadToEnd();
            exitCodeResult = process.ExitCode;
        };

        // Assert
        startProcess.Should().NotThrow();
        exitCodeResult.Should().Be(expectedExitCode, $"Standard Error was: {standardError}");
    }
}
