using System;
using System.Diagnostics;

namespace Microsoft.OData.UriParser;

[DebuggerDisplay("StringLiteralToken ({text})")]
internal sealed class StringLiteralToken : QueryToken
{
	private readonly string text;

	public override QueryTokenKind Kind => QueryTokenKind.StringLiteral;

	internal string Text => text;

	internal StringLiteralToken(string text)
	{
		this.text = text;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		throw new NotImplementedException();
	}
}
