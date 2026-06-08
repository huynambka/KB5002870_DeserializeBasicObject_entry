using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class AndExpression : BinaryExpression
{
	public override string Name => "And";

	public AndExpression(Expression expression1, Expression expression2)
		: base(expression1, expression2, ExpressionType.AndExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression1.Evaluate(context, nodeId);
		object value2 = base.Expression2.Evaluate(context, nodeId);
		bool valid = true;
		bool flag = FormulaConvert.ToFlag(context.TextConverter, value, ref valid);
		bool flag2 = FormulaConvert.ToFlag(context.TextConverter, value2, ref valid);
		if (valid)
		{
			return flag && flag2;
		}
		return false;
	}
}
