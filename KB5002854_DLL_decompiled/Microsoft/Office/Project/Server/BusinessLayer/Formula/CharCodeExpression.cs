using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class CharCodeExpression : UnaryExpression
{
	public override string Name => "Asc";

	public CharCodeExpression(Expression textExpression)
		: base(textExpression, ExpressionType.CharCodeExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		string text = FormulaConvert.ToString(context.TextConverter, base.Expression.Evaluate(context, nodeId));
		if (!string.IsNullOrEmpty(text))
		{
			return (int)text[0];
		}
		return null;
	}
}
