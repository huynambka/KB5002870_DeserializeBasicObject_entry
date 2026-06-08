using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(SetTimeFieldActivityValidator))]
[ToolboxItem(false)]
public class SetTimeFieldActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(SetTimeFieldActivity));

	public static DependencyProperty HoursProperty = DependencyProperty.Register("Hours", typeof(string), typeof(SetTimeFieldActivity));

	public static DependencyProperty MinutesProperty = DependencyProperty.Register("Minutes", typeof(string), typeof(SetTimeFieldActivity));

	public static DependencyProperty DateValueProperty = DependencyProperty.Register("DateValue", typeof(DateTime), typeof(SetTimeFieldActivity));

	public static DependencyProperty DateVariableProperty = DependencyProperty.Register("DateVariable", typeof(DateTime), typeof(SetTimeFieldActivity));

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
	public string Hours
	{
		get
		{
			return (string)GetValue(HoursProperty);
		}
		set
		{
			SetValue(HoursProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string Minutes
	{
		get
		{
			return (string)GetValue(MinutesProperty);
		}
		set
		{
			SetValue(MinutesProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public DateTime DateValue
	{
		get
		{
			return (DateTime)GetValue(DateValueProperty);
		}
		set
		{
			SetValue(DateValueProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public DateTime DateVariable
	{
		get
		{
			return (DateTime)GetValue(DateVariableProperty);
		}
		set
		{
			SetValue(DateVariableProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		DateTime minValue = DateTime.MinValue;
		try
		{
			minValue = DateValue;
			if (minValue == DateTime.MinValue)
			{
				minValue = new DateTime(1900, 1, 1);
				DateVariable = DateTime.SpecifyKind(DateVariable, DateTimeKind.Local);
			}
			minValue = Helper.ConvertDateTimeToLocal(__Context, minValue);
			DateVariable = new DateTime(minValue.Year, minValue.Month, minValue.Day, Convert.ToInt32(Hours, __Context.Web.Locale), Convert.ToInt32(Minutes, __Context.Web.Locale), 0);
			DateVariable = DateTime.SpecifyKind(DateVariable, DateTimeKind.Local);
		}
		catch (Exception)
		{
			minValue = new DateTime(1900, 1, 1);
			DateVariable = DateTime.SpecifyKind(minValue, DateTimeKind.Local);
		}
		return ActivityExecutionStatus.Closed;
	}
}
