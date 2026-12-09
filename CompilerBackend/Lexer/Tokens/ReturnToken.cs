using System.Text.RegularExpressions;
using CompilerGenerators.Tokens;

namespace CompilerBackend.Lexer.Tokens;

[Token(@"^return\b")]
public partial class ReturnToken : TokenBase
{
}
