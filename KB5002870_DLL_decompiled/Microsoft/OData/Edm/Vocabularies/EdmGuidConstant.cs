using System;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmGuidConstant : EdmValue, IEdmGuidConstantExpression, IEdmExpression, IEdmGuidValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly Guid value;

	public Guid Value => value;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.GuidConstant;

	public override EdmValueKind ValueKind => EdmValueKind.Guid;

	public EdmGuidConstant(Guid value)
		: this(null, value)
	{
		this.value = value;
	}

	public EdmGuidConstant(IEdmPrimitiveTypeReference type, Guid value)
		: base(type)
	{
		this.value = value;
	}
}
