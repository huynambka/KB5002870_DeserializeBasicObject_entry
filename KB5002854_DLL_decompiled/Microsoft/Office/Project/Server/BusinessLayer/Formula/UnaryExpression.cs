namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal abstract class UnaryExpression : Expression
{
	private Expression expression;

	public Expression Expression
	{
		get
		{
			return expression;
		}
		set
		{
			expression = value;
		}
	}

	protected UnaryExpression(Expression expression, ExpressionType expressionType)
		: base(expressionType)
	{
		this.expression = expression;
		InitDependentFields(this.expression.GetDependentFields());
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", expression, ")");
	}
}
