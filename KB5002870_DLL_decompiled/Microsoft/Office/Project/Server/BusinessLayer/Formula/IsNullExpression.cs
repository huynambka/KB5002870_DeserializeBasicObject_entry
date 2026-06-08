using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class IsNullExpression : UnaryExpression
{
	public override string Name => "IsNull";

	public IsNullExpression(Expression expression)
		: base(expression, ExpressionType.IsNullExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression.Evaluate(context, nodeId);
		return FormulaConvert.IsNull(value);
	}
}
