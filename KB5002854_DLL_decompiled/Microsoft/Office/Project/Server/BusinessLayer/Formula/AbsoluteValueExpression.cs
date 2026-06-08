using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class AbsoluteValueExpression : UnaryExpression
{
	public override string Name => "Abs";

	public AbsoluteValueExpression(Expression expression)
		: base(expression, ExpressionType.AbsoluteValueExpression)
	{
		expressionType = ExpressionType.AbsoluteValueExpression;
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return Math.Abs(FormulaConvert.ToNumber(context.TextConverter, value));
		}
		return null;
	}
}
