using System;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(ExtractSubstringFromStartActivityValidator))]
public class ExtractSubstringFromStartActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(ExtractSubstringFromStartActivity));

	public static DependencyProperty LengthProperty = DependencyProperty.Register("Length", typeof(double), typeof(ExtractSubstringFromStartActivity));

	public static DependencyProperty StringValProperty = DependencyProperty.Register("StringVal", typeof(string), typeof(ExtractSubstringFromStartActivity));

	public static DependencyProperty SubstringVariableProperty = DependencyProperty.Register("SubstringVariable", typeof(string), typeof(ExtractSubstringFromStartActivity));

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
	public double Length
	{
		get
		{
			return (double)GetValue(LengthProperty);
		}
		set
		{
			SetValue(LengthProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string StringVal
	{
		get
		{
			return (string)GetValue(StringValProperty);
		}
		set
		{
			SetValue(StringValProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string SubstringVariable
	{
		get
		{
			return (string)GetValue(SubstringVariableProperty);
		}
		set
		{
			SetValue(SubstringVariableProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		if (StringVal == null || Length > (double)StringVal.Length || Length <= 0.0)
		{
			SubstringVariable = string.Empty;
		}
		else
		{
			try
			{
				SubstringVariable = StringVal.Substring(0, Convert.ToInt32(Length, __Context.Web.Locale));
			}
			catch (Exception)
			{
				SubstringVariable = string.Empty;
			}
		}
		return ActivityExecutionStatus.Closed;
	}
}
