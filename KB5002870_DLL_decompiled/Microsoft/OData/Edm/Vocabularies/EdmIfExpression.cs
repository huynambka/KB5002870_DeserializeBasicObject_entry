namespace Microsoft.OData.Edm.Vocabularies;

public class EdmIfExpression : EdmElement, IEdmIfExpression, IEdmExpression, IEdmElement
{
	private readonly IEdmExpression testExpression;

	private readonly IEdmExpression trueExpression;

	private readonly IEdmExpression falseExpression;

	public IEdmExpression TestExpression => testExpression;

	public IEdmExpression TrueExpression => trueExpression;

	public IEdmExpression FalseExpression => falseExpression;

	public EdmExpressionKind ExpressionKind => EdmExpressionKind.If;

	public EdmIfExpression(IEdmExpression testExpression, IEdmExpression trueExpression, IEdmExpression falseExpression)
	{
		EdmUtil.CheckArgumentNull(testExpression, "testExpression");
		EdmUtil.CheckArgumentNull(trueExpression, "trueExpression");
		EdmUtil.CheckArgumentNull(falseExpression, "falseExpression");
		this.testExpression = testExpression;
		this.trueExpression = trueExpression;
		this.falseExpression = falseExpression;
	}
}
