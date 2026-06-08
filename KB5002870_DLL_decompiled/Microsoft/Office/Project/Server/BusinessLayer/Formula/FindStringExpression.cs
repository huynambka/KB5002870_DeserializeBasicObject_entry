using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class FindStringExpression : Expression
{
	internal Expression startExpression;

	internal Expression textExpression;

	internal Expression targetExpression;

	internal Expression compareExpression;

	public override string Name => "InStr";

	public FindStringExpression(Expression textExpression, Expression targetExpression)
		: base(ExpressionType.FindStringExpression)
	{
		this.textExpression = textExpression;
		this.targetExpression = targetExpression;
		InitDependentFields(Expression.Merge(this.textExpression.GetDependentFields(), this.targetExpression.GetDependentFields()));
	}

	public FindStringExpression(Expression startExpression, Expression textExpression, Expression targetExpression)
		: base(ExpressionType.FindStringExpression)
	{
		this.startExpression = startExpression;
		this.textExpression = textExpression;
		this.targetExpression = targetExpression;
		InitDependentFields(Expression.Merge(this.startExpression.GetDependentFields(), this.textExpression.GetDependentFields(), this.targetExpression.GetDependentFields()));
	}

	public FindStringExpression(Expression startExpression, Expression textExpression, Expression targetExpression, Expression compareExpression)
		: base(ExpressionType.FindStringExpression)
	{
		this.startExpression = startExpression;
		this.textExpression = textExpression;
		this.targetExpression = targetExpression;
		this.compareExpression = compareExpression;
		InitDependentFields(Expression.Merge(this.startExpression.GetDependentFields(), Expression.Merge(this.compareExpression.GetDependentFields(), this.textExpression.GetDependentFields(), this.targetExpression.GetDependentFields()), this.compareExpression.GetDependentFields()));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		string text = FormulaConvert.ToString(context.TextConverter, textExpression.Evaluate(context, nodeId));
		string text2 = FormulaConvert.ToString(context.TextConverter, targetExpression.Evaluate(context, nodeId));
		if (text != null && text2 != null)
		{
			int num = 0;
			if (startExpression != null)
			{
				object value = startExpression.Evaluate(context, nodeId);
				bool valid = true;
				num = FormulaConvert.ToInt32(context.TextConverter, value, ref valid) - 1;
				if (!valid || num > text.Length || num < 0)
				{
					return null;
				}
			}
			return text.IndexOf(text2, num, StringComparison.CurrentCulture) + 1;
		}
		return null;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", (startExpression == null) ? "" : (startExpression.ToString() + ", "), textExpression, ", ", targetExpression, (compareExpression == null) ? "" : (", " + compareExpression.ToString()), ")");
	}
}
