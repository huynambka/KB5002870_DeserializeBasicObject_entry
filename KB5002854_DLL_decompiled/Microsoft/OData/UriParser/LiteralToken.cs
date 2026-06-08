using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class LiteralToken : QueryToken
{
	private readonly string originalText;

	private readonly object value;

	private readonly IEdmTypeReference expectedEdmTypeReference;

	public override QueryTokenKind Kind => QueryTokenKind.Literal;

	public object Value => value;

	internal string OriginalText => originalText;

	internal IEdmTypeReference ExpectedEdmTypeReference => expectedEdmTypeReference;

	public LiteralToken(object value)
	{
		this.value = value;
	}

	internal LiteralToken(object value, string originalText)
		: this(value)
	{
		this.originalText = originalText;
	}

	internal LiteralToken(object value, string originalText, IEdmTypeReference expectedEdmTypeReference)
		: this(value, originalText)
	{
		this.expectedEdmTypeReference = expectedEdmTypeReference;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
