using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class RightTrimExpression : UnaryExpression
{
	public override string Name => "RTrim";

	public RightTrimExpression(Expression textExpression)
		: base(textExpression, ExpressionType.RightTrimExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return FormulaConvert.ToString(context.TextConverter, base.Expression.Evaluate(context, nodeId))?.TrimEnd();
	}
}
