using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class AddExpression : BinaryExpression
{
	public override string Name => "Add";

	public AddExpression(Expression expression1, Expression expression2)
		: base(expression1, expression2, ExpressionType.AddExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object obj = base.Expression1.Evaluate(context, nodeId);
		object obj2 = base.Expression2.Evaluate(context, nodeId);
		if (obj is string && obj2 is string)
		{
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
		return FormulaConvert.Add(context.TextConverter, obj, obj2);
	}
}
