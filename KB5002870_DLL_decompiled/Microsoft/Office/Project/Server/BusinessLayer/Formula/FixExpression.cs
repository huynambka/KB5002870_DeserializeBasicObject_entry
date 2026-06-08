using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class FixExpression : UnaryExpression
{
	public override string Name => "Fix";

	public FixExpression(Expression expression)
		: base(expression, ExpressionType.FixExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			double num = FormulaConvert.ToNumber(context.TextConverter, value);
			if (num < 0.0)
			{
				return 0.0 - Math.Truncate(0.0 - num);
			}
			return Math.Truncate(num);
		}
		return null;
	}
}
