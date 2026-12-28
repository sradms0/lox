using System;
using System.IO;
using Lox.Driver.Abstractions.IO;

namespace Lox.Driver.Core.IO;

/// <inheritdoc cref="IInput"/>
/// <param name="textReader">The <see cref="TextReader"/> used for text-reading.</param>
public class Input(TextReader textReader) : IInput
{
    private readonly TextReader _textReader = textReader ??
        throw new ArgumentNullException(nameof(textReader));

    /// <inheritdoc/>
    public string? ReadLine() => _textReader.ReadLine();
}
