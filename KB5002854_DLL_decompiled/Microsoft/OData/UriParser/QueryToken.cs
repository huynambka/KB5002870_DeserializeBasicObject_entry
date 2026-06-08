using System.Diagnostics.CodeAnalysis;

namespace Microsoft.OData.UriParser;

internal abstract class QueryToken
{
	[SuppressMessage("Microsoft.Security", "CA2105:ArrayFieldsShouldNotBeReadOnly", Justification = "Modeled after Type.EmptyTypes")]
	public static readonly QueryToken[] EmptyTokens = new QueryToken[0];

	public abstract QueryTokenKind Kind { get; }

	public abstract T Accept<T>(ISyntacticTreeVisitor<T> visitor);
}
