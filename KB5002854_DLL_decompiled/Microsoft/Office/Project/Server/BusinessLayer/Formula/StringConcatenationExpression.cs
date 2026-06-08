using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class StringConcatenationExpression : BinaryExpression
{
	public override string Name => "StringAdd";

	public StringConcatenationExpression(Expression expression1, Expression expression2)
		: base(expression1, expression2, ExpressionType.StringConcatenationExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object obj = base.Expression1.Evaluate(context, nodeId);
		object obj2 = base.Expression2.Evaluate(context, nodeId);
		string text = FormulaConvert.ToString(context.TextConverter, obj);
		string text2 = FormulaConvert.ToString(context.TextConverter, obj2);
		if (string.IsNullOrEmpty(text))
		{
			return text2;
		}
		if (string.IsNullOrEmpty(text2))
		{
			return text;
		}
		return text + text2;
	}
}
