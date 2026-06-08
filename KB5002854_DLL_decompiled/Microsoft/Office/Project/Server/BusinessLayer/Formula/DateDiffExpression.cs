using System;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DateDiffExpression : Expression
{
	internal Expression unitExpression;

	internal Expression date1Expression;

	internal Expression date2Expression;

	internal Expression dayOfTheWeekExpression;

	internal Expression firstWeekExpression;

	public override string Name => "DateDiff";

	public DateDiffExpression(Expression unitExpression, Expression date1Expression, Expression date2Expression)
		: this(unitExpression, date1Expression, date2Expression, null, null)
	{
	}

	public DateDiffExpression(Expression unitExpression, Expression date1Expression, Expression date2Expression, Expression dayOfTheWeekExpression)
		: this(unitExpression, date1Expression, date2Expression, dayOfTheWeekExpression, null)
	{
	}

	public DateDiffExpression(Expression unitExpression, Expression date1Expression, Expression date2Expression, Expression dayOfTheWeekExpression, Expression firstWeekExpression)
		: base(ExpressionType.DateDiffExpression)
	{
		this.unitExpression = unitExpression;
		this.date1Expression = date1Expression;
		this.date2Expression = date2Expression;
		this.dayOfTheWeekExpression = dayOfTheWeekExpression;
		this.firstWeekExpression = firstWeekExpression;
		InitDependentFields(Expression.Merge(this.date1Expression.GetDependentFields(), this.date2Expression.GetDependentFields()));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		bool valid = true;
		DateTime date = FormulaConvert.ToDate(context.TextConverter, MissingTimeAction.DefaultStart, date1Expression.Evaluate(context, nodeId), ref valid);
		date = FormulaConvert.ConstrainDateTime(date, ref valid);
		if (!valid)
		{
			return null;
		}
		DateTime date2 = FormulaConvert.ToDate(context.TextConverter, MissingTimeAction.DefaultFinish, date2Expression.Evaluate(context, nodeId), ref valid);
		date2 = FormulaConvert.ConstrainDateTime(date2, ref valid);
		if (!valid)
		{
			return null;
		}
		object obj = unitExpression.Evaluate(context, nodeId);
		if (obj == null)
		{
			return null;
		}
		switch (obj as string)
		{
		case "yyyy":
			return date2.Year - date.Year;
		case "q":
			return 4 * (date2.Year - date.Year) + (date2.Month - 1) / 3 - (date.Month - 1) / 3;
		case "m":
			return 12 * (date2.Year - date.Year) + date2.Month - date.Month;
		case "y":
			return (int)date2.Subtract(FormulaConvert.InternalBaseDate).TotalDays - (int)date.Subtract(FormulaConvert.InternalBaseDate).TotalDays;
		case "d":
			return (int)date2.Subtract(date).TotalDays;
		case "w":
			return (int)date2.Subtract(date).TotalDays / 7;
		case "ww":
		{
			int num = 0;
			if (dayOfTheWeekExpression != null)
			{
				num = FormulaConvert.ToInt32(context.TextConverter, dayOfTheWeekExpression.Evaluate(context, nodeId), ref valid);
				if (!valid)
				{
					return null;
				}
				switch (num)
				{
				default:
					return null;
				case 2:
				case 3:
				case 4:
				case 5:
				case 6:
				case 7:
					num--;
					break;
				case 0:
				case 1:
					break;
				}
			}
			DateTime value = FormulaConvert.InternalBaseDate.Subtract(new TimeSpan(8 - num, 0, 0, 0));
			return (int)date2.Subtract(value).TotalDays / 7 - (int)date.Subtract(value).TotalDays / 7;
		}
		case "h":
			return (int)date2.Subtract(date).TotalHours;
		case "n":
			return (int)date2.Subtract(date).TotalMinutes;
		case "s":
			return (int)date2.Subtract(date).TotalSeconds;
		default:
			return null;
		}
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", unitExpression, ", ", date1Expression, ", ", date2Expression, ", ", dayOfTheWeekExpression, ", ", firstWeekExpression, ")");
	}
}
