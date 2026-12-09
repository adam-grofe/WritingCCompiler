
using CompilerGenerators.Tokens;

namespace CompilerBackend.Lexer.Tokens;

[Token(@"^void\b")]
public partial class VoidToken : TokenBase
{
}

[Token(@"^int\b")]
public partial class IntToken : TokenBase
{
}

[Token(@"^\d+\b")]
public partial class ConstantToken : TokenBase
{
}

[Token(@"^[a-zA-Z_]\w*\b")]
public partial class IdentifierToken : TokenBase
{
}

[Token(@"^;")]
public partial class SemicolonToken : TokenBase
{
}

[Token(@"^\(")]
public partial class OpenParenthesisToken : TokenBase
{
}

[Token(@"^\)")]
public partial class CloseParenthesisToken : TokenBase
{
}

[Token(@"^\{")]
public partial class OpenBraceToken : TokenBase
{
}

[Token(@"^\}")]
public partial class CloseBraceToken : TokenBase
{
}
