using System;
using System.Security.Principal;
using System.Threading;

namespace Microsoft.Office.Access.Server.BackgroundTasks;

internal sealed class AutoPrincipalSwitcher : MandatoryUsingObject, IDisposable
{
	private IPrincipal m_savedPrincipal;

	internal AutoPrincipalSwitcher(IPrincipal newPrincipal)
	{
		m_savedPrincipal = Thread.CurrentPrincipal;
		Thread.CurrentPrincipal = newPrincipal;
	}

	void IDisposable.Dispose()
	{
		GC.SuppressFinalize(this);
		Thread.CurrentPrincipal = m_savedPrincipal;
	}
}
