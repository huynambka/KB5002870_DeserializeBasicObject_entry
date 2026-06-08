using System;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(ExtractSubstringFromIndexLengthActivityValidator))]
public class ExtractSubstringFromIndexLengthActivity : Activity
{
	public static DependencyProperty __ContextProperty = DependencyProperty.Register("__Context", typeof(WorkflowContext), typeof(ExtractSubstringFromIndexLengthActivity));

	public static DependencyProperty StringValProperty = DependencyProperty.Register("StringVal", typeof(string), typeof(ExtractSubstringFromIndexLengthActivity));

	public static DependencyProperty IndexProperty = DependencyProperty.Register("Index", typeof(double), typeof(ExtractSubstringFromIndexLengthActivity));

	public static DependencyProperty LengthProperty = DependencyProperty.Register("Length", typeof(double), typeof(ExtractSubstringFromIndexLengthActivity));

	public static DependencyProperty SubstringVariableProperty = DependencyProperty.Register("SubstringVariable", typeof(string), typeof(ExtractSubstringFromIndexLengthActivity));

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
		if (StringVal == null || Index <= 0.0 || Length <= 0.0)
		{
			SubstringVariable = string.Empty;
		}
		else
		{
			int num = Convert.ToInt32(Index, __Context.Web.Locale);
			int num2 = Convert.ToInt32(Length, __Context.Web.Locale);
			if (num - 1 + num2 > StringVal.Length)
			{
				SubstringVariable = string.Empty;
			}
			try
			{
				SubstringVariable = StringVal.Substring(num - 1, num2);
			}
			catch (Exception)
			{
				SubstringVariable = string.Empty;
			}
		}
		return ActivityExecutionStatus.Closed;
	}
}
