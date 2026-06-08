using System;
using System.ComponentModel;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;

namespace Microsoft.SharePoint.WorkflowActions;

[ToolboxItem(false)]
public class CurrentDateActivity : Activity
{
	public static DependencyProperty CurrentDateProperty = DependencyProperty.Register("CurrentDate", typeof(DateTime), typeof(CurrentDateActivity));

	[ValidationOption(ValidationOption.Required)]
	public DateTime CurrentDate
	{
		get
		{
			return (DateTime)GetValue(CurrentDateProperty);
		}
		set
		{
			SetValue(CurrentDateProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext provider)
	{
		CurrentDate = Helper.CurrentDate();
		return ActivityExecutionStatus.Closed;
	}
}
