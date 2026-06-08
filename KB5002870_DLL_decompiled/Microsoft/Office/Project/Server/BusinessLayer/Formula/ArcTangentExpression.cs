using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ArcTangentExpression : UnaryExpression
{
	public override string Name => "Atn";

	public ArcTangentExpression(Expression expression)
		: base(expression, ExpressionType.ArcTangentExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return Math.Atan(FormulaConvert.ToNumber(context.TextConverter, value));
		}
		return null;
	}
}
