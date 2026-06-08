using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal class ProjDateDiffExpression : Expression
{
	internal Expression date1Expression;

	internal Expression date2Expression;

	internal Expression calendarExpression;

	public override string Name => "ProjDateDiff";

	public ProjDateDiffExpression(Expression date1Expression, Expression date2Expression, Expression calendarExpression)
		: base(ExpressionType.ProjDateDiffExpression)
	{
		this.date1Expression = date1Expression;
		this.date2Expression = date2Expression;
		this.calendarExpression = calendarExpression;
		InitDependentFields(Expression.Merge(this.date1Expression.GetDependentFields(), this.date2Expression.GetDependentFields(), this.calendarExpression.GetDependentFields()));
	}

	public ProjDateDiffExpression(Expression date1Expression, Expression date2Expression)
		: base(ExpressionType.ProjDateDiffExpression)
	{
		this.date1Expression = date1Expression;
		this.date2Expression = date2Expression;
		InitDependentFields(Expression.Merge(this.date1Expression.GetDependentFields(), this.date2Expression.GetDependentFields()));
	}

	public override object Evaluate(IFieldEvaluator context, Guid nodeId)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		bool valid = true;
		DateTime date = FormulaConvert.ToDate(context.TextConverter, MissingTimeAction.DefaultStart, date1Expression.Evaluate(context, nodeId), ref valid);
		date = FormulaConvert.ConstrainDateTime(date, ref valid);
		if (valid)
		{
			DateTime date2 = FormulaConvert.ToDate(context.TextConverter, MissingTimeAction.DefaultFinish, date2Expression.Evaluate(context, nodeId), ref valid);
			date2 = FormulaConvert.ConstrainDateTime(date2, ref valid);
			BasicCalendar val = null;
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
				RelTime val2 = ((!(date <= date2)) ? (-((CalendarFunctionality)val).WorkTimeBetween(date2, date)) : ((CalendarFunctionality)val).WorkTimeBetween(date, date2));
				return ((RelTime)(ref val2)).ToTimeSpan();
			}
		}
		return null;
	}

	public override string ToString()
	{
		return string.Concat(Name, "(", date1Expression, ", ", date2Expression, ", ", calendarExpression, ")");
	}
}
