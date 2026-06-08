namespace Microsoft.OData.UriParser;

internal sealed class NamedValue
{
	private readonly string name;

	private readonly LiteralToken value;

	public string Name => name;

	public LiteralToken Value => value;

	public NamedValue(string name, LiteralToken value)
	{
		ExceptionUtils.CheckArgumentNotNull(value, "value");
		this.name = name;
		this.value = value;
	}
}
