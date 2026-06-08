using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

public sealed class SearchTermNode : SingleValueNode
{
	private static readonly IEdmTypeReference BoolTypeReference = (IEdmTypeReference)(object)EdmLibraryExtensions.GetPrimitiveTypeReference(typeof(bool));

	private readonly string text;

	public string Text => text;

	public override IEdmTypeReference TypeReference => BoolTypeReference;

	internal override InternalQueryNodeKind InternalKind => InternalQueryNodeKind.SearchTerm;

	public SearchTermNode(string text)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(text, "literalText");
		this.text = text;
	}

	public override T Accept<T>(QueryNodeVisitor<T> visitor)
	{
		ExceptionUtils.CheckArgumentNotNull(visitor, "visitor");
		return visitor.Visit(this);
	}
}
