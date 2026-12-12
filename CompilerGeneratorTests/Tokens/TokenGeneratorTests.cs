using CompilerGenerators.Tokens;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace CompilerGeneratorTests.Tokens;

public class TokenGeneratorTests
{
    [Fact]
    public void EmptyTokenSet_EmitsEmptyRegistry()
    {
        // Arrange
        const string source = "";

        // Act
        var registry = GenerateRegistry(source);

        // Assert
        Assert.Contains("GetSupportedTokens", registry);
        Assert.DoesNotContain("=> new", registry);
    }

    [Fact]
    public void EqualPriorityTokens_AreOrderedByFullyQualifiedName()
    {
        // Arrange
        const string source = """
            using CompilerGenerators.Tokens;

            namespace Zulu
            {
                [Token("^z", 2)]
                public partial class ZuluToken { }
            }

            namespace Alpha
            {
                [Token("^a", 1)]
                public partial class AlphaToken { }
            }

            namespace Beta
            {
                [Token("^b", 1)]
                public partial class BetaToken { }
            }
            """;

        // Act
        var registry = GenerateRegistry(source);

        // Assert
        var alphaIndex = registry.IndexOf("global::Alpha.AlphaToken", StringComparison.Ordinal);
        var betaIndex = registry.IndexOf("global::Beta.BetaToken", StringComparison.Ordinal);
        var zuluIndex = registry.IndexOf("global::Zulu.ZuluToken", StringComparison.Ordinal);
        Assert.True(alphaIndex >= 0);
        Assert.True(betaIndex > alphaIndex);
        Assert.True(zuluIndex > betaIndex);
    }

    [Fact]
    public void NamespacedToken_IsIncludedInRegistry()
    {
        // Arrange
        const string source = """
            using CompilerGenerators.Tokens;

            namespace Example.Lexer
            {
                [Token("^sample", 0)]
                public partial class SampleToken { }
            }
            """;

        // Act
        var registry = GenerateRegistry(source);

        // Assert
        Assert.Contains("new global::Example.Lexer.SampleToken(", registry);
    }

    [Fact]
    public void UnattributedClass_IsExcludedFromRegistry()
    {
        // Arrange
        const string source = """
            using CompilerGenerators.Tokens;

            namespace Example.Lexer
            {
                [Token("^included", 0)]
                public partial class IncludedToken { }

                public partial class OrdinaryClass { }
            }
            """;

        // Act
        var registry = GenerateRegistry(source);

        // Assert
        Assert.Contains("IncludedToken", registry);
        Assert.DoesNotContain("OrdinaryClass", registry);
    }

    private static string GenerateRegistry(string source)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source);
        var trustedAssemblies = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!;
        var references = trustedAssemblies
            .Split(Path.PathSeparator)
            .Select(path => MetadataReference.CreateFromFile(path));
        var compilation = CSharpCompilation.Create(
            "TokenGeneratorTests",
            new[] { syntaxTree },
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            new TokenAttributeGenerator().AsSourceGenerator(),
            new TokenGenerator().AsSourceGenerator());
        var runResult = driver.RunGenerators(compilation).GetRunResult();
        return runResult.Results
            .SelectMany(result => result.GeneratedSources)
            .Select(generated => generated.SourceText.ToString())
            .FirstOrDefault(generated => generated.Contains("class SupportedTokensFactory", StringComparison.Ordinal))
            ?? string.Empty;
    }
}
