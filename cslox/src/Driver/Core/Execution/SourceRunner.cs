using System;
using Lox.Driver.Abstractions.Execution;
using Lox.Frontend.Abstractions.Lexing;

namespace Lox.Driver.Core.Execution;

/// <inheritdoc/>
#pragma warning disable
public class SourceRunner(ILexer lexer) : ISourceRunner
{
    /// <inheritdoc/>
    public void Run(string source) => throw new NotImplementedException();
}
