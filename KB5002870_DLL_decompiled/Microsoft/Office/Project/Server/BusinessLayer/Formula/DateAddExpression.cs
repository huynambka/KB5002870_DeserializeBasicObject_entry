using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DateAddExpression : Expression
{
	private class DateInterval
	{
		public const int MinInterval = 0;

		public const int Year = 0;

		public const int Quarter = 1;

		public const int Month = 2;

		public const int DayOfYear = 3;

		public const int Day = 4;

		public const int WeekOfYear = 5;

		public const int Weekday = 6;

		public const int Hour = 7;

		public const int Minute = 8;

		public const int Second = 9;

		public const int MaxInterval = 9;
	}

	internal Expression intervalExpression;

	internal Expression numberExpression;

	internal Expression dateExpression;

	public override string Name => "DateAdd";

	public DateAddExpression(Expression intervalExpression, Expression numberExpression, Expression dateExpression)
		: base(ExpressionType.DateAddExpression)
	{
		this.intervalExpression = intervalExpression;
		this.numberExpression = numberExpression;
		this.dateExpression = dateExpression;
		InitDependentFields(Expression.Merge(this.intervalExpression.GetDependentFields(), this.numberExpression.GetDependentFields(), this.dateExpression.GetDependentFields()));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		if (!EvaluateSubExpressions(context, nodeId, out var interval, out var number, out var date))
		{
			return null;
		}
		bool valid = true;
		DateTime? dateTime = null;
		try
		{
			dateTime = DateAdd(interval, number, date);
			dateTime = FormulaConvert.ConstrainDateTime(dateTime.Value, ref valid);
		}
		catch (ArgumentOutOfRangeException)
		{
		}
		catch (ArgumentException)
		{
		}
		return valid ? dateTime : ((DateTime?)null);
	}

	private static DateTime DateAdd(int interval, double number, DateTime date)
	{
		switch (interval)
		{
		case 3:
		case 4:
		case 6:
			return date.AddDays(number);
		case 7:
			return date.AddHours(number);
		case 8:
			return date.AddMinutes(number);
		case 2:
			return date.AddMonths((int)number);
		case 1:
			return date.AddMonths((int)number * 3);
		case 9:
			return date.AddSeconds(number);
		case 5:
			return date.AddDays(number * 7.0);
		case 0:
			return date.AddYears((int)number);
		default:
			throw new ArgumentException("Invalid interval", "interval");
		}
	}

	private bool EvaluateSubExpressions(IFieldEvaluator context, Guid nodeId, out int interval, out double number, out DateTime date)
	{
		interval = 0;
		number = 0.0;
		date = default(DateTime);
		string interval2 = FormulaConvert.ToString(context.TextConverter, intervalExpression.Evaluate(context, nodeId));
		interval = ConvertIntervalStringToEnum(context, interval2, out var valid);
		if (!valid)
		{
			return false;
		}
		number = FormulaConvert.ToNumber(context.TextConverter, numberExpression.Evaluate(context, nodeId), HexParseInfo.Int32, allowText: true, ref valid);
		if (!valid)
		{
			return false;
		}
		date = FormulaConvert.ToDate(context.TextConverter, dateExpression.Evaluate(context, nodeId), ref valid);
		if (!valid)
		{
			return false;
		}
		date = FormulaConvert.ConstrainDateTime(date, ref valid);
		return valid;
	}

	private int ConvertIntervalStringToEnum(IFieldEvaluator context, string interval, out bool valid)
	{
		if (FormulaConvert.TryParseIntegerString(interval, out var number))
		{
			return ValidateIntegerInterval(number, out valid);
		}
		valid = true;
		switch (interval.ToLowerInvariant())
		{
		case "d":
			return 4;
		case "y":
			return 3;
		case "h":
			return 7;
		case "n":
			return 8;
		case "m":
			return 2;
		case "q":
			return 1;
		case "s":
			return 9;
		case "w":
			return 6;
		case "ww":
			return 5;
		case "yyyy":
			return 0;
		default:
			valid = false;
			return 4;
		}
	}

	private int ValidateIntegerInterval(int number, out bool valid)
	{
		valid = 0 <= number && number <= 9;
		return number;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", intervalExpression, ", ", numberExpression, ", ", dateExpression, ")");
	}
}
