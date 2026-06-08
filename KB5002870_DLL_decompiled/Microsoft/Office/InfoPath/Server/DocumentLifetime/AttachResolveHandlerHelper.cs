using System;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class AttachResolveHandlerHelper : IDisposable
{
	private WeakReference _solution;

	private bool _handlerAttached;

	private Solution Solution => (Solution)_solution.Target;

	internal AttachResolveHandlerHelper(Solution solution)
	{
		_solution = new WeakReference(solution);
		_handlerAttached = solution.BusinessLogicLoader.AttachAssemblyResolveHandler();
	}

	void IDisposable.Dispose()
	{
		if (Solution != null && _handlerAttached)
		{
			Solution.BusinessLogicLoader.DetachAssemblyResolveHandler();
		}
	}
}
