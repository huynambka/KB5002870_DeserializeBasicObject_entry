using System;
using System.Text;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class SwitchExpression : Expression
{
	public const int MaximumArgumentCount = 28;

	internal Expression[] subExpressions;

	public override string Name => "Switch";

	public SwitchExpression(Expression[] subExpressions)
		: base(ExpressionType.SwitchExpression)
	{
		if (subExpressions == null)
		{
			subExpressions = new Expression[0];
		}
		if (subExpressions.Length % 2 != 0)
		{
			throw new ParseException("SwitchExpression requires an even number of subexpressions.");
		}
		if (subExpressions.Length > 28)
		{
			throw new ParseException($"SwitchExpression can accept {28} arguments at most");
		}
		this.subExpressions = subExpressions;
		InitDependentFields(Expression.Merge(this.subExpressions));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		int num = 0;
		while (valid && num < subExpressions.Length)
		{
			object value = subExpressions[num].Evaluate(context, nodeId);
			if (FormulaConvert.ToFlag(context.TextConverter, value, ref valid) && valid)
			{
				return subExpressions[num + 1].Evaluate(context, nodeId);
			}
			num += 2;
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
