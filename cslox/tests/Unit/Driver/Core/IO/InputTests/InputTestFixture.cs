using System.IO;
using Lox.Driver.Core.IO;
using Lox.Tests.Common;
using Moq;
using NUnit.Framework;

namespace Lox.Tests.Unit.Driver.Core.IO.InputTests;

/// <summary>
/// <see cref="Input"/> test fixture.
/// </summary>
[TestFixture]
public abstract class InputTestFixture : CommonTestBase
{
    /// <summary>
    /// The mocked <see cref="TextReader"/> that <see cref="Input"/> uses for text-reading.
    /// </summary>
    protected Mock<TextReader> MockTextReader { get; private set; } = null!;

    /// <summary>
    /// The system-under-test (<see cref="Input"/>).
    /// </summary>
    protected Input Sut { get; set; } = null!;

    /// <summary>
    /// Initializes all dependencies of <see cref="Input"/>.
    /// </summary>
    protected void InitializeMockDependencies() => MockTextReader = new();

    /// <summary>
    /// Initializes <see cref="Input"/> with its dependencies.
    /// </summary>
    protected void InitializeSystemUnderTest() => Sut = new(MockTextReader.Object);

    /// <summary>
    /// Initializes the system-under-test and its dependencies.
    /// </summary>
    protected void InitializeDependencies()
    {
        InitializeMockDependencies();
        InitializeSystemUnderTest();
    }
}
