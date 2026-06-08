namespace Microsoft.OData.UriParser;

internal sealed class CustomQueryOptionToken : QueryToken
{
	private readonly string name;

	private readonly string value;

	public override QueryTokenKind Kind => QueryTokenKind.CustomQueryOption;

	public string Name => name;

	public string Value => value;

	public CustomQueryOptionToken(string name, string value)
	{
		this.name = name;
		this.value = value;
	}

	public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
	{
		return visitor.Visit(this);
	}
}
