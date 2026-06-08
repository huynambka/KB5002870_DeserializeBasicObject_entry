using System.Workflow.ComponentModel;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class ExitForEachRecordActivity : BaseAccessServicesActionActivity
{
	protected override ActivityExecutionStatus Execute(ActivityExecutionContext executionContext)
	{
		MacroExecutionContextFrame macroExecutionContextFrame = base.__MacroExecutionContext.Stack.Peek();
		macroExecutionContextFrame.NextInstructionBehavior = NextInstructionBehavior.ExitLoop;
		return ActivityExecutionStatus.Closed;
	}
}
