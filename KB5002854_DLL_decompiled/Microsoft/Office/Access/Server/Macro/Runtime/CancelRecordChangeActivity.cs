using System;
using System.Workflow.ComponentModel;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class CancelRecordChangeActivity : BaseAccessServicesActionActivity
{
	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		try
		{
			ItemStack itemStack = base.__MacroExecutionContext.ItemStack;
			DataItemStackEntry dataItemStackEntry = itemStack.TryGetUnlockedItem();
			if (dataItemStackEntry == null)
			{
				throw MacroExecutionException.CreateMacroExecutionException(-8419, AccessServerMessageId.MacroExecutionException_OperationMustBeInEditRecordBlock, StringManager.StringId.DataMacroActionName_CancelRecordChange);
			}
			dataItemStackEntry.UndoItem();
			base.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior = NextInstructionBehavior.CancelRecordChange;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684484470u, ULSCat.msoulscat_ACCSRV14_Data, ex, "CancelRecordChange {0} failed.", base.Name);
			MacroExecutionContext.HandleActivityException(base.__MacroExecutionContext, ex, StringManager.StringId.DataMacroActionName_CancelRecordChange, null, -20324, AccessServerMessageId.MacroExecutionException_FailedToCancelRecordChange);
		}
		return ActivityExecutionStatus.Closed;
	}
}
