using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DatePartExpression : Expression
{
	internal Expression dateExpression;

	internal Expression formatExpression;

	internal Expression dayExpression;

	internal Expression weekExpression;

	public override string Name => "DatePart";

	public DatePartExpression(Expression formatExpression, Expression dateExpression)
		: this(formatExpression, dateExpression, new ConstantExpression(1), new ConstantExpression(1))
	{
	}

	public DatePartExpression(Expression formatExpression, Expression dateExpression, Expression dayExpression)
		: this(dateExpression, formatExpression, dayExpression, new ConstantExpression(1))
	{
	}

	public DatePartExpression(Expression formatExpression, Expression dateExpression, Expression dayExpression, Expression weekExpression)
		: base(ExpressionType.DatePartExpression)
	{
		this.dateExpression = dateExpression;
		this.formatExpression = formatExpression;
		this.dayExpression = dayExpression;
		this.weekExpression = weekExpression;
		InitDependentFields(Expression.Merge(Expression.Merge(this.dateExpression.GetDependentFields(), this.formatExpression.GetDependentFields()), Expression.Merge(this.dayExpression.GetDependentFields(), this.weekExpression.GetDependentFields())));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = dateExpression.Evaluate(context, nodeId);
		bool valid = true;
		FormulaConvert.ToDate(context.TextConverter, value, ref valid);
		if (valid)
		{
			formatExpression.Evaluate(context, nodeId);
			object value2 = dayExpression.Evaluate(context, nodeId);
			object value3 = weekExpression.Evaluate(context, nodeId);
			if (FormulaConvert.IsNumeric(context.TextConverter, value2) && FormulaConvert.IsNumeric(context.TextConverter, value3))
			{
				FormulaConvert.ToInt32(context.TextConverter, value2, ref valid);
				FormulaConvert.ToInt32(context.TextConverter, value3, ref valid);
			}
		}
		return null;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", dateExpression, ", ", formatExpression, ", ", dayExpression, ", ", weekExpression, ")");
	}
}
