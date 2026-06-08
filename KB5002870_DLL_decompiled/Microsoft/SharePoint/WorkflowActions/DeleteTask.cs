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
[ToolboxBitmap(typeof(DeleteTask), "Resources.DeleteTask.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class DeleteTask : CallExternalMethodActivity
{
	public static DependencyProperty TaskIdProperty = DependencyProperty.Register("TaskId", typeof(Guid), typeof(DeleteTask));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ITaskService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string MethodName => "DeleteTask";

	[SRDescription("DTDescTaskId")]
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

	public DeleteTask()
	{
		InterfaceType = typeof(ITaskService);
		MethodName = "DeleteTask";
	}

	protected override void OnMethodInvoking(EventArgs e)
	{
		base.ParameterBindings["taskId"].Value = TaskId;
	}
}
