using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class LeftExpression : BinaryExpression
{
	public override string Name => "Left";

	public LeftExpression(Expression textExpression, Expression lengthExpression)
		: base(textExpression, lengthExpression, ExpressionType.LeftExpression)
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
			if (text != null && valid)
			{
				if (num >= text.Length)
				{
					return text;
				}
				if (num < 0)
				{
					return null;
				}
				if (num == 0)
				{
					return string.Empty;
				}
				return text.Substring(0, num);
			}
		}
		return null;
	}
}
