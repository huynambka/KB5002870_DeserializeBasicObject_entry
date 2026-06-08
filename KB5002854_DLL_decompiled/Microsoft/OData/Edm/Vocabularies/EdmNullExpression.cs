namespace Microsoft.OData.Edm.Vocabularies;

public class EdmNullExpression : EdmValue, IEdmNullExpression, IEdmExpression, IEdmNullValue, IEdmValue, IEdmElement
{
	public static EdmNullExpression Instance = new EdmNullExpression();

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.Null;

	public override EdmValueKind ValueKind => EdmValueKind.Null;

	private EdmNullExpression()
		: base(null)
	{
	}
}
