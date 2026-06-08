using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class NumberExpression : UnaryExpression
{
	public override string Name => "Val";

	public NumberExpression(Expression expression)
		: base(expression, ExpressionType.NumberExpression)
	{
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object obj = base.Expression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, obj))
		{
			return FormulaConvert.ToNumber(context.TextConverter, obj);
		}
		if (obj is string)
		{
			string s = obj.ToString().Replace(" ", "");
			if (context.TextConverter.Number.TryParse(s, ignoreTrailingChars: true, allowHex: true, out var result))
			{
				return result;
			}
		}
		return 0.0;
	}
}
