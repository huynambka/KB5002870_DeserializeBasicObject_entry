using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DoubleExpression : UnaryExpression
{
	public override string Name => "CDbl";

	public DoubleExpression(Expression expression)
		: base(expression, ExpressionType.DoubleExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return FormulaConvert.ToNumber(context.TextConverter, value);
		}
		return null;
	}
}
