using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class VariantExpression : UnaryExpression
{
	public override string Name => "CVar";

	public VariantExpression(Expression expression)
		: base(expression, ExpressionType.VariantExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object obj = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, obj))
		{
			return FormulaConvert.ToNumber(context.TextConverter, obj);
		}
		return FormulaConvert.ToString(context.TextConverter, obj);
	}
}
