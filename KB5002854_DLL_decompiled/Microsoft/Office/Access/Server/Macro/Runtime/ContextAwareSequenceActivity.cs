using System.Workflow.ComponentModel;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

public class ContextAwareSequenceActivity : BaseAccessServicesSequenceActivity
{
	private bool m_disposed;

	protected override ActivityExecutionStatus OnStart(ActivityExecutionContext executionContext)
	{
		if (base.__MacroExecutionContext.MacroError.IsUnhandledError || base.__MacroExecutionContext.Stack.Peek().NextInstructionBehavior != NextInstructionBehavior.NextStatement)
		{
			return ActivityExecutionStatus.Closed;
		}
		return ActivityExecutionStatus.Executing;
	}

	protected override void OnStop()
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (!m_disposed)
		{
			m_disposed = true;
		}
		base.Dispose(disposing);
	}
}
