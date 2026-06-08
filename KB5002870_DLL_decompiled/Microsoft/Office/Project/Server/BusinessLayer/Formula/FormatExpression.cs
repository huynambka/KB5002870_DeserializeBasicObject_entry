using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class FormatExpression : Expression
{
	internal Expression valueExpression;

	internal Expression formatExpression;

	internal Expression dayExpression;

	internal Expression weekExpression;

	public override string Name => "Format";

	public FormatExpression(Expression valueExpression)
		: this(valueExpression, null, null, null)
	{
	}

	public FormatExpression(Expression valueExpression, Expression formatExpression)
		: this(valueExpression, formatExpression, null, null)
	{
	}

	public FormatExpression(Expression valueExpression, Expression formatExpression, Expression dayExpression)
		: this(valueExpression, formatExpression, dayExpression, null)
	{
	}

	public FormatExpression(Expression valueExpression, Expression formatExpression, Expression dayExpression, Expression weekExpression)
		: base(ExpressionType.FormatExpression)
	{
		this.valueExpression = valueExpression;
		this.formatExpression = formatExpression;
		this.dayExpression = dayExpression;
		this.weekExpression = weekExpression;
		FieldExpression[] fields = this.valueExpression.GetDependentFields();
		if (this.formatExpression != null)
		{
			fields = Expression.Merge(fields, this.formatExpression.GetDependentFields());
		}
		if (this.dayExpression != null)
		{
			fields = Expression.Merge(fields, this.dayExpression.GetDependentFields());
		}
		if (this.weekExpression != null)
		{
			fields = Expression.Merge(fields, this.weekExpression.GetDependentFields());
		}
		InitDependentFields(fields);
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		return FormulaConvert.ToString(context.TextConverter, valueExpression.Evaluate(context, nodeId));
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", valueExpression, ", ", formatExpression, ", ", dayExpression, ", ", weekExpression, ")");
	}
}
