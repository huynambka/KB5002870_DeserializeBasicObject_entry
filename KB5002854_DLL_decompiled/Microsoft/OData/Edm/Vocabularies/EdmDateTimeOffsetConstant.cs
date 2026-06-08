using System;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmDateTimeOffsetConstant : EdmValue, IEdmDateTimeOffsetConstantExpression, IEdmExpression, IEdmDateTimeOffsetValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly DateTimeOffset value;

	public DateTimeOffset Value => value;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.DateTimeOffsetConstant;

	public override EdmValueKind ValueKind => EdmValueKind.DateTimeOffset;

	public EdmDateTimeOffsetConstant(DateTimeOffset value)
		: this(null, value)
	{
		this.value = value;
	}

	public EdmDateTimeOffsetConstant(IEdmTemporalTypeReference type, DateTimeOffset value)
		: base(type)
	{
		this.value = value;
	}
}
