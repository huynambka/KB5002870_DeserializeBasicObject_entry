using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.Utilities.Win32;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TopologyManager
{
	private const string InstallPathValueName = "InstallPath";

	private const string LocationPathValueName = "Location";

	private const string TemplatePathValueName = "TemplatePath";

	private const string StandaloneValueName = "ServerRole";

	private const string IsStandaloneSetupCompleteValueName = "IsStandaloneSetupComplete";

	private const string PortalAppPoolValueName = "PortalAppPool";

	private readonly ConfigurationDatabase m_ConfigurationDatabase;

	private object m_innerLock = new object();

	private TopologyLock m_TopologyLock;

	private TopologyValidatorCollection m_TopologyValidators;

	public bool IsSupportedTopology
	{
		get
		{
			if (!RequireSupportedTopology)
			{
				return true;
			}
			return TopologyClassification.Unsupported != GetClassification();
		}
	}

	internal static string InstallationPath
	{
		get
		{
			string text = null;
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					using SafeRegistryKey safeRegistryKey = SafeRegistry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0");
					if (safeRegistryKey == null)
					{
						throw new ProductKeyNullException();
					}
					return (string)safeRegistryKey.GetValue("InstallPath");
				}
			}
			catch
			{
				throw;
			}
		}
	}

	internal static string WebSrvEx12Path
	{
		get
		{
			string text = null;
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					using SafeRegistryKey safeRegistryKey = SafeRegistry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0");
					if (safeRegistryKey == null)
					{
						throw new ProductKeyNullException();
					}
					return (string)safeRegistryKey.GetValue("Location");
				}
			}
			catch
			{
				throw;
			}
		}
	}

	public static string TemplatePath
	{
		get
		{
			string text = null;
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					using SafeRegistryKey safeRegistryKey = SafeRegistry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0");
					if (safeRegistryKey == null)
					{
						throw new ProductKeyNullException();
					}
					return safeRegistryKey.GetValue("TemplatePath") as string;
				}
			}
			catch
			{
				throw;
			}
		}
	}

	public static bool IsStandalone
	{
		get
		{
			string text = null;
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					using SafeRegistryKey safeRegistryKey = SafeRegistry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
					if (safeRegistryKey == null)
					{
						throw new ProductKeyNullException();
					}
					text = (string)safeRegistryKey.GetValue("ServerRole");
				}
			}
			catch
			{
				throw;
			}
			return text.Equals("SINGLESERVER", StringComparison.OrdinalIgnoreCase);
		}
	}

	internal static bool IsStandaloneSetupComplete
	{
		get
		{
			bool result = false;
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					using SafeRegistryKey safeRegistryKey = SafeRegistry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0");
					if (safeRegistryKey == null)
					{
						throw new ProductKeyNullException();
					}
					object value = safeRegistryKey.GetValue("IsStandaloneSetupComplete");
					if (value != null)
					{
						result = 0 != (int)value;
					}
				}
			}
			catch
			{
				throw;
			}
			return result;
		}
		set
		{
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					using SafeRegistryKey safeRegistryKey = SafeRegistry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0", writable: true);
					if (safeRegistryKey == null)
					{
						throw new ProductKeyNullException();
					}
					safeRegistryKey.SetValue("IsStandaloneSetupComplete", value ? 1 : 0);
				}
			}
			catch
			{
				throw;
			}
		}
	}

	public static bool RequireSupportedTopology => false;

	public static string DefaultApplicationPoolName
	{
		get
		{
			string text = null;
			try
			{
				using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
				{
					using SafeRegistryKey safeRegistryKey = SafeRegistry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0");
					if (safeRegistryKey == null)
					{
						throw new ProductKeyNullException();
					}
					return safeRegistryKey.GetValue("PortalAppPool") as string;
				}
			}
			catch
			{
				throw;
			}
		}
		set
		{
			try
			{
				using SafeRegistryKey safeRegistryKey = SafeRegistry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0", writable: true);
				if (safeRegistryKey == null)
				{
					throw new ProductKeyNullException();
				}
				if (value != null)
				{
					safeRegistryKey.SetValue("PortalAppPool", value);
				}
				else
				{
					safeRegistryKey.DeleteValue("PortalAppPool", throwOnMissingValue: false);
				}
			}
			catch (Exception ex)
			{
				PortalLog.LogStringTag(929593210u, ULSCat.msoulscat_SPS_AdministrationV2, "{0}", ex);
				throw;
			}
		}
	}

	internal static ApplicationPool DefaultApplicationPool
	{
		get
		{
			ApplicationPool result = null;
			string defaultApplicationPoolName = DefaultApplicationPoolName;
			if (defaultApplicationPoolName != null && defaultApplicationPoolName.Length != 0)
			{
				result = new ApplicationPool(defaultApplicationPoolName);
			}
			return result;
		}
		set
		{
			if (value != null)
			{
				DefaultApplicationPoolName = value.Name;
			}
			else
			{
				DefaultApplicationPoolName = null;
			}
		}
	}

	public static SqlConnectionString DefaultSqlConnectionString => ConfigurationDatabase.DefaultSqlConnectionString;

	internal SPFarm Farm => m_ConfigurationDatabase.Farm;

	internal static string WPPacksPath
	{
		get
		{
			string text = TemplatePath.TrimEnd(null);
			checked
			{
				if (text.EndsWith("TEMPLATE\\", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - 9);
				}
				else if (text.EndsWith("TEMPLATE", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - 8);
				}
				return Path.Combine(text, "WPPACKS\\");
			}
		}
	}

	public ConfigurationDatabase ConfigurationDatabase => m_ConfigurationDatabase;

	public static ConfigurationDatabase DefaultConfigurationDatabase => ConfigurationDatabase.Local;

	public Globals Globals => new Globals(this);

	public GlobalProperties GlobalProperties => new GlobalProperties(this);

	public TopologyLock Lock
	{
		get
		{
			if (m_TopologyLock == null)
			{
				lock (m_innerLock)
				{
					if (m_TopologyLock == null)
					{
						m_TopologyLock = new TopologyLock(this);
					}
				}
			}
			return m_TopologyLock;
		}
	}

	public bool IsJoined => SPFarm.Joined;

	public Guid ServerId
	{
		get
		{
			SPServer local = SPServer.Local;
			if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
			{
				return Guid.Empty;
			}
			return ((SPPersistedObject)local).Id;
		}
	}

	internal static AdministrationCredentials AdministrationCredentials => new AdministrationCredentials();

	internal static ApplicationCredentials DefaultApplicationCredentials => new ApplicationCredentials();

	public VirtualServerCollection VirtualServers => new VirtualServerCollection(this);

	public PortalSiteCollection PortalSites => new PortalSiteCollection(this);

	public TeamSiteCollection TeamSites => new TeamSiteCollection(this);

	public DatabaseCollection Databases => new DatabaseCollection(this);

	public DocumentWorkspaceCollection DocumentWorkspaces => new DocumentWorkspaceCollection(this);

	public ServerCollection Servers => new ServerCollection(this);

	public DatabaseServiceCollection DatabaseServices => new DatabaseServiceCollection(this);

	public WebServiceCollection WebServices => new WebServiceCollection(this);

	public TeamWebServiceCollection TeamWebServices => new TeamWebServiceCollection(this);

	public SearchServiceCollection SearchServices => new SearchServiceCollection(this);

	public IndexServiceCollection IndexServices => new IndexServiceCollection(this);

	public SmtpServiceCollection SmtpServices => new SmtpServiceCollection(this);

	public DocumentServiceCollection DocumentServices => new DocumentServiceCollection(this);

	public PortalUrlCollection PortalUrls => new PortalUrlCollection(this);

	internal TopologyValidatorCollection TopologyValidators
	{
		get
		{
			if (m_TopologyValidators == null)
			{
				m_TopologyValidators = new TopologyValidatorCollection();
			}
			return m_TopologyValidators;
		}
	}

	public TopologyManager()
		: this(DefaultConfigurationDatabase)
	{
	}

	public TopologyManager(string server, string database)
		: this(new ConfigurationDatabase(server, database))
	{
	}

	public TopologyManager(ConfigurationDatabase configurationDatabase)
	{
		if (configurationDatabase == null)
		{
			throw new InvalidConfigurationException();
		}
		m_ConfigurationDatabase = configurationDatabase;
	}

	public static TopologyManager Open()
	{
		ConfigurationDatabase defaultConfigurationDatabase = DefaultConfigurationDatabase;
		if (defaultConfigurationDatabase == null)
		{
			return null;
		}
		return new TopologyManager(defaultConfigurationDatabase);
	}

	public static TopologyManager Open(string server, string database)
	{
		return new TopologyManager(server, database);
	}

	public static TopologyManager Open(ConfigurationDatabase configurationDatabase)
	{
		if (configurationDatabase == null)
		{
			return null;
		}
		return new TopologyManager(configurationDatabase);
	}

	public static TopologyManager Create(string server, string database)
	{
		ConfigurationDatabase configurationDatabase = new ConfigurationDatabase(server, database);
		configurationDatabase.Install();
		return new TopologyManager(configurationDatabase);
	}

	[Obsolete("Use Microsoft.SharePoint.Administration.SPFarm::Join")]
	public TopologyManager Join()
	{
		PortalLog.ShouldLog(PortalLogLevel.Critical);
		PortalLog.LogStringTag(929593203u, ULSCat.msoulscat_SPS_AdministrationV2, "Enter TopologyManager.Join");
		try
		{
			PortalLog.LogStringTag(929593204u, ULSCat.msoulscat_SPS_AdministrationV2, "Open farm configuration database. ({0})", ConfigurationDatabase.SqlConnectionString.ToString("s"));
			SPFarm val = SPFarm.Open((string)ConfigurationDatabase.SqlConnectionString);
			PortalLog.LogStringTag(929593205u, ULSCat.msoulscat_SPS_AdministrationV2, "Join configuration database.");
			val.Join();
		}
		catch (Exception ex)
		{
			PortalLog.LogStringTag(929593206u, ULSCat.msoulscat_SPS_AdministrationV2, "{0}", ex);
			throw;
		}
		PortalLog.LogStringTag(929593207u, ULSCat.msoulscat_SPS_AdministrationV2, "Exit TopologyManager.Join");
		return new TopologyManager();
	}

	[Obsolete("Use Microsoft.SharePoint.Administration.SPFarm::Unjoin")]
	public void Unjoin()
	{
		PortalLog.ShouldLog(PortalLogLevel.Critical);
		PortalLog.LogStringTag(929593208u, ULSCat.msoulscat_SPS_AdministrationV2, "Enter TopologyManager.Unjoin");
		SPFarm farm = Farm;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)farm)
		{
			farm.Unjoin();
		}
		PortalLog.LogStringTag(929593209u, ULSCat.msoulscat_SPS_AdministrationV2, "Exit TopologyManager.Unjoin");
	}

	public TopologyClassification GetClassification()
	{
		TopologySnapshot snapshot = new TopologySnapshot(this);
		return GetClassification(snapshot);
	}

	private TopologyClassification GetClassification(TopologySnapshot snapshot)
	{
		TopologyClassification result = TopologyClassification.Unsupported;
		foreach (TopologyValidatorBase topologyValidator in TopologyValidators)
		{
			topologyValidator.Validate(snapshot);
			if (topologyValidator.IsValid)
			{
				result = topologyValidator.Classification;
				break;
			}
		}
		return result;
	}

	public ServiceCollection Services(Guid serviceClass)
	{
		return new ServiceCollection(this, serviceClass);
	}

	internal static TopologyStatus ConvertToSPSTopologyStatus(SPObjectStatus spStatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		if (1 == (int)spStatus || 2 == (int)spStatus)
		{
			return TopologyStatus.Offline;
		}
		return TopologyStatus.Online;
	}

	internal static SPObjectStatus ConvertToWSSTopologyStatus(TopologyStatus status)
	{
		if (TopologyStatus.Offline != status)
		{
			return (SPObjectStatus)0;
		}
		return (SPObjectStatus)1;
	}
}
