using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(DynamicStringActivityValidator))]
public class DynamicStringActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(DynamicStringActivity));

	public static DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(string), typeof(DynamicStringActivity));

	public static DependencyProperty ReturnValueProperty = DependencyProperty.Register("ReturnValue", typeof(string), typeof(DynamicStringActivity));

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
	public string Value
	{
		get
		{
			return (string)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[ValidationOption(ValidationOption.Required)]
	public string ReturnValue
	{
		get
		{
			return (string)GetValue(ReturnValueProperty);
		}
		set
		{
			SetValue(ReturnValueProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		if (string.IsNullOrEmpty(Value))
		{
			ReturnValue = string.Empty;
		}
		else
		{
			try
			{
				ReturnValue = Helper.DynamicString(__Context, this, Value);
			}
			catch (Exception)
			{
				ReturnValue = string.Empty;
			}
		}
		return ActivityExecutionStatus.Closed;
	}
}
