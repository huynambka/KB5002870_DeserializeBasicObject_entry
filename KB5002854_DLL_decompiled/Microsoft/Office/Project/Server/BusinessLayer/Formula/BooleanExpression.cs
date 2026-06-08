using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class BooleanExpression : UnaryExpression
{
	public override string Name => "CBool";

	public BooleanExpression(Expression expression)
		: base(expression, ExpressionType.BooleanExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		if (!FormulaConvert.IsNull(value))
		{
			bool valid = true;
			bool flag = FormulaConvert.ToFlag(context.TextConverter, value, anyTextIsTrue: false, parseText: false, ref valid);
			if (valid)
			{
				return flag;
			}
		}
		return null;
	}
}
