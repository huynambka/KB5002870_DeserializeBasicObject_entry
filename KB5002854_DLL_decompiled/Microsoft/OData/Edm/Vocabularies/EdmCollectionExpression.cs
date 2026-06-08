using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmCollectionExpression : EdmElement, IEdmCollectionExpression, IEdmExpression, IEdmElement
{
	private readonly IEdmTypeReference declaredType;

	private readonly IEnumerable<IEdmExpression> elements;

	public IEdmTypeReference DeclaredType => declaredType;

	public IEnumerable<IEdmExpression> Elements => elements;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.Collection;

	public EdmCollectionExpression(params IEdmExpression[] elements)
		: this((IEnumerable<IEdmExpression>)elements)
	{
	}

	public EdmCollectionExpression(IEdmTypeReference declaredType, params IEdmExpression[] elements)
		: this(declaredType, (IEnumerable<IEdmExpression>)elements)
	{
	}

	public EdmCollectionExpression(IEnumerable<IEdmExpression> elements)
		: this(null, elements)
	{
	}

	public EdmCollectionExpression(IEdmTypeReference declaredType, IEnumerable<IEdmExpression> elements)
	{
		EdmUtil.CheckArgumentNull(elements, "elements");
		this.declaredType = declaredType;
		this.elements = elements;
	}
}
