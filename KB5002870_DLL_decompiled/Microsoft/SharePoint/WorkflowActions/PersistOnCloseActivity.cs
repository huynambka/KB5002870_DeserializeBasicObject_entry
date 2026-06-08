using System.ComponentModel;
using System.Workflow.ComponentModel;

namespace Microsoft.SharePoint.WorkflowActions;

[ActivityToolboxDisplay("VSTTSharePointWorkflow", true)]
[PersistOnClose]
[ToolboxItem(true)]
public class PersistOnCloseActivity : Activity
{
	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		return ActivityExecutionStatus.Closed;
	}
}
