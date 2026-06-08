using System;
using System.ComponentModel;
using System.Workflow.Activities;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Compiler;
using System.Workflow.ComponentModel.Design;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.WorkflowActions;

[ToolboxItem(typeof(ActivityToolboxItem))]
public sealed class InitializeWorkflow : CallExternalMethodActivity
{
	public static DependencyProperty WorkflowIdProperty = DependencyProperty.Register("WorkflowId", typeof(Guid), typeof(InitializeWorkflow), new PropertyMetadata(Guid.Empty));

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override Type InterfaceType => typeof(ISharePointService);

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string MethodName => "InitializeWorkflow";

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

	public InitializeWorkflow()
	{
		InterfaceType = typeof(ISharePointService);
		MethodName = "InitializeWorkflow";
	}

	protected override void OnMethodInvoking(EventArgs e)
	{
		base.ParameterBindings["workflowId"].Value = WorkflowId;
	}
}
