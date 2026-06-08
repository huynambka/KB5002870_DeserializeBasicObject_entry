using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(AddTimeToDateActivityValidator))]
[ToolboxItem(false)]
public class AddTimeToDateActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(AddTimeToDateActivity));

	public static DependencyProperty AddValueProperty = DependencyProperty.Register("AddValue", typeof(double), typeof(AddTimeToDateActivity));

	public static DependencyProperty UnitsProperty = DependencyProperty.Register("Units", typeof(string), typeof(AddTimeToDateActivity));

	public static DependencyProperty DateValueProperty = DependencyProperty.Register("DateValue", typeof(DateTime), typeof(AddTimeToDateActivity));

	public static DependencyProperty DateVariableProperty = DependencyProperty.Register("DateVariable", typeof(DateTime), typeof(AddTimeToDateActivity));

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
	public double AddValue
	{
		get
		{
			return (double)GetValue(AddValueProperty);
		}
		set
		{
			SetValue(AddValueProperty, value);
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
		try
		{
			if (DateValue == DateTime.MinValue)
			{
				DateVariable = Helper.MinimumSharePointDate();
				DateVariable = DateTime.SpecifyKind(DateVariable, DateTimeKind.Local);
			}
			else
			{
				DateTime dateVariable = Helper.ConvertDateTimeToUtc(__Context, DateValue);
				int num = Convert.ToInt32(AddValue, __Context.Web.Locale);
				if (Units == "minutes")
				{
					DateVariable = dateVariable.AddMinutes(num);
				}
				else if (Units == "hours")
				{
					DateVariable = dateVariable.AddHours(num);
				}
				else if (Units == "days")
				{
					DateVariable = dateVariable.AddDays(num);
				}
				else if (Units == "months")
				{
					DateVariable = dateVariable.AddMonths(num);
				}
				else if (Units == "years")
				{
					DateVariable = dateVariable.AddYears(num);
				}
				else
				{
					DateVariable = dateVariable;
				}
			}
			if (DateVariable < Helper.MinimumSharePointDate())
			{
				DateVariable = Helper.MinimumSharePointDate();
				DateVariable = DateTime.SpecifyKind(DateVariable, DateTimeKind.Local);
			}
		}
		catch (Exception)
		{
			DateVariable = Helper.MinimumSharePointDate();
			DateVariable = DateTime.SpecifyKind(DateVariable, DateTimeKind.Local);
		}
		return ActivityExecutionStatus.Closed;
	}
}
