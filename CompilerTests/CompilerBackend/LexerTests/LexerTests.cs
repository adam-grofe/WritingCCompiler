using CompilerBackend.Lexer;
using CompilerBackend.Lexer.Tokens;
using System;
using System.Data;

namespace CompilerTests.CompilerBackend.LexerTests;

public class LexerTests
{
    [Theory]
    [InlineData("int", typeof(IntToken))]
    [InlineData("return", typeof(ReturnToken))]
    [InlineData("void", typeof(VoidToken))]
    [InlineData("0", typeof(ConstantToken))]
    [InlineData(";", typeof(SemicolonToken))]
    [InlineData("{", typeof(OpenBraceToken))]
    [InlineData("}", typeof(CloseBraceToken))]
    [InlineData("(", typeof(OpenParenthesisToken))]
    [InlineData(")", typeof(CloseParenthesisToken))]
    [InlineData("name", typeof(IdentifierToken))]
    public void EveryAttributedToken_IsRegistered(string input, Type expectedType)
    {
        // Arrange
        var source = input;

        // Act
        var token = Assert.Single(AGLexer.Tokenize(source));

        // Assert
        Assert.Equal(expectedType, token.GetType());
    }

    [Theory]
    [InlineData("return 0;", new string[] { "return", "0", ";" }, new int[] { 1, 1, 1 })]
    [InlineData("return 5;", new string[] { "return", "5", ";" }, new int[] { 1, 1, 1 })]
    [InlineData("return 12;", new string[] { "return", "12", ";" }, new int[] { 1, 1, 1 })]
    [InlineData("return 12 ;", new string[] { "return", "12", ";" }, new int[] { 1, 1, 1 })]
    [InlineData("\nreturn 12;", new string[] { "return", "12", ";" }, new int[] { 2, 2, 2 })]
    [InlineData("\treturn 12;", new string[] { "return", "12", ";" }, new int[] { 1, 1, 1 })]
    [InlineData("return\t12;", new string[] { "return", "12", ";" }, new int[] { 1, 1, 1 })]
    [InlineData("return 12\t;", new string[] { "return", "12", ";" }, new int[] { 1, 1, 1 })]
    public void ReturnStatement_TokenizesCorrectly(string sourceCode, string[] expectedTokens, int[] expectedLineNumbers)
    {
        // Act
        var tokens = AGLexer.Tokenize(sourceCode);

        // Assert
        Assert.Equal(tokens.Count, expectedTokens.Length);
        for (int i = 0; i < tokens.Count; i++)
        {
            Assert.Equal(tokens[i].TokenString, expectedTokens[i]);
            Assert.Equal(tokens[i].LineNumber, expectedLineNumbers[i]);
        }
    }

    [Theory]
    [InlineData("4myvar")]
    [InlineData("$myvar")]
    [InlineData("!myvar")]
    public void InvalidToken_ThrowsException(string input)
    {
        // Act & Assert
        Assert.Throws<InvalidExpressionException>(() => AGLexer.Tokenize(input));
    }

    [Theory]
    [InlineData("void main() { return; }", new string[] { "void", "main", "(", ")", "{", "return", ";", "}" }, new int[] { 1, 1, 1, 1, 1, 1, 1, 1 })]
    [InlineData("int main() { return 2; }", new string[] { "int", "main", "(", ")", "{", "return", "2", ";", "}" }, new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1 })]
    [InlineData("int main(void) { return 2; }", new string[] { "int", "main", "(", "void", ")", "{", "return", "2", ";", "}" }, new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 })]
    [InlineData("int main( void ) { return 2; }", new string[] { "int", "main", "(", "void", ")", "{", "return", "2", ";", "}" }, new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 })]
    [InlineData("int main(\tvoid\t) {\n\treturn 2; }", new string[] { "int", "main", "(", "void", ")", "{", "return", "2", ";", "}" }, new int[] { 1, 1, 1, 1, 1, 1, 2, 2, 2, 2 })]
    [InlineData("int main(\tvoid\t) {\n\n\treturn 2; \n\n}", new string[] { "int", "main", "(", "void", ")", "{", "return", "2", ";", "}" }, new int[] { 1, 1, 1, 1, 1, 1, 3, 3, 3, 5 })]
    [InlineData("int main(\tvoid\t) {\r\n\r\n\treturn 2; \r\n\r\n}", new string[] { "int", "main", "(", "void", ")", "{", "return", "2", ";", "}" }, new int[] { 1, 1, 1, 1, 1, 1, 3, 3, 3, 5 })]
    [InlineData("int main(\tvoid\t) {\r\n\t\r\n\treturn 2; \r\n\r\n}", new string[] { "int", "main", "(", "void", ")", "{", "return", "2", ";", "}" }, new int[] { 1, 1, 1, 1, 1, 1, 3, 3, 3, 5 })]
    public void MainFunction_TokenizesCorrectly(string sourceCode, string[] expectedTokens, int[] expectedLineNumbers)
    {
        // Act
        var tokens = AGLexer.Tokenize(sourceCode);
        // Assert
        Assert.Equal(tokens.Count, expectedTokens.Length);
        for (int i = 0; i < tokens.Count; i++)
        {
            Assert.Equal(tokens[i].TokenString, expectedTokens[i]);
            Assert.Equal(tokens[i].LineNumber, expectedLineNumbers[i]);
        }
    }
}
