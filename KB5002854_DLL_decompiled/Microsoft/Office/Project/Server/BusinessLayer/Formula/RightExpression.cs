using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class RightExpression : BinaryExpression
{
	public override string Name => "Right";

	public RightExpression(Expression textExpression, Expression lengthExpression)
		: base(textExpression, lengthExpression, ExpressionType.RightExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = base.Expression2.Evaluate(context, nodeId);
		bool valid = true;
		int num = FormulaConvert.ToInt32(context.TextConverter, value, ref valid);
		if (valid)
		{
			string text = FormulaConvert.ToString(context.TextConverter, base.Expression1.Evaluate(context, nodeId));
			if (text != null)
			{
				int num2 = text.Length - num;
				if (num2 < 0)
				{
					return text;
				}
				if (num2 > text.Length)
				{
					return null;
				}
				if (num2 == text.Length)
				{
					return string.Empty;
				}
				return text.Substring(num2, num);
			}
		}
		return null;
	}
}
