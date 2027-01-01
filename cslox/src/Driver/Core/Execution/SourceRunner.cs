using System;
using Lox.Driver.Abstractions.Execution;
using Lox.Frontend.Abstractions.Lexing;

namespace Lox.Driver.Core.Execution;

/// <inheritdoc/>
/// <summary>
/// The <see cref="SourceRunner"/> constructor
/// </summary>
/// <param name="lexer">The <see cref="ILexer"/> implementation used for source-code scanning.</param>
public class SourceRunner(ILexer lexer) : ISourceRunner
{
    private readonly ILexer _lexer = lexer ?? throw new ArgumentNullException(nameof(lexer));

    /// <inheritdoc/>
    public void Run(string source)
    {
        foreach (var tokenRead in _lexer.ReadTokens(source))
        {
            Console.WriteLine(tokenRead);
        }
    }
}
