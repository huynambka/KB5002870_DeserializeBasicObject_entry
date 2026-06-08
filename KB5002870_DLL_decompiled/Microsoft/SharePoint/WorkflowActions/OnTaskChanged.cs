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
[ToolboxBitmap(typeof(OnTaskChanged), "Resources.OnTaskChanged.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class OnTaskChanged : HandleExternalEventActivity
{
	public static DependencyProperty TaskIdProperty = DependencyProperty.Register("TaskId", typeof(Guid), typeof(OnTaskChanged));

	public static DependencyProperty ExecutorProperty = DependencyProperty.Register("Executor", typeof(string), typeof(OnTaskChanged));

	public static DependencyProperty BeforePropertiesProperty = DependencyProperty.Register("BeforeProperties", typeof(SPWorkflowTaskProperties), typeof(OnTaskChanged));

	public static DependencyProperty AfterPropertiesProperty = DependencyProperty.Register("AfterProperties", typeof(SPWorkflowTaskProperties), typeof(OnTaskChanged));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ITaskService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string EventName => "OnTaskChanged";

	[SRDescription("OTHDescTaskId")]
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

	[SRDescription("OTHDescExecutor")]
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

	[SRDescription("OTHDescBeforeProps")]
	[ValidationOption(ValidationOption.Required)]
	public SPWorkflowTaskProperties BeforeProperties
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPWorkflowTaskProperties)GetValue(BeforePropertiesProperty);
		}
		set
		{
			SetValue(BeforePropertiesProperty, value);
		}
	}

	[SRDescription("OTHDescAfterProps")]
	[ValidationOption(ValidationOption.Required)]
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

	public OnTaskChanged()
	{
		InterfaceType = typeof(ITaskService);
		EventName = "OnTaskChanged";
	}

	protected override void OnInvoked(EventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		SPTaskServiceEventArgs e2 = (SPTaskServiceEventArgs)e;
		TaskId = e2.taskId;
		Executor = e2.executor;
		BeforeProperties = e2.beforeProperties;
		AfterProperties = e2.afterProperties;
	}
}
