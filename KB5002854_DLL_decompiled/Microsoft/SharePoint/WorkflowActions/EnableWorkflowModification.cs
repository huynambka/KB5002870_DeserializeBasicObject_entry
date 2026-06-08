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
[ToolboxBitmap(typeof(EnableWorkflowModification), "Resources.EnableWorkflowModification.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class EnableWorkflowModification : CallExternalMethodActivity
{
	public static DependencyProperty ModificationIdProperty = DependencyProperty.Register("ModificationId", typeof(Guid), typeof(EnableWorkflowModification));

	public static DependencyProperty ContextDataProperty = DependencyProperty.Register("ContextData", typeof(string), typeof(EnableWorkflowModification));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(IWorkflowModificationService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string MethodName => "EnableWorkflowModification";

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

	public EnableWorkflowModification()
	{
		InterfaceType = typeof(IWorkflowModificationService);
		MethodName = "EnableWorkflowModification";
	}

	protected override void OnMethodInvoking(EventArgs e)
	{
		base.ParameterBindings["modificationId"].Value = ModificationId;
		base.ParameterBindings["contextData"].Value = ContextData;
	}
}
