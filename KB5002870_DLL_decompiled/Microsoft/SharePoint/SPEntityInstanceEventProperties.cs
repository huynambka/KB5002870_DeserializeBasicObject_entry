using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

internal sealed class SPEntityInstanceEventProperties : SPEventPropertiesBase, IDisposable
{
	private SPSite m_site;

	private SPWeb m_web;

	internal ReadOnlyCollection<byte> NotificationMessage { get; set; }

	internal string LobSystemInstanceName { get; set; }

	internal string NotificationContext { get; set; }

	internal string EntityNamespace { get; set; }

	internal string EntityName { get; set; }

	internal Guid WebId { get; set; }

	public SPWeb Web
	{
		get
		{
			if (m_web == null)
			{
				m_web = OpenWeb();
			}
			return m_web;
		}
	}

	internal SPEntityInstanceEventProperties(SPEventReceiverType type, bool marshalOnDemand)
		: base(marshalOnDemand)
	{
		base.EventType = type;
	}

	internal override void MarshalData()
	{
	}

	private SPWeb OpenWeb()
	{
		if (m_site == null)
		{
			m_site = new SPSite(base.SiteId);
		}
		if (m_site != null && WebId != Guid.Empty)
		{
			return m_site.OpenWeb(WebId);
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		try
		{
			if (m_web != null)
			{
				m_web.Dispose();
				m_web = null;
			}
			if (m_site != null)
			{
				m_site.Dispose();
				m_site = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2470678u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, ex.Message);
		}
	}
}
