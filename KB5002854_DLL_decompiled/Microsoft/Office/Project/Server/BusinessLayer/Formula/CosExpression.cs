using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class CosExpression : UnaryExpression
{
	public override string Name => "Cos";

	public CosExpression(Expression expression)
		: base(expression, ExpressionType.CosExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return Math.Cos(FormulaConvert.ToNumber(context.TextConverter, value));
		}
		return null;
	}
}
