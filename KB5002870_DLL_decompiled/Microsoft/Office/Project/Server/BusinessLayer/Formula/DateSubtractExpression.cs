using System;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class DateSubtractExpression : Expression
{
	internal Expression dateExpression;

	internal Expression durationExpression;

	internal Expression calendarExpression;

	public override string Name => "ProjDateSub";

	public DateSubtractExpression(Expression dateExpression, Expression durationExpression)
		: this(dateExpression, durationExpression, null)
	{
	}

	public DateSubtractExpression(Expression dateExpression, Expression durationExpression, Expression calendarExpression)
		: base(ExpressionType.DateSubtractExpression)
	{
		this.dateExpression = dateExpression;
		this.durationExpression = durationExpression;
		this.calendarExpression = calendarExpression;
		if (calendarExpression != null)
		{
			InitDependentFields(Expression.Merge(this.dateExpression.GetDependentFields(), this.durationExpression.GetDependentFields(), this.calendarExpression.GetDependentFields()));
		}
		else
		{
			InitDependentFields(Expression.Merge(this.dateExpression.GetDependentFields(), this.durationExpression.GetDependentFields()));
		}
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		bool valid = true;
		DateTime date = FormulaConvert.ToDate(context.TextConverter, dateExpression.Evaluate(context, nodeId), ref valid);
		date = FormulaConvert.ConstrainDateTime(date, ref valid);
		if (valid)
		{
			TimeSpan timeSpan = FormulaConvert.ToDuration(context.TextConverter, durationExpression.Evaluate(context, nodeId), alignToProjectResolution: false, ref valid);
			if (valid)
			{
				BasicCalendar val;
				if (calendarExpression != null)
				{
					object obj = calendarExpression.Evaluate(context, nodeId);
					string name = FormulaConvert.ToString(context.TextConverter, obj);
					val = context.GetCalendar(name);
				}
				else
				{
					val = context.GetBasicStandardCalendar();
				}
				if (valid && val != null)
				{
					DateTime dateStart = ((CalendarFunctionality)val).GetDateStart(date, new RelTime(timeSpan));
					return (dateStart > FormulaConvert.MaxFormulaResultDate) ? FormulaConvert.MaxFormulaResultDate : dateStart;
				}
			}
		}
		return null;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", dateExpression, ", ", durationExpression, ", ", calendarExpression, ")");
	}
}
