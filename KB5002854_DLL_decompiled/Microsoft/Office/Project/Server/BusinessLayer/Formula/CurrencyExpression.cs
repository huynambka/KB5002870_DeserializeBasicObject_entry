using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class CurrencyExpression : UnaryExpression
{
	public override string Name => "CCur";

	public CurrencyExpression(Expression expression)
		: base(expression, ExpressionType.CurrencyExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return FormulaConvert.ToCurrency(context.TextConverter, value);
		}
		return null;
	}
}
