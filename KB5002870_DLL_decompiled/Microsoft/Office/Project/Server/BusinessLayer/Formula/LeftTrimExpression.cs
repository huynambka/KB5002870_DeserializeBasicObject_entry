using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class LeftTrimExpression : UnaryExpression
{
	public override string Name => "LTrim";

	public LeftTrimExpression(Expression textExpression)
		: base(textExpression, ExpressionType.LeftTrimExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return FormulaConvert.ToString(context.TextConverter, base.Expression.Evaluate(context, nodeId))?.TrimStart();
	}
}
