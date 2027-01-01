using System;
using System.IO;
using System.Linq;
using AwesomeAssertions;
using Lox.Driver.Core.Execution;
using Lox.Frontend.Abstractions.Lexing;
using Moq;
using NUnit.Framework;

namespace Lox.Tests.Unit.Driver.Core.Execution.SourceRunnerTests;

/// <summary>
/// <see cref="SourceRunner"/> unit tests.
/// </summary>
public class SourceRunnerShould : SourceRunnerTestFixture
{
    /// <summary>
    /// Sets dependencies for <see cref="SourceRunner"/> unit tests.
    /// </summary>
    [SetUp]
    public void SetUp() => InitializeDependencies();

    /// <summary>
    /// <see cref="SourceRunner(ILexer)"/> unit tests.
    /// </summary>
    /// <param name="isILexerNull">Whether <see cref="ILexer"/> is a `null` argument for <see cref="SourceRunner(ILexer)"/>.</param>
    [TestCase(false)]
    [TestCase(true)]
    public void Initialize(bool isILexerNull)
    {
        // Arrange
        // Act (define)
        var initialize = () => Sut = isILexerNull ? new SourceRunner(null!) : Sut;

        // Asssert
        var initializeShould = initialize.Should();
        if (isILexerNull)
        {
            initializeShould.Throw<ArgumentNullException>();
        }
        else
        {
            initializeShould.NotThrow();
        }
    }

    /// <summary>
    /// <see cref="SourceRunner.Run(string)"/> unit tests.
    /// This test arranges a range of zero to many tokens to be produced from <see cref="ILexer.ReadTokens(string)"/>.
    /// </summary>
    /// <param name="hasNoTokens">Whether no tokens have been created.</param>
    /// <param name="hasOneToken">Whether one token has been created.</param>
    /// <param name="hasManyTokens">Whether many tokens have been created.</param>
    [TestCase(false, false, false)]
    [TestCase(true, false, false)]
    [TestCase(false, true, false)]
    [TestCase(false, false, true)]
    public void Run(bool hasNoTokens, bool hasOneToken, bool hasManyTokens)
    {
        // Arrange
        var consoleOutStringWriter = new StringWriter();
        Console.SetOut(consoleOutStringWriter);
        ArrangeTokenCreation(hasNoTokens, hasOneToken, hasManyTokens);
        var expectedStandardOutput = Tokens.Aggregate("", (accumulator, current) => $"{accumulator}{current}\n");
        string? resultingStandardOutput = null;

        // Act (define)
        var run = () => Sut.Run(Source);

        // Assert
        run.Should().NotThrow();
        resultingStandardOutput = consoleOutStringWriter.ToString();
        Console.SetOut(Console.Out);

        resultingStandardOutput.Should().Be(expectedStandardOutput);
        MockLexer.Verify(lexer => lexer.ReadTokens(Source), Times.Once);
        MockLexer.VerifyNoOtherCalls();
    }
}
