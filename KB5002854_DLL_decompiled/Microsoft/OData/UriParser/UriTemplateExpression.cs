using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class UriTemplateExpression
{
	public string LiteralText { get; internal set; }

	public IEdmTypeReference ExpectedType { get; internal set; }
}
