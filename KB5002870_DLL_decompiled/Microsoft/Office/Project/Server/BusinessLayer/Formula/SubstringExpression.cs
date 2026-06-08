using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class SubstringExpression : Expression
{
	internal Expression textExpression;

	internal Expression startExpression;

	internal Expression lengthExpression;

	public override string Name => "Mid";

	public SubstringExpression(Expression textExpression, Expression startExpression, Expression lengthExpression)
		: base(ExpressionType.SubstringExpression)
	{
		this.textExpression = textExpression;
		this.startExpression = startExpression;
		this.lengthExpression = lengthExpression;
		InitDependentFields(Expression.Merge(this.textExpression.GetDependentFields(), this.startExpression.GetDependentFields(), this.lengthExpression.GetDependentFields()));
	}

	public SubstringExpression(Expression textExpression, Expression startExpression)
		: base(ExpressionType.SubstringExpression)
	{
		this.textExpression = textExpression;
		this.startExpression = startExpression;
		InitDependentFields(Expression.Merge(this.textExpression.GetDependentFields(), this.startExpression.GetDependentFields()));
	}

	public SubstringExpression(Expression textExpression)
		: base(ExpressionType.SubstringExpression)
	{
		this.textExpression = textExpression;
		InitDependentFields(this.textExpression.GetDependentFields());
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = ((startExpression == null) ? ((object)0) : startExpression.Evaluate(context, nodeId));
		bool valid = true;
		int num = FormulaConvert.ToInt32(context.TextConverter, value, ref valid) - 1;
		if (valid)
		{
			string text = FormulaConvert.ToString(context.TextConverter, textExpression.Evaluate(context, nodeId));
			if (text != null)
			{
				int num2 = text.Length - num;
				if (lengthExpression != null)
				{
					object value2 = lengthExpression.Evaluate(context, nodeId);
					num2 = FormulaConvert.ToInt32(context.TextConverter, value2, ref valid);
					if (!valid || num2 < 0)
					{
						return null;
					}
					if (num2 == 0)
					{
						return string.Empty;
					}
					if (num + num2 > text.Length)
					{
						num2 = text.Length - num;
					}
				}
				if (valid)
				{
					if (num < 0)
					{
						return null;
					}
					if (num >= text.Length)
					{
						return string.Empty;
					}
					return text.Substring(num, num2);
				}
			}
		}
		return null;
	}
}
