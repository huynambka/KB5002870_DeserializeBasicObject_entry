using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DivideExpression : BinaryExpression
{
	public override string Name => "Divide";

	public DivideExpression(Expression expression1, Expression expression2)
		: base(expression1, expression2, ExpressionType.DivideExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression1.Evaluate(context, nodeId);
		object value2 = base.Expression2.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value) && FormulaConvert.IsNumeric(context.TextConverter, value2))
		{
			return FormulaConvert.ToNumber(context.TextConverter, value) / FormulaConvert.ToNumber(context.TextConverter, value2);
		}
		return null;
	}
}
