using System;
using System.IO;
using AwesomeAssertions;
using Lox.Driver.Core.IO;
using NUnit.Framework;

namespace Lox.Tests.Unit.Driver.Core.IO.InputTests;

/// <summary>
/// <see cref="Input"/> unit tests.
/// </summary>
public class InputShould : InputTestFixture
{
    /// <summary>
    /// Sets dependencies for <see cref="Input"/> unit tests.
    /// </summary>
    [SetUp]
    public void SetUp() => InitializeDependencies();

    /// <summary>
    /// <see cref="Input(TextReader)"/> unit tests.
    /// </summary>
    [TestCase(false)]
    [TestCase(true)]
    public void Initialize(bool isTextReaderNull)
    {
        // Arrange
        // Act (define)
        var initialize = () => Sut = isTextReaderNull ? new(null!) : Sut;
        // Assert
        var initializeShould = initialize.Should();
        if (isTextReaderNull)
        {
            initializeShould.Throw<ArgumentNullException>();
        }
    }

    /// <summary>
    /// <see cref="Input.ReadLine()"/> unit tests.
    /// </summary>
    /// <param name="doesReturnNull">Whether the <see cref="TextReader"/> returns `null` or not.</param>
    [TestCase(false)]
    [TestCase(true)]
    public void ReadLine(bool doesReturnNull)
    {
        // Arrange
        var expectedResult = doesReturnNull ? null : Create<string>();
        MockTextReader
            .Setup(textReader => textReader.ReadLine())
            .Returns(expectedResult);
        string? result = null;

        // Act (define)
        var readLine = () => result = Sut.ReadLine();

        // Assert
        readLine.Should().NotThrow();
        result.Should().Be(expectedResult);
    }
}
