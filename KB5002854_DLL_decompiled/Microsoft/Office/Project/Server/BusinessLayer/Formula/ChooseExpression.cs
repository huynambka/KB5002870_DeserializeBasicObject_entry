using System;
using System.Text;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ChooseExpression : Expression
{
	public const int MaximumArgumentCount = 29;

	internal Expression[] subExpressions;

	public override string Name => "Choose";

	public ChooseExpression(Expression[] subExpressions)
		: base(ExpressionType.ChooseExpression)
	{
		if (subExpressions == null || subExpressions.Length < 2)
		{
			throw new ParseException("ChooseExpression requires at least two arguments.");
		}
		if (subExpressions.Length > 29)
		{
			throw new ParseException($"ChooseExpression can accept {29} arguments at most");
		}
		this.subExpressions = subExpressions;
		InitDependentFields(Expression.Merge(this.subExpressions));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = subExpressions[0].Evaluate(context, nodeId);
		if (FormulaConvert.IsNumeric(context.TextConverter, value))
		{
			bool valid = true;
			int num = FormulaConvert.ToInt32(context.TextConverter, value, ref valid);
			if (valid && num >= 1 && num < subExpressions.Length)
			{
				return subExpressions[num].Evaluate(context, nodeId);
			}
		}
		return null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Name);
		stringBuilder.Append("(");
		stringBuilder.Append(subExpressions[0]);
		for (int i = 1; i < subExpressions.Length; i++)
		{
			stringBuilder.Append(", ");
			stringBuilder.Append(subExpressions[i].ToString());
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}
}
