using System;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflow", true)]
[ToolboxBitmap(typeof(OnWorkflowActivated), "Resources.OnWorkflowActivated.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class OnWorkflowActivated : HandleExternalEventActivity
{
	public static DependencyProperty WorkflowIdProperty = DependencyProperty.Register("WorkflowId", typeof(Guid), typeof(OnWorkflowActivated), new PropertyMetadata(Guid.Empty));

	public static DependencyProperty WorkflowPropertiesProperty = DependencyProperty.Register("WorkflowProperties", typeof(SPWorkflowActivationProperties), typeof(OnWorkflowActivated));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ISharePointService);

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[ValidationOption(ValidationOption.Optional)]
	public Guid WorkflowId
	{
		get
		{
			Guid guid = (Guid)GetValue(WorkflowIdProperty);
			if (Guid.Empty == guid)
			{
				try
				{
					guid = WorkflowEnvironment.WorkflowInstanceId;
				}
				catch
				{
				}
			}
			return guid;
		}
		set
		{
			SetValue(WorkflowIdProperty, value);
		}
	}

	[SRDescription("OWADescWorkflowProperties")]
	[ValidationOption(ValidationOption.Required)]
	public SPWorkflowActivationProperties WorkflowProperties
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			return (SPWorkflowActivationProperties)GetValue(WorkflowPropertiesProperty);
		}
		set
		{
			SetValue(WorkflowPropertiesProperty, value);
		}
	}

	public OnWorkflowActivated()
	{
		InterfaceType = typeof(ISharePointService);
		EventName = "OnWorkflowActivated";
	}

	protected override void OnInvoked(EventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		WorkflowId = ((SPActivationEventArgs)e).workflowId;
		WorkflowProperties = ((SPActivationEventArgs)e).properties;
	}
}
