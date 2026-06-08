using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflowTask", true)]
[ToolboxBitmap(typeof(UpdateTask), "Resources.UpdateTask.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class UpdateTask : CallExternalMethodActivity
{
	public static DependencyProperty TaskIdProperty = DependencyProperty.Register("TaskId", typeof(Guid), typeof(UpdateTask));

	public static DependencyProperty TaskPropertiesProperty = DependencyProperty.Register("TaskProperties", typeof(SPWorkflowTaskProperties), typeof(UpdateTask), new PropertyMetadata(null, DependencyPropertyOptions.Default, GetTaskPropertiesPropertyValueOverride, null));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ITaskService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string MethodName => "UpdateTask";

	[SRDescription("UTDescTaskId")]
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
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			SPWorkflowTaskProperties val = (SPWorkflowTaskProperties)GetValue(TaskPropertiesProperty);
			foreach (DictionaryEntry extendedProperty in value.ExtendedProperties)
			{
				val.ExtendedProperties[extendedProperty.Key] = extendedProperty.Value;
			}
			SetValue(TaskPropertiesProperty, val);
		}
	}

	public UpdateTask()
	{
		InterfaceType = typeof(ITaskService);
		MethodName = "UpdateTask";
	}

	private static object GetTaskPropertiesPropertyValueOverride(DependencyObject obj)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		object obj2 = obj.GetValueBase(TaskPropertiesProperty);
		if (obj2 == null)
		{
			obj2 = (object)new SPWorkflowTaskProperties();
			obj.SetValue(TaskPropertiesProperty, obj2);
		}
		return obj2;
	}

	protected override void OnMethodInvoking(EventArgs e)
	{
		base.ParameterBindings["taskId"].Value = TaskId;
		base.ParameterBindings["properties"].Value = TaskProperties;
	}
}
