using System.ComponentModel;
using System.ComponentModel.Design;
using System.Workflow.Activities;
using System.Workflow.ComponentModel.Design;

namespace Microsoft.SharePoint.WorkflowActions;

[Designer(typeof(SharePointSequentialWorkflowDesigner), typeof(IRootDesigner))]
[ToolboxItem(typeof(ActivityToolboxItem))]
public class SharePointSequentialWorkflowActivity : SequentialWorkflowActivity
{
	public SharePointSequentialWorkflowActivity()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		base.CanModifyActivities = true;
		base.Name = "SharePointSequentialWorkflowActivity";
		base.CanModifyActivities = false;
	}
}
