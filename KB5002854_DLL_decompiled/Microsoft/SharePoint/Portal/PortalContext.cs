using System;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Topology;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PortalContext
{
	private PortalFarmContext m_FarmContext;

	private Guid m_SiteId;

	private string m_SiteUrlWithSlash;

	private string m_ServerRelativeUrl;

	private SPWebApplication m_WebApplication;

	private SPContentDatabase m_ContentDatabase;

	private PortalZone m_Zone;

	private string m_SiteIdString;

	private string m_SearchApplicationName;

	private ServerContext m_ServerContext;

	private SqlSession m_SiteSqlSession;

	private SPSite contextSite;

	[Obsolete("Do not use this unless you are calling from v2 backward compatible OM!!!")]
	internal SPSite BackCompatOMOnlySPSiteHack
	{
		get
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Expected O, but got Unknown
			if (contextSite == null)
			{
				if (SPContext.Current != null)
				{
					ULS.SendTraceTag(946288743u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "We have SPContext.Current, so use SPContext.Current.Site.");
					contextSite = SPContext.Current.Site;
				}
				else
				{
					ULS.SendTraceTag(946288744u, ULSCat.msoulscat_SPS_BackwardCompatOM, ULSTraceLevel.Verbose, "We don't have SPContext.Current, need to open a new SPSite.");
					contextSite = new SPSite(m_SiteId);
				}
				if (contextSite == null)
				{
					throw new Exception("Could not create SPSite");
				}
			}
			return contextSite;
		}
	}

	public static PortalContext Current => PortalApplication.GetContext();

	public Guid SiteId => m_SiteId;

	internal string SiteIdAsString
	{
		get
		{
			if (m_SiteIdString == null)
			{
				m_SiteIdString = m_SiteId.ToString();
			}
			return m_SiteIdString;
		}
	}

	public PortalZone Zone => m_Zone;

	private PortalFarmContext PortalFarmContext => m_FarmContext;

	private SPFarm Farm => SPFarm.Local;

	private SPWebApplication WebApplication => m_WebApplication;

	public ServerContext ServerContext
	{
		get
		{
			if (m_ServerContext == null)
			{
				SetServerContext();
			}
			return m_ServerContext;
		}
	}

	internal Guid CentralSiteId => SiteId;

	public string CentralSiteUrl => SiteUrl;

	public bool IsPersonalPortal => SiteContext.IsMySiteUrl(m_SiteUrlWithSlash, PersonalPortalUrl);

	public string PersonalPortalUrl
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(ServerContext.ServiceContext);
			if ((SPPersistedObject)(object)proxy != (SPPersistedObject)null)
			{
				Guid rawPartitionID = UserProfileApplicationProxy.GetRawPartitionID(ServerContext.ServiceContext);
				Guid partitionID = rawPartitionID;
				return proxy.GetMySitePortalUrl(ServerApplication.CurrentUrlZone, partitionID);
			}
			return null;
		}
	}

	public string SearchApplicationName
	{
		get
		{
			if (m_SearchApplicationName == null)
			{
				SPServiceContext serviceContext = ServerContext.ServiceContext;
				SPServiceApplicationProxy defaultProxy = serviceContext.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
				SearchServiceApplicationProxy val = (SearchServiceApplicationProxy)(object)((defaultProxy is SearchServiceApplicationProxy) ? defaultProxy : null);
				foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
				{
					SearchServiceApplication val2 = (SearchServiceApplication)(object)((item is SearchServiceApplication) ? item : null);
					if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null && ((SPServiceApplication)val2).IsConnected((SPServiceApplicationProxy)(object)val))
					{
						m_SearchApplicationName = val2.ApplicationName;
						break;
					}
				}
			}
			return m_SearchApplicationName;
		}
	}

	public string LocalSearchApplicationName => SearchApplicationName;

	public string SiteUrl => m_SiteUrlWithSlash;

	public string SiteUrlPath => m_ServerRelativeUrl;

	public string WorkspaceUrl => null;

	public string SmtpServerAddress
	{
		get
		{
			string result = null;
			SPOutboundMailServiceInstance outboundMailServiceInstance = WebApplication.OutboundMailServiceInstance;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)outboundMailServiceInstance)
			{
				SPServer server = ((SPServiceInstance)outboundMailServiceInstance).Server;
				if ((SPPersistedObject)null != (SPPersistedObject)(object)server)
				{
					result = ((SPPersistedObject)server).Name;
				}
			}
			return result;
		}
	}

	public Encoding MailEncoding => Encoding.GetEncoding(WebApplication.OutboundMailCodePage);

	public string FromAddress => WebApplication.OutboundMailSenderAddress;

	public string ReplyToAddress => WebApplication.OutboundMailReplyToAddress;

	[Obsolete("JobServerAddress is no longer supported; Use the SearchServiceInstance.Server.Address property on the SearchServiceApplication class instead.", false)]
	public string JobServerAddress
	{
		get
		{
			SearchContext context = SearchContext.GetContext(ServerContext.ServiceContext, true);
			SearchServiceApplication searchApplication = context.SearchApplication;
			SearchServiceInstance val = (((SPPersistedObject)(object)searchApplication != (SPPersistedObject)null) ? ((SearchComponent)searchApplication.AdminComponent).Server : null);
			if ((SPPersistedObject)null == (SPPersistedObject)(object)val || (SPPersistedObject)null == (SPPersistedObject)(object)((SPServiceInstance)val).Server)
			{
				return null;
			}
			return ((SPServiceInstance)val).Server.Address;
		}
	}

	internal ServiceAddressCollection SearchServerAddresses => PortalFarmContext.SearchServerAddresses;

	internal ServiceAddressCollection IndexServerAddresses => PortalFarmContext.IndexServerAddresses;

	internal SqlSession SiteSqlSession
	{
		get
		{
			if (m_SiteSqlSession == null)
			{
				SPContentDatabase contentDatabase = m_ContentDatabase;
				if ((SPPersistedObject)null != (SPPersistedObject)(object)contentDatabase)
				{
					SqlConnectionString sqlConnectionString = new SqlConnectionString(((SPDatabase)contentDatabase).DatabaseConnectionString);
					m_SiteSqlSession = new SqlSession(sqlConnectionString, SPFeatureId.SPDatabase_Profile);
				}
			}
			return m_SiteSqlSession;
		}
	}

	internal SqlSession UserProfileSqlSession
	{
		get
		{
			if (ServerContext == null)
			{
				return null;
			}
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(ServerContext.ServiceContext);
			if ((SPPersistedObject)null == (SPPersistedObject)(object)proxy)
			{
				return null;
			}
			string dbSchema;
			return proxy.GetProfileDatabaseSqlSession(out dbSchema);
		}
	}

	internal PortalContext(PortalFarmContext farmContext, SPSite site, PortalZone zone)
	{
		if (farmContext == null)
		{
			throw new ArgumentNullException("farmContext");
		}
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		m_FarmContext = farmContext;
		m_SiteId = site.ID;
		m_WebApplication = site.WebApplication;
		m_ContentDatabase = site.ContentDatabase;
		m_Zone = zone;
		m_SiteUrlWithSlash = site.Url + '/';
		m_ServerRelativeUrl = site.ServerRelativeUrl;
	}

	public string GetMappedUrl(string canonicalUrl)
	{
		return PortalApplication.GetMappedUrl(canonicalUrl, m_Zone);
	}

	private void SetServerContext()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPSite val = new SPSite(SiteId);
		try
		{
			m_ServerContext = ServerContext.GetContext(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
