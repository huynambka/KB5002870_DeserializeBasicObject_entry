using System;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflow", true)]
[ToolboxBitmap(typeof(SetState), "Resources.SetState.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class SetCustomWorkflowStatus : Activity
{
	public static DependencyProperty WorkflowStatusProperty = DependencyProperty.Register("WorkflowStatus", typeof(int), typeof(SetCustomWorkflowStatus));

	[SRDescription("SSDescState")]
	[ValidationOption(ValidationOption.Required)]
	public int WorkflowStatus
	{
		get
		{
			return (int)GetValue(WorkflowStatusProperty);
		}
		set
		{
			SetValue(WorkflowStatusProperty, value);
		}
	}

	protected override ActivityExecutionStatus Execute(ActivityExecutionContext context)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		ISharePointService val = (ISharePointService)context.GetService(typeof(ISharePointService));
		if (val == null)
		{
			throw new InvalidOperationException();
		}
		val.SetState(base.WorkflowInstanceId, 0, WorkflowStatus + 15);
		return ActivityExecutionStatus.Closed;
	}
}
