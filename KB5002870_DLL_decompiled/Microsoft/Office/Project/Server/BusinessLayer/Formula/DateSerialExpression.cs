using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DateSerialExpression : Expression
{
	internal Expression yearExpression;

	internal Expression monthExpression;

	internal Expression dayExpression;

	public override string Name => "DateSerial";

	public DateSerialExpression(Expression yearExpression, Expression monthExpression, Expression dayExpression)
		: base(ExpressionType.DateSerialExpression)
	{
		this.yearExpression = yearExpression;
		this.monthExpression = monthExpression;
		this.dayExpression = dayExpression;
		InitDependentFields(Expression.Merge(this.yearExpression.GetDependentFields(), this.monthExpression.GetDependentFields(), this.dayExpression.GetDependentFields()));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = yearExpression.Evaluate(context, nodeId);
		object value2 = monthExpression.Evaluate(context, nodeId);
		object value3 = dayExpression.Evaluate(context, nodeId);
		if (FormulaConvert.IsNumber(value) && FormulaConvert.IsNumber(value2) && FormulaConvert.IsNumber(value3))
		{
			bool valid = true;
			int num = FormulaConvert.ToInt32(context.TextConverter, value, ref valid);
			if (num < 100)
			{
				num = ((num >= 30) ? (num + 1900) : (num + 2000));
			}
			if (num < 100)
			{
				valid = false;
			}
			int num2 = FormulaConvert.ToInt32(context.TextConverter, value2, ref valid);
			int num3 = FormulaConvert.ToInt32(context.TextConverter, value3, ref valid);
			if (valid)
			{
				DateTime dateTime = FormulaConvert.ToDate(null, new DateTime(num, 1, 1), ref valid);
				if (valid)
				{
					try
					{
						dateTime = dateTime.AddMonths(num2 - 1).AddDays(num3 - 1);
					}
					catch (ArgumentOutOfRangeException)
					{
						return null;
					}
					return dateTime;
				}
			}
		}
		return null;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", yearExpression, ", ", monthExpression, ", ", dayExpression, ")");
	}
}
