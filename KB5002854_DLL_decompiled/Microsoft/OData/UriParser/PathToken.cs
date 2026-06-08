namespace Microsoft.OData.UriParser;

internal abstract class PathToken : QueryToken
{
	public abstract QueryToken NextToken { get; set; }

	public abstract string Identifier { get; }
}
