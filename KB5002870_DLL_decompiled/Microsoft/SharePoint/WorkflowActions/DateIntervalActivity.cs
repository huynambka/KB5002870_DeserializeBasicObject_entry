using System;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(DateIntervalActivityValidator))]
public class DateIntervalActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(DateIntervalActivity));

	public static DependencyProperty UnitsProperty = DependencyProperty.Register("Units", typeof(string), typeof(DateIntervalActivity));

	public static DependencyProperty Date1ValueProperty = DependencyProperty.Register("Date1Value", typeof(DateTime), typeof(DateIntervalActivity));

	public static DependencyProperty Date2ValueProperty = DependencyProperty.Register("Date2Value", typeof(DateTime), typeof(DateIntervalActivity));

	public static DependencyProperty TimeVariableProperty = DependencyProperty.Register("TimeVariable", typeof(double), typeof(DateIntervalActivity));

	[ValidationOption(ValidationOption.Optional)]
	public WorkflowContext __Context
	{
		get
		{
			return (WorkflowContext)GetValue(__ContextProperty);
		}
		set
		{
			SetValue(__ContextProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string Units
	{
		get
		{
			return (string)GetValue(UnitsProperty);
		}
		set
		{
			SetValue(UnitsProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public DateTime Date1Value
	{
		get
		{
			return (DateTime)GetValue(Date1ValueProperty);
		}
		set
		{
			SetValue(Date1ValueProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public DateTime Date2Value
	{
		get
		{
			return (DateTime)GetValue(Date2ValueProperty);
		}
		set
		{
			SetValue(Date2ValueProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public double TimeVariable
	{
		get
		{
			return (double)GetValue(TimeVariableProperty);
		}
		set
		{
			SetValue(TimeVariableProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		if (Date1Value == DateTime.MinValue || Date2Value == DateTime.MinValue)
		{
			TimeVariable = 0.0;
		}
		else
		{
			DateTime value = Helper.ConvertDateTimeToUtc(__Context, Date1Value);
			TimeSpan timeSpan = Helper.ConvertDateTimeToUtc(__Context, Date2Value).Subtract(value);
			try
			{
				if (Units == "minutes")
				{
					TimeVariable = Convert.ToDouble(timeSpan.TotalMinutes, __Context.Web.Locale);
				}
				else if (Units == "hours")
				{
					TimeVariable = Convert.ToDouble(timeSpan.TotalHours, __Context.Web.Locale);
				}
				else if (Units == "days")
				{
					TimeVariable = Convert.ToDouble(timeSpan.TotalDays, __Context.Web.Locale);
				}
				else
				{
					TimeVariable = 0.0;
				}
				TimeVariable = Convert.ToDouble(TimeVariable.ToString("####0.00"), __Context.Web.Locale);
			}
			catch (Exception)
			{
				TimeVariable = 0.0;
			}
		}
		return ActivityExecutionStatus.Closed;
	}
}
