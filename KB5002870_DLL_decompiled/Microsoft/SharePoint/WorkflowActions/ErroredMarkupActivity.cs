using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(ErroredMarkupActivityValidator))]
[ToolboxItem(false)]
public class ErroredMarkupActivity : Activity
{
	public static DependencyProperty ErroredMarkupProperty = DependencyProperty.Register("ErroredMarkup", typeof(string), typeof(ErroredMarkupActivity));

	public static DependencyProperty ErrorMessageProperty = DependencyProperty.Register("ErrorMessage", typeof(string), typeof(ErroredMarkupActivity));

	[ValidationOption(ValidationOption.Required)]
	public string ErroredMarkup
	{
		get
		{
			return (string)GetValue(ErroredMarkupProperty);
		}
		set
		{
			SetValue(ErroredMarkupProperty, value);
		}
	}

	[ValidationOption(ValidationOption.Required)]
	public string ErrorMessage
	{
		get
		{
			return (string)GetValue(ErrorMessageProperty);
		}
		set
		{
			SetValue(ErrorMessageProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		return ActivityExecutionStatus.Closed;
	}
}
