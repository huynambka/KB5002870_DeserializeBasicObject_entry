using System;
using System.ComponentModel;
using System.Drawing;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflow", true)]
[ToolboxBitmap(typeof(OnWorkflowModified), "Resources.OnWorkflowModified.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class OnWorkflowModified : HandleExternalEventActivity
{
	public static DependencyProperty ModificationIdProperty = DependencyProperty.Register("ModificationId", typeof(Guid), typeof(OnWorkflowModified));

	public static DependencyProperty UserProperty = DependencyProperty.Register("User", typeof(string), typeof(OnWorkflowModified));

	public static DependencyProperty ContextDataProperty = DependencyProperty.Register("ContextData", typeof(string), typeof(OnWorkflowModified));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(IWorkflowModificationService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string EventName => "OnWorkflowModified";

	[SRDescription("EMDescModificationId")]
	[ValidationOption(ValidationOption.Required)]
	public Guid ModificationId
	{
		get
		{
			return (Guid)GetValue(ModificationIdProperty);
		}
		set
		{
			SetValue(ModificationIdProperty, value);
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[SRDescription("OWMDescUser")]
	[ValidationOption(ValidationOption.Optional)]
	public string User
	{
		get
		{
			return (string)GetValue(UserProperty);
		}
		set
		{
			SetValue(UserProperty, value);
		}
	}

	[SRDescription("OWMDescContextData")]
	[ValidationOption(ValidationOption.Required)]
	public string ContextData
	{
		get
		{
			return (string)GetValue(ContextDataProperty);
		}
		set
		{
			SetValue(ContextDataProperty, value);
		}
	}

	public OnWorkflowModified()
	{
		InterfaceType = typeof(IWorkflowModificationService);
		EventName = "OnWorkflowModified";
	}

	protected override void OnInvoked(EventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		SPModificationEventArgs e2 = (SPModificationEventArgs)e;
		ModificationId = e2.modificationId;
		User = e2.user;
		ContextData = e2.data;
	}
}
