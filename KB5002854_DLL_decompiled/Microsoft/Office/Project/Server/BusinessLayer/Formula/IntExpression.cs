using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class IntExpression : UnaryExpression
{
	public override string Name => "Int";

	public IntExpression(Expression expression)
		: base(expression, ExpressionType.IntExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			bool valid = true;
			int num = FormulaConvert.ToInt32(null, Math.Floor(FormulaConvert.ToNumber(context.TextConverter, value)), ref valid);
			if (valid)
			{
				return num;
			}
		}
		return null;
	}
}
