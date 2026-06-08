using System;
using System.Workflow.ComponentModel;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class StopAllMacrosActivity : BaseAccessServicesActionActivity
{
	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		try
		{
			base.__MacroExecutionContext.EnsureNoEditableEntry(StringManager.StringId.DataMacroActionName_StopAllMacros);
			base.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior = NextInstructionBehavior.ExitAllMacros;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1681094243u, ULSCat.msoulscat_ACCSRV14_Data, ex, "StopAllMacros activity failed: {0}", base.Name);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_StopAllMacros, null, -20324, AccessServerMessageId.MacroExecutionException_FailedToStopAllMacros);
		}
		return ActivityExecutionStatus.Closed;
	}
}
