using System;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GlobalProperties : TopologyObjectBase
{
	private const string cs_JobStatusProperty = "JobStatus";

	private ServerFarm m_ServerFarm;

	private PortalService m_PortalService;

	private SearchService m_SearchService;

	private Microsoft.Office.Server.Administration.UserProfileService m_UserProfileService;

	private string m_ContactEmail;

	private ProxyType m_ProxyType;

	private string m_ProxyAddress;

	private int m_ProxyPort;

	private string m_ProxyBypassList = string.Empty;

	private bool m_ProxyBypassLocal;

	private bool m_SearchIsDirty;

	public string Name
	{
		get
		{
			return ((SPPersistedObject)base.Farm).Name;
		}
		set
		{
			((SPPersistedObject)base.Farm).Name = value;
			IsDirty = true;
		}
	}

	public DatabaseService DefaultSiteDatabaseService
	{
		get
		{
			if (base.TopologyManager == null)
			{
				throw new InvalidOperationException();
			}
			return base.TopologyManager.DatabaseServices[m_PortalService.DefaultSiteDatabaseServiceId];
		}
		set
		{
			if (value != null)
			{
				if (!(Guid.Empty != value.ID))
				{
					throw new ArgumentException("Value does not have a valid object identifier. (Guid.Empty)", "value");
				}
				m_PortalService.DefaultSiteDatabaseServiceId = value.ID;
			}
			else
			{
				m_PortalService.DefaultSiteDatabaseServiceId = Guid.Empty;
			}
			IsDirty = true;
		}
	}

	internal Guid DefaultSiteDatabaseServiceId => m_PortalService.DefaultSiteDatabaseServiceId;

	public DatabaseService DefaultServiceDatabaseService
	{
		get
		{
			if (base.TopologyManager == null)
			{
				throw new InvalidOperationException();
			}
			return base.TopologyManager.DatabaseServices[m_PortalService.DefaultServiceDatabaseServiceId];
		}
		set
		{
			if (value != null)
			{
				if (!(Guid.Empty != value.ID))
				{
					throw new ArgumentException("Value does not have a valid object identifier. (Guid.Empty)", "value");
				}
				m_PortalService.DefaultServiceDatabaseServiceId = value.ID;
			}
			else
			{
				m_PortalService.DefaultServiceDatabaseServiceId = Guid.Empty;
			}
			IsDirty = true;
		}
	}

	internal Guid DefaultServiceDatabaseServiceId => m_PortalService.DefaultServiceDatabaseServiceId;

	public DocumentService DefaultDocumentService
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

	public SqlConnectionString MasterFarmConnectionString
	{
		get
		{
			return new SqlConnectionString(m_ServerFarm.ParentFarmConnectionString);
		}
		set
		{
			if (value != null && 384 < value.ToString().Length)
			{
				throw new ArgumentOutOfRangeException("value", value.ToString().Length, string.Format(CultureInfo.CurrentCulture, "Connection string length exceeds maximum value of {0}", new object[1] { 384 }));
			}
			m_ServerFarm.ParentFarmConnectionString = value;
			IsDirty = true;
		}
	}

	public ConfigurationDatabase MasterConfigurationDatabase
	{
		get
		{
			if (m_ServerFarm.ParentFarmConnectionString == null)
			{
				return null;
			}
			return new ConfigurationDatabase(m_ServerFarm.ParentFarmConnectionString);
		}
	}

	public PortalSite MasterPortalSite
	{
		get
		{
			if (base.TopologyManager == null)
			{
				throw new InvalidOperationException();
			}
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public bool IsFederated => m_ServerFarm.IsChildFarm;

	public bool IsCentral => m_ServerFarm.IsParentFarm;

	public string JobStatus
	{
		get
		{
			return (string)((SPPersistedObject)base.Farm).Properties["JobStatus"];
		}
		set
		{
			((SPPersistedObject)base.Farm).Properties["JobStatus"] = value;
			base.IsDirty = true;
		}
	}

	public string ContactEmail
	{
		get
		{
			return m_ContactEmail;
		}
		set
		{
			if (!(m_ContactEmail == value))
			{
				if (value == null)
				{
					m_ContactEmail = string.Empty;
				}
				else
				{
					m_ContactEmail = value.Trim();
				}
				base.IsDirty = true;
				m_SearchIsDirty = true;
			}
		}
	}

	public ProxyType ProxyType
	{
		get
		{
			return m_ProxyType;
		}
		set
		{
			if (m_ProxyType != value)
			{
				m_ProxyType = value;
				base.IsDirty = true;
				m_SearchIsDirty = true;
			}
		}
	}

	public string ProxyAddress
	{
		get
		{
			return m_ProxyAddress;
		}
		set
		{
			if (!(m_ProxyAddress == value))
			{
				m_ProxyAddress = value;
				base.IsDirty = true;
				m_SearchIsDirty = true;
			}
		}
	}

	public int ProxyPort
	{
		get
		{
			return m_ProxyPort;
		}
		set
		{
			if (m_ProxyPort != value)
			{
				m_ProxyPort = value;
				base.IsDirty = true;
				m_SearchIsDirty = true;
			}
		}
	}

	public string ProxyBypassList
	{
		get
		{
			return m_ProxyBypassList;
		}
		set
		{
			if (!(m_ProxyBypassList == value))
			{
				m_ProxyBypassList = value;
				base.IsDirty = true;
				m_SearchIsDirty = true;
			}
		}
	}

	public bool ProxyBypassLocal
	{
		get
		{
			return m_ProxyBypassLocal;
		}
		set
		{
			if (m_ProxyBypassLocal != value)
			{
				m_ProxyBypassLocal = value;
				base.IsDirty = true;
				m_SearchIsDirty = true;
			}
		}
	}

	public string CrawlAccountUserName
	{
		get
		{
			return string.Empty;
		}
		set
		{
			throw new NotSupportedException(StringResourceManager.GetString((LocStringId)7048));
		}
	}

	public int LanguageID
	{
		get
		{
			return SPGlobalAdmin.ServerCulture.LCID;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	protected internal GlobalProperties(TopologyManager topologyManager)
		: base(topologyManager)
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected I4, but got Unknown
		ULS.SendTraceTag(929593192u, ULSCat.msoulscat_SPS_AdministrationV2, ULSTraceLevel.Medium, "Initializing GlobalProperties");
		m_ServerFarm = ServerFarm.Open(base.Farm);
		ULS.SendTraceTag(929593193u, ULSCat.msoulscat_SPS_AdministrationV2, ULSTraceLevel.Medium, "Getting portal service object");
		m_PortalService = ((SPPersistedObjectCollection<SPService>)(object)base.Farm.Services).GetValue<PortalService>(string.Empty);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)m_PortalService)
		{
			m_PortalService = new PortalService(string.Empty, base.Farm);
		}
		ULS.SendTraceTag(929593194u, ULSCat.msoulscat_SPS_AdministrationV2, ULSTraceLevel.Medium, "Getting user profile service object");
		m_UserProfileService = ((SPPersistedObjectCollection<SPService>)(object)base.Farm.Services).GetValue<Microsoft.Office.Server.Administration.UserProfileService>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)m_UserProfileService)
		{
			m_UserProfileService = new Microsoft.Office.Server.Administration.UserProfileService(string.Empty, base.Farm);
		}
		ULS.SendTraceTag(929593195u, ULSCat.msoulscat_SPS_AdministrationV2, ULSTraceLevel.Medium, "Getting user profile application object");
		ULS.SendTraceTag(929593196u, ULSCat.msoulscat_SPS_AdministrationV2, ULSTraceLevel.Medium, "Getting search service object");
		m_SearchService = SearchService.GetService(base.Farm);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)m_SearchService)
		{
			m_SearchService = new SearchService("OSearch16", base.Farm);
		}
		ULS.SendTraceTag(929593197u, ULSCat.msoulscat_SPS_AdministrationV2, ULSTraceLevel.Medium, "Caching search service properties");
		m_ContactEmail = m_SearchService.ContactEmail;
		if (m_ContactEmail == null)
		{
			m_ContactEmail = string.Empty;
		}
		ULS.SendTraceTag(929593198u, ULSCat.msoulscat_SPS_AdministrationV2, ULSTraceLevel.Medium, "Caching search service proxy address");
		m_ProxyType = (ProxyType)m_SearchService.ProxyType;
		m_ProxyAddress = null;
		m_ProxyPort = 80;
		Uri address = m_SearchService.WebProxy.Address;
		if (null != address)
		{
			m_ProxyAddress = address.Host;
			m_ProxyPort = address.Port;
		}
		ULS.SendTraceTag(929593199u, ULSCat.msoulscat_SPS_AdministrationV2, ULSTraceLevel.Medium, "Caching search service proxy bypass list");
		string[] bypassList = m_SearchService.WebProxy.BypassList;
		foreach (string text in bypassList)
		{
			if (!string.IsNullOrEmpty(m_ProxyBypassList))
			{
				m_ProxyBypassList += ";";
			}
			m_ProxyBypassList += text;
		}
		m_ProxyBypassLocal = m_SearchService.WebProxy.BypassProxyOnLocal;
		ULS.SendTraceTag(929593201u, ULSCat.msoulscat_SPS_AdministrationV2, ULSTraceLevel.Medium, "Initializing GlobalProperties base object");
		Initialize((SPPersistedObject)(object)base.Farm);
		ULS.SendTraceTag(929593202u, ULSCat.msoulscat_SPS_AdministrationV2, ULSTraceLevel.Medium, "Initialized GlobalProperties");
	}

	public override void Commit()
	{
		((SPPersistedObject)m_PortalService).Update();
		((SPPersistedObject)m_UserProfileService).Update();
		if (m_SearchIsDirty)
		{
			if (m_ContactEmail != m_SearchService.ContactEmail)
			{
				m_SearchService.ContactEmail = m_ContactEmail;
			}
			m_SearchService.ProxyType = (ProxyType)m_ProxyType;
			if (m_ProxyAddress == null || m_ProxyAddress.Trim().Length == 0)
			{
				m_SearchService.WebProxy.Address = null;
			}
			else
			{
				WebProxy webProxy = new WebProxy(m_ProxyAddress.Trim());
				if (m_ProxyPort > 0 && m_ProxyPort != webProxy.Address.Port)
				{
					webProxy = new WebProxy(webProxy.Address.Host, m_ProxyPort);
				}
				m_SearchService.WebProxy.Address = webProxy.Address;
			}
			if (m_ProxyBypassList == null || m_ProxyBypassList.Trim().Length == 0)
			{
				m_SearchService.WebProxy.BypassList = new string[0];
			}
			else
			{
				m_SearchService.WebProxy.BypassList = m_ProxyBypassList.Split(';', ',');
			}
			m_SearchService.WebProxy.BypassProxyOnLocal = m_ProxyBypassLocal;
			((SPPersistedObject)m_SearchService).Update();
		}
		base.Commit();
	}
}
