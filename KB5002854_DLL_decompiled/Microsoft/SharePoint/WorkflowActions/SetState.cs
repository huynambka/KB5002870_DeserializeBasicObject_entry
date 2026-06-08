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
[ToolboxBitmap(typeof(SetState), "Resources.SetState.bmp")]
[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class SetState : CallExternalMethodActivity
{
	public static DependencyProperty WorkflowIdProperty = DependencyProperty.Register("WorkflowId", typeof(Guid), typeof(SetState), new PropertyMetadata(Guid.Empty));

	public static DependencyProperty IndexProperty = DependencyProperty.Register("Index", typeof(int), typeof(SetState), new PropertyMetadata((DependencyPropertyOptions)0));

	public static DependencyProperty StateProperty = DependencyProperty.Register("State", typeof(int), typeof(SetState));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ISharePointService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string MethodName => "SetState";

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

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[ValidationOption(ValidationOption.Optional)]
	public int Index
	{
		get
		{
			return (int)GetValue(IndexProperty);
		}
		set
		{
			SetValue(IndexProperty, value);
		}
	}

	[SRDescription("SSDescState")]
	[ValidationOption(ValidationOption.Required)]
	public int State
	{
		get
		{
			return (int)GetValue(StateProperty);
		}
		set
		{
			SetValue(StateProperty, value);
		}
	}

	public SetState()
	{
		InterfaceType = typeof(ISharePointService);
		MethodName = "SetState";
	}

	protected override void OnMethodInvoking(EventArgs e)
	{
		base.ParameterBindings["workflowId"].Value = WorkflowId;
		base.ParameterBindings["index"].Value = Index;
		base.ParameterBindings["state"].Value = State;
	}
}
