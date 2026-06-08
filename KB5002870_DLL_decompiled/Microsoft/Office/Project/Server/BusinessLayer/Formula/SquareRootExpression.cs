using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class SquareRootExpression : UnaryExpression
{
	public override string Name => "Sqr";

	public SquareRootExpression(Expression expression)
		: base(expression, ExpressionType.SquareRootExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return Math.Sqrt(FormulaConvert.ToNumber(context.TextConverter, value));
		}
		return null;
	}
}
