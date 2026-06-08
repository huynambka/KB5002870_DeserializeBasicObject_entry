using System;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflowTask", true)]
[ToolboxBitmap(typeof(RollbackTask), "Resources.RollbackTask.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class RollbackTask : CallExternalMethodActivity
{
	public static DependencyProperty TaskIdProperty = DependencyProperty.Register("TaskId", typeof(Guid), typeof(RollbackTask));

	public static DependencyProperty ReasonProperty = DependencyProperty.Register("Reason", typeof(string), typeof(RollbackTask));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ITaskService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string MethodName => "RollbackTask";

	[SRDescription("RTDescTaskId")]
	[ValidationOption(ValidationOption.Required)]
	public Guid TaskId
	{
		get
		{
			return (Guid)GetValue(TaskIdProperty);
		}
		set
		{
			SetValue(TaskIdProperty, value);
		}
	}

	[SRDescription("RTDescReason")]
	[ValidationOption(ValidationOption.Optional)]
	public string Reason
	{
		get
		{
			return (string)GetValue(ReasonProperty);
		}
		set
		{
			SetValue(ReasonProperty, value);
		}
	}

	public RollbackTask()
	{
		InterfaceType = typeof(ITaskService);
		MethodName = "RollbackTask";
	}

	protected override void OnMethodInvoking(EventArgs e)
	{
		base.ParameterBindings["taskId"].Value = TaskId;
		base.ParameterBindings["reason"].Value = Reason;
	}
}
