
using CompilerGenerators.Tokens;

namespace CompilerBackend.Lexer.Tokens;

[Token(@"^void\b", 2)]
public partial class VoidToken : TokenBase
{
}

[Token(@"^return\b", 1)]
public partial class ReturnToken : TokenBase
{
}

[Token(@"^int\b", 0)]
public partial class IntToken : TokenBase
{
}

[Token(@"^\d+\b", 3)]
public partial class ConstantToken : TokenBase
{
}

[Token(@"^[a-zA-Z_]\w*\b", 9)]
public partial class IdentifierToken : TokenBase
{
}

[Token(@"^;", 4)]
public partial class SemicolonToken : TokenBase
{
}

[Token(@"^\(", 7)]
public partial class OpenParenthesisToken : TokenBase
{
}

[Token(@"^\)", 8)]
public partial class CloseParenthesisToken : TokenBase
{
}

[Token(@"^\{", 5)]
public partial class OpenBraceToken : TokenBase
{
}

[Token(@"^\}", 6)]
public partial class CloseBraceToken : TokenBase
{
}
