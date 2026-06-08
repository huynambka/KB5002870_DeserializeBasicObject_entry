using System;

namespace Microsoft.Spatial;

internal class ActionOnDispose : IDisposable
{
	private Action action;

	public ActionOnDispose(Action action)
	{
		Util.CheckArgumentNull(action, "action");
		this.action = action;
	}

	public void Dispose()
	{
		if (action != null)
		{
			action();
			action = null;
		}
	}
}
