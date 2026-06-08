using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class NotEqualExpression : BinaryExpression
{
	public override string Name => "NotEqual";

	public NotEqualExpression(Expression expression1, Expression expression2)
		: base(expression1, expression2, ExpressionType.NotEqualExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression1.Evaluate(context, nodeId);
		object value2 = base.Expression2.Evaluate(context, nodeId);
		return !FormulaConvert.FormulaEquals(context.TextConverter, value, value2);
	}
}
