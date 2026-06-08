using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class NumberToStringExpression : UnaryExpression
{
	public override string Name => "Str";

	public NumberToStringExpression(Expression expression)
		: base(expression, ExpressionType.NumberToStringExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object obj = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, obj))
		{
			return FormulaConvert.ToString(context.TextConverter, obj);
		}
		return null;
	}
}
