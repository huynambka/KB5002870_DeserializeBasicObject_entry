using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PortalSite : TopologyObjectBase, IDisposable
{
	private const string StatusProperty = "Microsoft.SharePoint.Portal.Status";

	private const string ExtendedStatusProperty = "Microsoft.SharePoint.Portal.ExtendendStatus";

	private TeamSite m_TeamSite;

	private bool m_Disposed;

	public override Guid ID => m_TeamSite.ID;

	protected override Guid _ID
	{
		get
		{
			return m_TeamSite.ID;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public string UrlPath => m_TeamSite.UrlPath;

	public string Url
	{
		get
		{
			return UriFormatter.FormatAbsoluteUri(m_TeamSite.Url);
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public VirtualServer VirtualServer => m_TeamSite.VirtualServer;

	public Database SiteDatabase
	{
		get
		{
			return m_TeamSite.Database;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public Database ServiceDatabase
	{
		get
		{
			if (base.TopologyManager == null)
			{
				throw new InvalidOperationException();
			}
			return null;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public Database UserProfileDatabase
	{
		get
		{
			if (base.TopologyManager == null)
			{
				throw new InvalidOperationException();
			}
			Database result = null;
			SPServiceContext context = SPServiceContext.GetContext(m_TeamSite.Site);
			if ((SPServiceContext)null != context)
			{
				UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(context);
				if ((SPPersistedObject)(object)proxy.UserProfileApplication == (SPPersistedObject)null)
				{
					throw new InvalidOperationException();
				}
				SPDatabase profileDatabase = (SPDatabase)(object)proxy.UserProfileApplication.ProfileDatabase;
				if ((SPPersistedObject)null != (SPPersistedObject)(object)profileDatabase)
				{
					result = new Database(base.TopologyManager, profileDatabase);
				}
			}
			return result;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public DocumentWorkspace DocumentWorkspace
	{
		get
		{
			if (base.TopologyManager == null)
			{
				throw new InvalidOperationException();
			}
			return null;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public TeamSite TeamSite => m_TeamSite;

	public bool IsCentral => true;

	public PortalSite(TeamSite teamSite, Uri url, Database serviceDatabase, Database userProfileDatabase)
		: this(teamSite, teamSite.ID.ToString("B"), (null == url) ? null : url.AbsoluteUri, serviceDatabase, userProfileDatabase, null)
	{
	}

	public PortalSite(TeamSite teamSite, string applicationName, string url, Database serviceDatabase, Database userProfileDatabase)
		: this(teamSite, applicationName, url, serviceDatabase, userProfileDatabase, null)
	{
	}

	public PortalSite(TeamSite teamSite, string applicationName, string url, Database serviceDatabase, Database userProfileDatabase, DocumentWorkspace documentWorkspace)
	{
		if (teamSite == null)
		{
			throw new ArgumentNullException("teamSite");
		}
		if (teamSite.Site == null)
		{
			throw new ArgumentNullException("teamSite.Site");
		}
		if (applicationName == null)
		{
			throw new ArgumentNullException("applicationName");
		}
		if (url == null)
		{
			throw new ArgumentNullException("url");
		}
		if (serviceDatabase == null)
		{
			throw new ArgumentNullException("serviceDatabase");
		}
		if (userProfileDatabase == null)
		{
			throw new ArgumentNullException("userProfileDatabase");
		}
		if (documentWorkspace != null)
		{
			throw new NotSupportedException();
		}
		m_TeamSite = teamSite;
		Initialize((SPPersistedObject)(object)teamSite.Site.WebApplication);
	}

	protected internal PortalSite(TopologyManager tm, SPSite spSite)
		: this(tm, spSite, spSite.WebApplication)
	{
	}

	protected internal PortalSite(TopologyManager tm, SPSite spSite, SPWebApplication webApplication)
		: base(tm)
	{
		if (spSite == null)
		{
			throw new ArgumentNullException("spSite");
		}
		m_TeamSite = new TeamSite(tm, spSite);
		Initialize((SPPersistedObject)(object)webApplication);
	}

	public ExtendedStatus GetExtendedStatus(TopologyObjectBase topologyObject)
	{
		if (topologyObject == null)
		{
			throw new ArgumentNullException("topologyObject");
		}
		if (Guid.Empty == topologyObject.ID)
		{
			throw new ArgumentException("Invalid object ID. (Guid.Empty)", "topologyObject");
		}
		return new ExtendedStatus(base.PortalPropertiesXml["Microsoft.SharePoint.Portal.ExtendendStatus"]["o" + topologyObject.ID.ToString("N")], this);
	}

	internal void MakeDirty()
	{
		base.IsDirty = true;
	}

	public override void Commit()
	{
		base.Commit();
	}

	public void PrepareForBackup()
	{
		throw new NotSupportedException();
	}

	internal void PrepareForBackup(PrepareForBackupAction iAction, bool fBypassCommitedCheck)
	{
		throw new NotSupportedException();
	}

	public static PortalSite Restore(string portalUrl, Uri virtualServerUri, string siteDatabaseServer, string siteDatabaseName, string profileDatabaseServer, string profileDatabaseName, string serviceDatabaseServer, string serviceDatabaseName)
	{
		throw new NotSupportedException();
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
			if (disposing && m_TeamSite != null)
			{
				m_TeamSite.Dispose();
				m_TeamSite = null;
			}
			m_Disposed = true;
		}
	}
}
