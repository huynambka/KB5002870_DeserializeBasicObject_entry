using System;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(ExtractSubstringFromEndActivityValidator))]
public class ExtractSubstringFromEndActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(ExtractSubstringFromEndActivity));

	public static DependencyProperty LengthProperty = DependencyProperty.Register("Length", typeof(double), typeof(ExtractSubstringFromEndActivity));

	public static DependencyProperty StringValProperty = DependencyProperty.Register("StringVal", typeof(string), typeof(ExtractSubstringFromEndActivity));

	public static DependencyProperty SubstringVariableProperty = DependencyProperty.Register("SubstringVariable", typeof(string), typeof(ExtractSubstringFromEndActivity));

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
				SubstringVariable = StringVal.Substring(Convert.ToInt32((double)StringVal.Length - Length, __Context.Web.Locale));
			}
			catch (Exception)
			{
				SubstringVariable = string.Empty;
			}
		}
		return ActivityExecutionStatus.Closed;
	}
}
