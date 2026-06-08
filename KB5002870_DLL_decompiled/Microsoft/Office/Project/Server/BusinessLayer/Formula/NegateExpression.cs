using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class NegateExpression : UnaryExpression
{
	public override string Name => "Negate";

	public NegateExpression(Expression expression)
		: base(expression, ExpressionType.NegateExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return 0.0 - FormulaConvert.ToNumber(context.TextConverter, value);
		}
		return null;
	}
}
