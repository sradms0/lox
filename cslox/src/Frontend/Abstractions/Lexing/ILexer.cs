using System.Collections.Generic;
using Lox.Frontend.Abstractions.Syntax;

namespace Lox.Frontend.Abstractions.Lexing;

/// <summary>
/// Handles low-level character scanning from source-code.
/// </summary>
public interface ILexer
{
    /// <summary>
    /// Takes in raw source-code to group into a series of tokens.
    /// </summary>
    /// <param name="source">The source to translate into tokens.</param>
    /// <returns>The tokens translated from source.</returns>
    IEnumerable<Token> ReadTokens(string source);
}


