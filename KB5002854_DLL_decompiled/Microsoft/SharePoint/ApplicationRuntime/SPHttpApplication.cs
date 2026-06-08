using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPHttpApplication : HttpApplication
{
	private List<IVaryByCustomHandler> m_lstVaryByCustomHandlers = new List<IVaryByCustomHandler>();

	private ReaderWriterLock m_handlersLock = new ReaderWriterLock();

	public event EventHandler SharePointEndRequest;

	internal void FireEndEvents(object oSender, EventArgs ea)
	{
		try
		{
			if (this.SharePointEndRequest != null)
			{
				this.SharePointEndRequest(oSender, ea);
			}
		}
		catch (Exception)
		{
		}
	}

	public void RegisterGetVaryByCustomStringHandler(IVaryByCustomHandler handler)
	{
		if (handler != null)
		{
			m_handlersLock.AcquireWriterLock(-1);
			try
			{
				m_lstVaryByCustomHandlers.Add(handler);
			}
			finally
			{
				m_handlersLock.ReleaseWriterLock();
			}
		}
	}

	public void DeregisterGetVaryByCustomStringHandler(IVaryByCustomHandler handler)
	{
		if (handler != null)
		{
			m_handlersLock.AcquireWriterLock(-1);
			try
			{
				m_lstVaryByCustomHandlers.Remove(handler);
			}
			finally
			{
				m_handlersLock.ReleaseWriterLock();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed override string GetVaryByCustomString(HttpContext context, string custom)
	{
		StringBuilder stringBuilder = new StringBuilder();
		m_handlersLock.AcquireReaderLock(-1);
		try
		{
			foreach (IVaryByCustomHandler lstVaryByCustomHandler in m_lstVaryByCustomHandlers)
			{
				stringBuilder.Append(lstVaryByCustomHandler.GetVaryByCustomString(this, context, custom));
			}
		}
		finally
		{
			m_handlersLock.ReleaseReaderLock();
		}
		return stringBuilder.ToString();
	}
}
