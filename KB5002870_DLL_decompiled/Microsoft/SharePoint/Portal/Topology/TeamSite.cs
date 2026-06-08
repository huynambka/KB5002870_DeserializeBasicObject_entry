using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class TeamSite : TopologyObjectBase, IDisposable
{
	private SPSite m_Site;

	private bool m_Disposed;

	protected override SPPersistedObject PersistedObject
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	internal SPSite Site => m_Site;

	internal string Url => UriFormatter.FormatAbsoluteUri(m_Site.Url);

	public string UrlPath
	{
		get
		{
			return UriFormatter.FormatRelativeUri(m_Site.ServerRelativeUrl);
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public VirtualServer VirtualServer => new VirtualServer(base.TopologyManager, m_Site.WebApplication);

	public Database Database
	{
		get
		{
			return new Database(base.TopologyManager, (SPDatabase)(object)m_Site.ContentDatabase);
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public override Guid ID => m_Site.ID;

	protected override Guid _ID
	{
		get
		{
			return m_Site.ID;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public TeamSite(string urlPath, VirtualServer virtualServer)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		SPVirtualServer val = null;
		if (virtualServer == null)
		{
			throw new ArgumentNullException("virtualServer");
		}
		val = virtualServer.GetSPVirtualServer();
		if (val == null)
		{
			throw new ArgumentException("Invalid virtual server.", "virtualServer");
		}
		Uri uri = new Uri(val.Url, urlPath);
		m_Site = new SPSite(uri.AbsoluteUri);
	}

	public TeamSite(string urlPath, Database database)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		if (database.VirtualServer == null)
		{
			throw new ArgumentNullException("database");
		}
		SPVirtualServer sPVirtualServer = database.VirtualServer.GetSPVirtualServer();
		if (sPVirtualServer == null)
		{
			throw new ArgumentException("Database is not associated with a valid virtual server.", "database");
		}
		Uri uri = new Uri(sPVirtualServer.Url, urlPath);
		m_Site = new SPSite(uri.AbsoluteUri);
	}

	protected internal TeamSite(TopologyManager tm, SPSite spSite)
		: base(tm)
	{
		if (spSite == null)
		{
			throw new ArgumentNullException("spSite");
		}
		m_Site = spSite;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!m_Disposed)
		{
			if (disposing && m_Site != null)
			{
				m_Site.Dispose();
				m_Site = null;
			}
			m_Disposed = true;
		}
	}
}
