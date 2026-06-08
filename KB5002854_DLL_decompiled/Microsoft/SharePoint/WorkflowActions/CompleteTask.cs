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
[ToolboxBitmap(typeof(CompleteTask), "Resources.CompleteTask.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class CompleteTask : CallExternalMethodActivity
{
	public static DependencyProperty TaskIdProperty = DependencyProperty.Register("TaskId", typeof(Guid), typeof(CompleteTask));

	public static DependencyProperty TaskOutcomeProperty = DependencyProperty.Register("TaskOutcome", typeof(string), typeof(CompleteTask));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ITaskService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string MethodName => "CompleteTask";

	[SRDescription("CTDescTaskId")]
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

	[SRDescription("CTDescOutcome")]
	[ValidationOption(ValidationOption.Required)]
	public string TaskOutcome
	{
		get
		{
			return (string)GetValue(TaskOutcomeProperty);
		}
		set
		{
			SetValue(TaskOutcomeProperty, value);
		}
	}

	public CompleteTask()
	{
		InterfaceType = typeof(ITaskService);
		MethodName = "CompleteTask";
	}

	protected override void OnMethodInvoking(EventArgs e)
	{
		base.ParameterBindings["taskId"].Value = TaskId;
		base.ParameterBindings["taskOutcome"].Value = TaskOutcome;
	}
}
