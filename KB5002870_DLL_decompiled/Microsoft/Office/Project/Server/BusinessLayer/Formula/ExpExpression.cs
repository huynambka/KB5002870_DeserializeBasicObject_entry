using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ExpExpression : UnaryExpression
{
	public override string Name => "Exp";

	public ExpExpression(Expression expression)
		: base(expression, ExpressionType.ExpExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return Math.Exp(FormulaConvert.ToNumber(context.TextConverter, value));
		}
		return null;
	}
}
