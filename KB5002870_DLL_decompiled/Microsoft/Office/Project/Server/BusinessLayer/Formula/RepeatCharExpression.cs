using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class RepeatCharExpression : BinaryExpression
{
	public override string Name => "String";

	public RepeatCharExpression(Expression characterExpression, Expression countExpression)
		: base(characterExpression, countExpression, ExpressionType.RepeatCharExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object obj = base.Expression2.Evaluate(context, nodeId);
		if (obj is string || obj is char)
		{
			string text = FormulaConvert.ToString(context.TextConverter, obj);
			if (!string.IsNullOrEmpty(text))
			{
				object value = base.Expression1.Evaluate(context, nodeId);
				bool valid = true;
				int num = FormulaConvert.ToInt32(context.TextConverter, value, ref valid);
				if (num >= 0 && num < 256)
				{
					return new string(text[0], num);
				}
			}
		}
		return null;
	}
}
