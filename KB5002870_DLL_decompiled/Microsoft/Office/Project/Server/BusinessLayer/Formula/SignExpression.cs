using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class SignExpression : UnaryExpression
{
	public override string Name => "Sgn";

	public SignExpression(Expression expression)
		: base(expression, ExpressionType.SignExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			return Math.Sign(FormulaConvert.ToNumber(context.TextConverter, value));
		}
		return null;
	}
}
