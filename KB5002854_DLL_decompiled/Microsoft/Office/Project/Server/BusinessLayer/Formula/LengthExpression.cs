using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class LengthExpression : UnaryExpression
{
	public override string Name => "Len";

	public LengthExpression(Expression textExpression)
		: base(textExpression, ExpressionType.LengthExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		string text = FormulaConvert.ToString(context.TextConverter, base.Expression.Evaluate(context, nodeId));
		if (text != null)
		{
			return text.Length;
		}
		return null;
	}
}
