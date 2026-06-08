using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class SingleExpression : UnaryExpression
{
	public override string Name => "CSng";

	public SingleExpression(Expression expression)
		: base(expression, ExpressionType.SingleExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return (float)FormulaConvert.ToNumber(context.TextConverter, value);
		}
		return null;
	}
}
