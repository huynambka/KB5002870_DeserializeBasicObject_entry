using System.Workflow.ComponentModel;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class ErrorHandlerMacroActivity : BaseAccessServicesSequenceActivity
{
	protected override ActivityExecutionStatus OnStart(ActivityExecutionContext executionContext)
	{
		ActivityExecutionStatus result = ActivityExecutionStatus.Closed;
		if (base.__MacroExecutionContext.Stack.Count > 0)
		{
			MacroExecutionContextFrame macroExecutionContextFrame = base.__MacroExecutionContext.Stack.Peek();
			if (macroExecutionContextFrame.OnErrorBehavior == OnErrorBehavior.OnErrorGoTo)
			{
				macroExecutionContextFrame.ReturnVarsReceived.Clear();
				result = ActivityExecutionStatus.Executing;
			}
		}
		MacroExecutionContextFrame item = new MacroExecutionContextFrame(null, base.__MacroExecutionContext.Stack.Peek().Locals.Comparer);
		base.__MacroExecutionContext.MacroError.MarkErrorAsHandled();
		base.__MacroExecutionContext.Stack.Push(item);
		return result;
	}

	protected override void OnStop()
	{
		MacroExecutionContextFrame macroExecutionContextFrame = base.__MacroExecutionContext.Stack.Pop();
		if (base.__MacroExecutionContext.Stack.Count > 0)
		{
			base.__MacroExecutionContext.Stack.Peek().ReturnVarsBlock = macroExecutionContextFrame.ReturnVarsBlock;
		}
	}
}
