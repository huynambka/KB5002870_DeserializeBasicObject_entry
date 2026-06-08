namespace Microsoft.OData.Edm.Vocabularies;

public class EdmTimeOfDayConstant : EdmValue, IEdmTimeOfDayConstantExpression, IEdmExpression, IEdmTimeOfDayValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
{
	private readonly TimeOfDay value;

	public TimeOfDay Value => value;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.TimeOfDayConstant;

	public override EdmValueKind ValueKind => EdmValueKind.TimeOfDay;

	public EdmTimeOfDayConstant(TimeOfDay value)
		: this(null, value)
	{
		this.value = value;
	}

	public EdmTimeOfDayConstant(IEdmTemporalTypeReference type, TimeOfDay value)
		: base(type)
	{
		this.value = value;
	}
}
