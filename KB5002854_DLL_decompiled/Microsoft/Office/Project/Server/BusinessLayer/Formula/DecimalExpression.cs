using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DecimalExpression : UnaryExpression
{
	public override string Name => "CDec";

	public DecimalExpression(Expression expression)
		: base(expression, ExpressionType.DecimalExpression)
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
