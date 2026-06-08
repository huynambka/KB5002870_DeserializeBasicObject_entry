using System;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(ExtractSubstringFromIndexActivityValidator))]
public class ExtractSubstringFromIndexActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(ExtractSubstringFromIndexActivity));

	public static DependencyProperty StringValProperty = DependencyProperty.Register("StringVal", typeof(string), typeof(ExtractSubstringFromIndexActivity));

	public static DependencyProperty IndexProperty = DependencyProperty.Register("Index", typeof(double), typeof(ExtractSubstringFromIndexActivity));

	public static DependencyProperty SubstringVariableProperty = DependencyProperty.Register("SubstringVariable", typeof(string), typeof(ExtractSubstringFromIndexActivity));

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
	public double Index
	{
		get
		{
			return (double)GetValue(IndexProperty);
		}
		set
		{
			SetValue(IndexProperty, value);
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
		if (StringVal == null || Index > (double)StringVal.Length || Index <= 0.0)
		{
			SubstringVariable = string.Empty;
		}
		else
		{
			try
			{
				SubstringVariable = StringVal.Substring(Convert.ToInt32(Index, __Context.Web.Locale) - 1);
			}
			catch (Exception)
			{
				SubstringVariable = string.Empty;
			}
		}
		return ActivityExecutionStatus.Closed;
	}
}
