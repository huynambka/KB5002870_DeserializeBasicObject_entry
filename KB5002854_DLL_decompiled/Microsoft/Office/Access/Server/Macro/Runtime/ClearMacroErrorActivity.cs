using System.Workflow.ComponentModel;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class ClearMacroErrorActivity : BaseAccessServicesActionActivity
{
	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		base.__MacroExecutionContext.MacroError.ClearError();
		return ActivityExecutionStatus.Closed;
	}
}
