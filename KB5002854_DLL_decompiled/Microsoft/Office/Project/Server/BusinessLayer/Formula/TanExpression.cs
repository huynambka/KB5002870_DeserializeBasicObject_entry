using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class TanExpression : UnaryExpression
{
	public override string Name => "Tan";

	public TanExpression(Expression expression)
		: base(expression, ExpressionType.TanExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return Math.Tan(FormulaConvert.ToNumber(context.TextConverter, value));
		}
		return null;
	}
}
