using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class StringComparisonExpression : Expression
{
	internal Expression text1Expression;

	internal Expression text2Expression;

	internal Expression compareExpression;

	public override string Name => "StrComp";

	public StringComparisonExpression(Expression text1Expression, Expression text2Expression)
		: base(ExpressionType.StringComparisonExpression)
	{
		this.text1Expression = text1Expression;
		this.text2Expression = text2Expression;
		InitDependentFields(Expression.Merge(this.text1Expression.GetDependentFields(), this.text2Expression.GetDependentFields()));
	}

	public StringComparisonExpression(Expression text1Expression, Expression text2Expression, Expression compareExpression)
		: base(ExpressionType.StringComparisonExpression)
	{
		this.text1Expression = text1Expression;
		this.text2Expression = text2Expression;
		this.compareExpression = compareExpression;
		InitDependentFields(Expression.Merge(this.text1Expression.GetDependentFields(), this.text2Expression.GetDependentFields(), this.compareExpression.GetDependentFields()));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object obj = text1Expression.Evaluate(context, nodeId);
		object obj2 = text2Expression.Evaluate(context, nodeId);
		if (obj != null && obj2 != null)
		{
			return string.Compare(FormulaConvert.ToString(context.TextConverter, obj), FormulaConvert.ToString(context.TextConverter, obj2), StringComparison.InvariantCulture);
		}
		if (obj == obj2)
		{
			return 0;
		}
		if (obj == null)
		{
			return -1;
		}
		return 1;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", text1Expression, ", ", text2Expression, (compareExpression == null) ? "" : (", " + compareExpression.ToString()), ")");
	}
}
