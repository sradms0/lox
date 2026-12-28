using System;
using Lox.Driver.Abstractions.IO;

namespace Lox.Driver.Core.IO;

/// <inheritdoc/>
public class ExitHandler : IExitHandler
{
    /// <inheritdoc/>
    public void Exit(int exitCode) => Environment.Exit(exitCode);
}
