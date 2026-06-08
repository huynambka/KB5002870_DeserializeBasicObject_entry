using System.Security.Principal;
using System.Threading;

namespace Microsoft.Office.Access.Services.BackgroundTasks;

internal sealed class AutoPrincipalSwitcher : MandatoryUsingObject
{
	private IPrincipal m_savedPrincipal;

	internal AutoPrincipalSwitcher(IPrincipal newPrincipal)
	{
		m_savedPrincipal = Thread.CurrentPrincipal;
		Thread.CurrentPrincipal = newPrincipal;
	}

	public override void Dispose()
	{
		base.Dispose();
		Thread.CurrentPrincipal = m_savedPrincipal;
	}
}
