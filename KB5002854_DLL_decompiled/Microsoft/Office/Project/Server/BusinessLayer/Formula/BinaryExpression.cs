namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal abstract class BinaryExpression : Expression
{
	private Expression expression1;

	private Expression expression2;

	public Expression Expression1
	{
		get
		{
			return expression1;
		}
		set
		{
			expression1 = value;
		}
	}

	public Expression Expression2
	{
		get
		{
			return expression2;
		}
		set
		{
			expression2 = value;
		}
	}

	protected BinaryExpression(Expression expression1, Expression expression2, ExpressionType expressionType)
		: base(expressionType)
	{
		this.expression1 = expression1;
		this.expression2 = expression2;
		InitDependentFields(Expression.Merge(this.expression1.GetDependentFields(), this.expression2.GetDependentFields()));
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", expression1, ", ", expression2, ")");
	}
}
