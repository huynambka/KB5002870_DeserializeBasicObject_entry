using System;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Design;

namespace Microsoft.SharePoint.WorkflowActions;

public class SharePointSequentialWorkflowDesigner : SequentialWorkflowRootDesigner
{
	protected override void Initialize(Activity activity)
	{
		base.Initialize(activity);
		Header.Text = "SharePoint Sequential Workflow";
		HelpText = "Place OnWorkflowActivated activity here.";
		InitToolbox.InitBox(activity);
	}

	protected override bool IsSupportedActivityType(Type activityType)
	{
		return base.IsSupportedActivityType(activityType);
	}
}
