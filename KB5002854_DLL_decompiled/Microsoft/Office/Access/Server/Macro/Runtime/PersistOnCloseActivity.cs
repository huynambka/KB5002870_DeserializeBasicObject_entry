using System.Workflow.ComponentModel;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[PersistOnClose]
public class PersistOnCloseActivity : BaseAccessServicesActionActivity
{
	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		ULS.SendTraceTag(1718105959u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "PersistOnCloseActivity.Execute: Saving workflow state for macro '{0}'.", base.__MacroExecutionContext.MacroInstanceId);
		base.__MacroExecutionContext.ListItemsChanged = false;
		return ActivityExecutionStatus.Closed;
	}
}
