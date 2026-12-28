using System;
using System.IO;
using Lox.Driver.Abstractions.IO;

namespace Lox.Driver.Core.IO;

/// <inheritdoc cref="IInput"/>
/// <param name="textReader">The <see cref="TextReader"/> used for text-reading.</param>
#pragma warning disable 
public class Input(TextReader textReader) : IInput
{
    /// <inheritdoc/>
    public string ReadLine() => throw new NotImplementedException();
}
