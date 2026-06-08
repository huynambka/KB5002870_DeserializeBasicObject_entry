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
[ToolboxBitmap(typeof(OnTaskDeleted), "Resources.OnTaskDeleted.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class OnTaskDeleted : HandleExternalEventActivity
{
	public static DependencyProperty TaskIdProperty = DependencyProperty.Register("TaskId", typeof(Guid), typeof(OnTaskDeleted));

	public static DependencyProperty ExecutorProperty = DependencyProperty.Register("Executor", typeof(string), typeof(OnTaskDeleted));

	public static DependencyProperty AfterPropertiesProperty = DependencyProperty.Register("AfterProperties", typeof(SPWorkflowTaskProperties), typeof(OnTaskDeleted));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ITaskService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string EventName => "OnTaskDeleted";

	[SRDescription("OTDDescTaskId")]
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

	[SRDescription("OTDDescExecutor")]
	[ValidationOption(ValidationOption.Required)]
	public string Executor
	{
		get
		{
			return (string)GetValue(ExecutorProperty);
		}
		set
		{
			SetValue(ExecutorProperty, value);
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[ValidationOption(ValidationOption.Optional)]
	public SPWorkflowTaskProperties AfterProperties
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPWorkflowTaskProperties)GetValue(AfterPropertiesProperty);
		}
		set
		{
			SetValue(AfterPropertiesProperty, value);
		}
	}

	public OnTaskDeleted()
	{
		InterfaceType = typeof(ITaskService);
		EventName = "OnTaskDeleted";
	}

	protected override void OnInvoked(EventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		SPTaskServiceEventArgs e2 = (SPTaskServiceEventArgs)e;
		TaskId = e2.taskId;
		Executor = e2.executor;
		AfterProperties = e2.afterProperties;
	}
}
