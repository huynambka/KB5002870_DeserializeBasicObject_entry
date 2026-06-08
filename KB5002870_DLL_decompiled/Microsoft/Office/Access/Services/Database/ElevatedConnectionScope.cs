using System;
using Microsoft.Office.Server.Security;

namespace Microsoft.Office.Access.Services.Database;

internal abstract class ElevatedConnectionScope : IDisposable
{
	private SecurityContext m_securityContext;

	public ElevatedConnectionScope(bool revertSecurityContext)
	{
		if (revertSecurityContext)
		{
			m_securityContext = SecurityContext.RevertToSelf();
		}
	}

	public virtual void Dispose()
	{
		RestoreSecurityContext();
	}

	public void RestoreSecurityContext()
	{
		if (m_securityContext != null)
		{
			m_securityContext.Dispose();
		}
		m_securityContext = null;
	}

	public virtual void ClearConnectionPool()
	{
	}
}
