using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SPADOperationsScope : IDisposable
{
	[ThreadStatic]
	private static SPADOperationsScope s_CurrentScope;

	private SPADOperationsScope m_Parent;

	private bool m_IncludeUnlicencedUsers;

	public static SPADOperationsScope Current => s_CurrentScope;

	public bool IncludeUnlicencedUsers => m_IncludeUnlicencedUsers;

	public SPADOperationsScope()
	{
		Push();
	}

	public SPADOperationsScope(bool includeUnlicencedUsers)
	{
		m_IncludeUnlicencedUsers = includeUnlicencedUsers;
		Push();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		Pop();
	}

	private void Push()
	{
		m_Parent = s_CurrentScope;
		s_CurrentScope = this;
	}

	private void Pop()
	{
		if (this != s_CurrentScope)
		{
			ULS.SendTraceTag(2623239u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "This SPADOperationsScope is being disposed out of order.");
			throw new InvalidOperationException();
		}
		s_CurrentScope = m_Parent;
	}
}
