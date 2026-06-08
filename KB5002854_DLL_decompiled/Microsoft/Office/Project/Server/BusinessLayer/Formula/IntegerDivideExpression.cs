using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class IntegerDivideExpression : BinaryExpression
{
	public override string Name => "DIV";

	public IntegerDivideExpression(Expression expression1, Expression expression2)
		: base(expression1, expression2, ExpressionType.IntegerDivideExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression1.Evaluate(context, nodeId);
		object value2 = base.Expression2.Evaluate(context, nodeId);
		bool valid = true;
		int num = FormulaConvert.ToInt32(context.TextConverter, value, ref valid);
		if (!valid)
		{
			return null;
		}
		int num2 = FormulaConvert.ToInt32(context.TextConverter, value2, ref valid);
		if (valid && num2 != 0)
		{
			return num / num2;
		}
		return null;
	}
}
