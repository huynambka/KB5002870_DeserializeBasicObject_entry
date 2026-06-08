using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Use SPWebApplication or SPIisSettings instead.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPVirtualServer
{
	private SPWebApplication m_Application;

	private SPUrlZone m_Zone;

	private string m_Host;

	private int m_Port;

	private Uri m_Uri;

	private SPSiteCollection m_SiteCollection;

	private int m_InstanceId;

	private Guid m_Id;

	private string m_Description;

	private SPVirtualServerState m_State = SPVirtualServerState.NeedExtend;

	private string m_ApplicationPoolId;

	private string m_VrPath;

	private SPContentDatabaseCollection m_ContentDatabases;

	private bool m_PresenceEnabled;

	private Version m_Version;

	private static Version s_CurrentBuildVersion;

	private SPVirtualServerConfig m_Config;

	public SPIisSettings IisWebSiteSettings => Application.IisSettings[m_Zone];

	internal SPUrlZone Zone => m_Zone;

	private SPWebApplication Application
	{
		get
		{
			if (m_Application == null)
			{
				throw new SPException(SPResource.GetString("V_K2_INSTANCE_NOT_FOUND"));
			}
			return m_Application;
		}
		set
		{
			m_Application = value;
		}
	}

	public SPWebApplication WebApplication => Application;

	public string HostName => m_Host;

	public int Port => m_Port;

	public Uri Url => m_Uri;

	[Obsolete("Use SPSecurity.CatchAccessDeniedException instead")]
	public bool CatchAccessDeniedException
	{
		get
		{
			return SPSecurity.CatchAccessDeniedException;
		}
		set
		{
			SPSecurity.CatchAccessDeniedException = value;
		}
	}

	public SPSiteCollection Sites => m_SiteCollection;

	public SPVirtualServerConfig Config
	{
		get
		{
			if (m_Config == null)
			{
				m_Config = new SPVirtualServerConfig(this);
			}
			return m_Config;
		}
	}

	public int IISInstanceId => m_InstanceId;

	public Guid VirtualServerId => m_Id;

	public string Description => m_Description;

	public bool PresenceEnabled => Application.PresenceEnabled;

	public Version Version => m_Version;

	public SPVirtualServerState State => m_State;

	public string ApplicationPoolId => m_ApplicationPoolId;

	internal string VrPath => m_VrPath;

	public string OutboundSmtpServer
	{
		get
		{
			SPOutboundMailServiceInstance outboundMailServiceInstance = WebApplication.OutboundMailServiceInstance;
			if (outboundMailServiceInstance != null)
			{
				return outboundMailServiceInstance.Server.Address;
			}
			return null;
		}
	}

	public string MailFromAddress => WebApplication.OutboundMailSenderAddress;

	public string MailReplyToAddress => WebApplication.OutboundMailReplyToAddress;

	public int MailCodePage => WebApplication.OutboundMailCodePage;

	public SPContentDatabaseCollection ContentDatabases => Application.ContentDatabases;

	internal SPVirtualServer(SPIisWebSite iisInstance)
	{
		InitializeIisComponents(iisInstance);
	}

	public SPVirtualServer(SPWebApplication application, SPUrlZone zone)
	{
		SPIisWebSite.LookupByServerComment(application.IisSettings[zone].ServerComment, out var instanceId);
		using (SPIisWebSite iisInstance = new SPIisWebSite(instanceId))
		{
			InitializeIisComponents(iisInstance);
		}
		InitializeApplicationComponents(application, zone);
	}

	internal SPVirtualServer(SPWebApplication application, SPUrlZone zone, SPIisWebSite iisInstance)
	{
		InitializeIisComponents(iisInstance);
		InitializeApplicationComponents(application, zone);
	}

	private void InitializeIisComponents(SPIisWebSite iisInstance)
	{
		m_InstanceId = iisInstance.InstanceId;
		m_Description = iisInstance.ServerComment;
		using (SPIisVirtualDirectory sPIisVirtualDirectory = iisInstance.RootVirtualDirectory)
		{
			if (sPIisVirtualDirectory != null)
			{
				m_ApplicationPoolId = sPIisVirtualDirectory.ApplicationPoolId;
				DirectoryInfo path = sPIisVirtualDirectory.Path;
				if (path != null)
				{
					m_VrPath = path.ToString();
					if (File.Exists(path.ToString() + "\\_vti_pvt\\services.cnf"))
					{
						m_State = SPVirtualServerState.NotAdministrable;
					}
				}
			}
		}
		string text = Uri.UriSchemeHttp;
		if (iisInstance.ServerBindings.Length == 0 && iisInstance.SecureBindings.Length == 0)
		{
			m_State = SPVirtualServerState.NotAdministrable;
			m_Host = Environment.MachineName;
			m_Port = 80;
		}
		else
		{
			string text2 = null;
			if (iisInstance.ServerBindings.Length != 0)
			{
				text2 = iisInstance.ServerBindings[0];
			}
			else
			{
				text2 = iisInstance.SecureBindings[0];
				text = Uri.UriSchemeHttps;
			}
			if (!SPServerBinding.TryParseBinding(text2, out var ipAddress, out var port, out var hostHeader))
			{
				ULS.SendTraceTag(24499139u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The IIS server binding can't be parsed, will use machine name as host and 80 as port, binding: {0}.", text2);
				m_Host = Environment.MachineName;
				m_Port = 80;
			}
			else
			{
				m_Port = port;
				m_Host = hostHeader;
				if (string.IsNullOrEmpty(m_Host))
				{
					m_Host = ipAddress;
				}
				if (string.IsNullOrEmpty(m_Host))
				{
					m_Host = Environment.MachineName;
				}
			}
		}
		m_Uri = new Uri(string.Format(CultureInfo.InstalledUICulture, "{0}://{1}:{2}", new object[3] { text, m_Host, m_Port }));
	}

	internal void InitializeApplicationComponents(SPWebApplication application, SPUrlZone zone)
	{
		Application = application;
		m_Zone = zone;
		m_SiteCollection = new SPSiteCollection(application, zone);
		m_Id = application.Id;
		m_ApplicationPoolId = application.ApplicationPool.Name;
		m_ContentDatabases = application.ContentDatabases;
		m_PresenceEnabled = application.PresenceEnabled;
		m_Uri = application.GetResponseUri(zone);
		m_Version = SPProvisioningAssistant.GetVersionOnIisWebSite(IISInstanceId);
		if (Version == GetCurrentBuildVersion())
		{
			m_State = SPVirtualServerState.Ready;
		}
		else
		{
			m_State = SPVirtualServerState.NeedUpgrade;
		}
	}

	public SPWebTemplateCollection GetWebTemplates(uint LCID)
	{
		string webTemplates;
		using (SPRequest sPRequest = SPFarm.RequestNoAuth)
		{
			webTemplates = sPRequest.GetWebTemplates(LCID, 15);
		}
		SPWebTemplateCollection sPWebTemplateCollection = new SPWebTemplateCollection(webTemplates, LCID);
		SPWebService contentService = SPWebService.ContentService;
		if (contentService == null)
		{
			throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate"));
		}
		foreach (SPPersistedCustomWebTemplate galleryCustomTemplate in contentService.GalleryCustomTemplates)
		{
			if (galleryCustomTemplate.LocaleId == LCID)
			{
				sPWebTemplateCollection.Add(new SPCustomWebTemplate(galleryCustomTemplate));
			}
		}
		SQM.SetDpValue(SQMDP.DATAID_WEBTEMPLATEDEFINITIONS, Convert.ToUInt32(sPWebTemplateCollection.Count));
		return sPWebTemplateCollection;
	}

	public string MakeFullUrl(string strUrl)
	{
		return Application.GetResponseUri(m_Zone, strUrl).ToString();
	}

	public void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage)
	{
		WebApplication.UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage);
	}

	[Obsolete("UpgradeVirtualServer() is a deprecated method")]
	public void UpgradeVirtualServer(bool bForceUpgrade)
	{
		WebApplication.Upgrade();
	}

	private static Version GetCurrentBuildVersion()
	{
		if (s_CurrentBuildVersion == null)
		{
			string pbstrVersion;
			using (SPRequest sPRequest = SPFarm.Request)
			{
				sPRequest.GetSTSVersion(out pbstrVersion);
			}
			s_CurrentBuildVersion = new Version(pbstrVersion);
		}
		return s_CurrentBuildVersion;
	}
}
