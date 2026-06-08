using System;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmDurationConstant : EdmValue, IEdmDurationConstantExpression, IEdmExpression, IEdmDurationValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly TimeSpan value;

	public TimeSpan Value => value;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.DurationConstant;

	public override EdmValueKind ValueKind => EdmValueKind.Duration;

	public EdmDurationConstant(TimeSpan value)
		: this(null, value)
	{
	}

	public EdmDurationConstant(IEdmTemporalTypeReference type, TimeSpan value)
		: base(type)
	{
		this.value = value;
	}
}
