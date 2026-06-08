using System;
using System.Globalization;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DateConversionExpression : Expression
{
	private const string ProjDateConvShortWeekFormat = "pjDate_Www_dd";

	private const string ProjDateConvLongWeekFormat = "pjDate_Www_dd_yy_hh_mmAM";

	internal Expression dateExpression;

	internal Expression unitsExpression;

	public override string Name => "ProjDateConv";

	public DateConversionExpression(Expression dateExpression)
		: base(ExpressionType.DateConversionExpression)
	{
		this.dateExpression = dateExpression;
		InitDependentFields(this.dateExpression.GetDependentFields());
	}

	public DateConversionExpression(Expression dateExpression, Expression unitsExpression)
		: base(ExpressionType.DateConversionExpression)
	{
		this.dateExpression = dateExpression;
		this.unitsExpression = unitsExpression;
		InitDependentFields(Expression.Merge(this.dateExpression.GetDependentFields(), this.unitsExpression.GetDependentFields()));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		object value = dateExpression.Evaluate(context, nodeId);
		bool valid = true;
		DateTime date = FormulaConvert.ToDate(context.TextConverter, MissingTimeAction.DefaultStart, value, ref valid);
		date = FormulaConvert.ConstrainDateTime(date, ref valid);
		if (valid)
		{
			Expression expression = unitsExpression;
			if (expression == null || expression.ExpressionType != ExpressionType.ConstantIdentifierExpression)
			{
				expression = new ConstantIdentifierExpression("pjdatedefault");
			}
			if (IsSpecialFormat(expression.Name))
			{
				return EvaluateWeekFormat(context, date, expression.Name);
			}
			string text = FormulaConvert.ToString(context.TextConverter, expression.Evaluate(context, nodeId));
			return date.ToString(text, CultureInfo.CreateSpecificCulture("en-us").DateTimeFormat);
		}
		return null;
	}

	private bool IsSpecialFormat(string stringFormat)
	{
		if (!stringFormat.Equals("pjDate_Www_dd", StringComparison.OrdinalIgnoreCase))
		{
			return stringFormat.Equals("pjDate_Www_dd_yy_hh_mmAM", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", dateExpression, (unitsExpression == null) ? "" : (", " + unitsExpression), ")");
	}

	private string EvaluateWeekFormat(IFieldEvaluator context, DateTime dateToEvaluate, string formatString)
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		int projectFirstDayOfWeek = context.GetProjectFirstDayOfWeek();
		int weekOfYear = currentCulture.Calendar.GetWeekOfYear(dateToEvaluate, CalendarWeekRule.FirstFourDayWeek, (DayOfWeek)projectFirstDayOfWeek);
		int num = (int)(dateToEvaluate.DayOfWeek - projectFirstDayOfWeek + 7) % 7 + 1;
		int year = dateToEvaluate.AddDays(-num + 4).Year;
		if (formatString.Equals("pjDate_Www_dd", StringComparison.OrdinalIgnoreCase))
		{
			return string.Format(CultureInfo.CreateSpecificCulture("en-us"), "W{0}/{1}", new object[2] { weekOfYear, num });
		}
		if (formatString.Equals("pjDate_Www_dd_yy_hh_mmAM", StringComparison.OrdinalIgnoreCase))
		{
			return string.Format(CultureInfo.CreateSpecificCulture("en-us"), "W{0}/{1}/{2:D2} {3}", weekOfYear, num, year % 100, dateToEvaluate.ToShortTimeString());
		}
		return string.Empty;
	}
}
