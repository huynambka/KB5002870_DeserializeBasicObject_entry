using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.Parsing.Ast;

internal class CsdlConstantExpression : CsdlExpressionBase
{
	private readonly EdmValueKind kind;

	private readonly string value;

	public override EdmExpressionKind ExpressionKind => kind switch
	{
		EdmValueKind.Binary => EdmExpressionKind.BinaryConstant, 
		EdmValueKind.Boolean => EdmExpressionKind.BooleanConstant, 
		EdmValueKind.DateTimeOffset => EdmExpressionKind.DateTimeOffsetConstant, 
		EdmValueKind.Decimal => EdmExpressionKind.DecimalConstant, 
		EdmValueKind.Floating => EdmExpressionKind.FloatingConstant, 
		EdmValueKind.Guid => EdmExpressionKind.GuidConstant, 
		EdmValueKind.Integer => EdmExpressionKind.IntegerConstant, 
		EdmValueKind.String => EdmExpressionKind.StringConstant, 
		EdmValueKind.Duration => EdmExpressionKind.DurationConstant, 
		EdmValueKind.Date => EdmExpressionKind.DateConstant, 
		EdmValueKind.TimeOfDay => EdmExpressionKind.TimeOfDayConstant, 
		EdmValueKind.Null => EdmExpressionKind.Null, 
		_ => EdmExpressionKind.None, 
	};

	public EdmValueKind ValueKind => kind;

	public string Value => value;

	public CsdlConstantExpression(EdmValueKind kind, string value, CsdlLocation location)
		: base(location)
	{
		this.kind = kind;
		this.value = value;
	}
}
