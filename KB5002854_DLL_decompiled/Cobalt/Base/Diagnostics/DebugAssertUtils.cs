using System.Diagnostics;

namespace Cobalt.Base.Diagnostics;

public class DebugAssertUtils : TraceListener
{
	public static void TurnAssertsToExceptions()
	{
		if (!Debugger.IsAttached)
		{
			Debug.Listeners.Clear();
		}
		Debug.Listeners.Add(new DebugAssertUtils());
	}

	public override void Fail(string msg, string detailedMsg)
	{
		throw new DebugAssertException($"{msg}. {detailedMsg}");
	}

	public override void Write(string msg)
	{
	}

	public override void WriteLine(string msg)
	{
	}
}
