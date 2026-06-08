using System;
using System.Collections;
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
[ToolboxBitmap(typeof(OnWorkflowItemDeleted), "Resources.OnWorkflowItemDeleted.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
[ToolboxItemFilter("Microsoft.Sharepoint.WorkflowActions.RequiresCurrentItem", ToolboxItemFilterType.Prevent)]
public sealed class OnWorkflowItemDeleted : HandleExternalEventActivity
{
	public static DependencyProperty WorkflowIdProperty = DependencyProperty.Register("WorkflowId", typeof(Guid), typeof(OnWorkflowItemDeleted), new PropertyMetadata(Guid.Empty));

	public static DependencyProperty BeforePropertiesProperty = DependencyProperty.Register("BeforeProperties", typeof(Hashtable), typeof(OnWorkflowItemDeleted));

	public static DependencyProperty AfterPropertiesProperty = DependencyProperty.Register("AfterProperties", typeof(Hashtable), typeof(OnWorkflowItemDeleted));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ISharePointService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string EventName => "OnWorkflowItemDeleted";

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

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[ValidationOption(ValidationOption.Optional)]
	public Hashtable BeforeProperties
	{
		get
		{
			return (Hashtable)GetValue(BeforePropertiesProperty);
		}
		set
		{
			SetValue(BeforePropertiesProperty, value);
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[ValidationOption(ValidationOption.Optional)]
	public Hashtable AfterProperties
	{
		get
		{
			return (Hashtable)GetValue(AfterPropertiesProperty);
		}
		set
		{
			SetValue(AfterPropertiesProperty, value);
		}
	}

	public OnWorkflowItemDeleted()
	{
		InterfaceType = typeof(ISharePointService);
		EventName = "OnWorkflowItemDeleted";
	}

	protected override void OnInvoked(EventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		SPItemEventArgs e2 = (SPItemEventArgs)e;
		WorkflowId = e2.workflowId;
		BeforeProperties = e2.beforeProperties;
		AfterProperties = e2.afterProperties;
	}
}
