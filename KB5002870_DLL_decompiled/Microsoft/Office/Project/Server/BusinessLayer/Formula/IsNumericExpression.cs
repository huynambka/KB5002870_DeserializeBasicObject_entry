using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class IsNumericExpression : UnaryExpression
{
	public override string Name => "IsNumeric";

	public IsNumericExpression(Expression expression)
		: base(expression, ExpressionType.IsNumericExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		return FormulaConvert.IsNumeric(context.TextConverter, value);
	}
}
