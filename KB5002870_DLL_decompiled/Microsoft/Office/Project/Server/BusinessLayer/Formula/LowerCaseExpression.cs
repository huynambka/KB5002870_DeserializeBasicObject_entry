using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class LowerCaseExpression : UnaryExpression
{
	public override string Name => "LCase";

	public LowerCaseExpression(Expression textExpression)
		: base(textExpression, ExpressionType.LowerCaseExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return FormulaConvert.ToString(context.TextConverter, base.Expression.Evaluate(context, nodeId))?.ToLowerInvariant();
	}
}
