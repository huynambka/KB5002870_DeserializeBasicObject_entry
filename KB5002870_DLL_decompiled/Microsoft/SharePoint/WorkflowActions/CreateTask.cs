using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflowTask", true)]
[ToolboxBitmap(typeof(CreateTask), "Resources.CreateTask.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class CreateTask : CallExternalMethodActivity
{
	public static DependencyProperty TaskIdProperty = DependencyProperty.Register("TaskId", typeof(Guid), typeof(CreateTask));

	public static DependencyProperty TaskPropertiesProperty = DependencyProperty.Register("TaskProperties", typeof(SPWorkflowTaskProperties), typeof(CreateTask), new PropertyMetadata((Attribute[])null));

	public static DependencyProperty SpecialPermissionsProperty = DependencyProperty.Register("SpecialPermissions", typeof(HybridDictionary), typeof(CreateTask));

	public static DependencyProperty ListItemIdProperty = DependencyProperty.Register("ListItemId", typeof(int), typeof(CreateTask), new PropertyMetadata(-1));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ITaskService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string MethodName => "CreateTask";

	[SRDescription("MTDescTaskId")]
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

	[SRDescription("MTDescTaskProperties")]
	[ValidationOption(ValidationOption.Required)]
	public SPWorkflowTaskProperties TaskProperties
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPWorkflowTaskProperties)GetValue(TaskPropertiesProperty);
		}
		set
		{
			SetValue(TaskPropertiesProperty, value);
		}
	}

	[SRDescription("MTDescSpecialPermissions")]
	[ValidationOption(ValidationOption.Optional)]
	public HybridDictionary SpecialPermissions
	{
		get
		{
			return (HybridDictionary)GetValue(SpecialPermissionsProperty);
		}
		set
		{
			SetValue(SpecialPermissionsProperty, value);
		}
	}

	[SRDescription("MTDescListItemId")]
	[ValidationOption(ValidationOption.Optional)]
	public int ListItemId
	{
		get
		{
			return (int)GetValue(ListItemIdProperty);
		}
		set
		{
			SetValue(ListItemIdProperty, value);
		}
	}

	public CreateTask()
	{
		InterfaceType = typeof(ITaskService);
		MethodName = "CreateTask";
	}

	protected override void OnMethodInvoking(EventArgs e)
	{
		base.ParameterBindings["taskId"].Value = TaskId;
		base.ParameterBindings["properties"].Value = TaskProperties;
		base.ParameterBindings["specialPermissions"].Value = SpecialPermissions;
	}

	protected override void OnMethodInvoked(EventArgs e)
	{
		ListItemId = (int)base.ParameterBindings["(ReturnValue)"].Value;
	}
}
