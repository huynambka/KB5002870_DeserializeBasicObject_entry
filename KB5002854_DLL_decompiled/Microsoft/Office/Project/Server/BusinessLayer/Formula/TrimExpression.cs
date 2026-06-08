using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class TrimExpression : UnaryExpression
{
	public override string Name => "Trim";

	public TrimExpression(Expression textExpression)
		: base(textExpression, ExpressionType.TrimExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return FormulaConvert.ToString(context.TextConverter, base.Expression.Evaluate(context, nodeId))?.Trim();
	}
}
