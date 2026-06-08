using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class PowerExpression : BinaryExpression
{
	public override string Name => "Power";

	public PowerExpression(Expression expression1, Expression expression2)
		: base(expression1, expression2, ExpressionType.PowerExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression1.Evaluate(context, nodeId);
		object value2 = base.Expression2.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value) && FormulaConvert.IsNumeric(context.TextConverter, value2))
		{
			return Math.Pow(FormulaConvert.ToNumber(context.TextConverter, value), FormulaConvert.ToNumber(context.TextConverter, value2));
		}
		return null;
	}
}
