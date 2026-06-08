using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ParenthesisExpression : UnaryExpression
{
	public override string Name => "Parenthesis";

	public ParenthesisExpression(Expression expression)
		: base(expression, ExpressionType.ParenthesisExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return base.Expression.Evaluate(context, nodeId);
	}
}
