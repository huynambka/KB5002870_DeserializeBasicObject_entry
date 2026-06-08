using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class LogExpression : UnaryExpression
{
	public override string Name => "Log";

	public LogExpression(Expression expression)
		: base(expression, ExpressionType.LogExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return Math.Log(FormulaConvert.ToNumber(context.TextConverter, value));
		}
		return null;
	}
}
