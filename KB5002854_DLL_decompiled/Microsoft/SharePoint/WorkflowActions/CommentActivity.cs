using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityValidator(typeof(CommentActivityValidator))]
[ToolboxItem(false)]
public class CommentActivity : Activity
{
	public static DependencyProperty CommentTextProperty = DependencyProperty.Register("CommentText", typeof(string), typeof(CommentActivity));

	[ValidationOption(ValidationOption.Required)]
	public string CommentText
	{
		get
		{
			return (string)GetValue(CommentTextProperty);
		}
		set
		{
			SetValue(CommentTextProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		return ActivityExecutionStatus.Closed;
	}
}
