using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal sealed class SPServiceContextNoHttpScope : IDisposable
{
	private HttpContext m_formerContext;

	private SPServiceContextScope m_scope;

	public SPServiceContextNoHttpScope(SPServiceContext context)
	{
		m_formerContext = HttpContext.Current;
		HttpContext.Current = null;
		m_scope = new SPServiceContextScope(context);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		HttpContext.Current = m_formerContext;
		m_scope.Dispose();
	}
}
