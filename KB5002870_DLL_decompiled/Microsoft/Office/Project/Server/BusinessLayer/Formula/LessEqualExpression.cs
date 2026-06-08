using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class LessEqualExpression : BinaryExpression
{
	public override string Name => "LessEqual";

	public LessEqualExpression(Expression expression1, Expression expression2)
		: base(expression1, expression2, ExpressionType.LessEqualExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression1.Evaluate(context, nodeId);
		object value2 = base.Expression2.Evaluate(context, nodeId);
		return FormulaConvert.FormulaGreaterEqual(context.TextConverter, value2, value);
	}
}
