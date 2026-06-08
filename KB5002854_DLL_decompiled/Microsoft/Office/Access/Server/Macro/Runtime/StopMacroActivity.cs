using System;
using System.Workflow.ComponentModel;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class StopMacroActivity : BaseAccessServicesActionActivity
{
	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		try
		{
			base.__MacroExecutionContext.EnsureNoEditableEntry(StringManager.StringId.DataMacroActionName_StopMacro);
			base.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior = NextInstructionBehavior.ExitMacro;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1681094244u, ULSCat.msoulscat_ACCSRV14_Data, ex, "StopMacro activity failed: {0}", base.Name);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_StopMacro, null, -20324, AccessServerMessageId.MacroExecutionException_FailedToStopMacro);
		}
		return ActivityExecutionStatus.Closed;
	}
}
