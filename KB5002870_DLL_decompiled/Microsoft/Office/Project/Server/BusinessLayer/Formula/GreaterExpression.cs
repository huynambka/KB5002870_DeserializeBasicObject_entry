using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class GreaterExpression : BinaryExpression
{
	public override string Name => "Greater";

	public GreaterExpression(Expression expression1, Expression expression2)
		: base(expression1, expression2, ExpressionType.GreaterExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression1.Evaluate(context, nodeId);
		object value2 = base.Expression2.Evaluate(context, nodeId);
		return FormulaConvert.FormulaGreater(context.TextConverter, value, value2);
	}
}
