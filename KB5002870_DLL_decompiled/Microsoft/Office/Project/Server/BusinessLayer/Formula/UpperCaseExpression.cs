using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class UpperCaseExpression : UnaryExpression
{
	public override string Name => "UCase";

	public UpperCaseExpression(Expression textExpression)
		: base(textExpression, ExpressionType.UpperCaseExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return FormulaConvert.ToString(context.TextConverter, base.Expression.Evaluate(context, nodeId))?.ToUpperInvariant();
	}
}
