using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class SinExpression : UnaryExpression
{
	public override string Name => "Sin";

	public SinExpression(Expression expression)
		: base(expression, ExpressionType.SinExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return Math.Sin(FormulaConvert.ToNumber(context.TextConverter, value));
		}
		return null;
	}
}
