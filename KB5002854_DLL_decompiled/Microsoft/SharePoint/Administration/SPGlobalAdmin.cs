using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Security;
using System.Security.Permissions;
using System.ServiceProcess;
using System.Text;
using System.Web.Configuration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Most of the functionality in this class is available in SPFarm or SPWebService.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPGlobalAdmin : IDisposable
{
	public const string RequestFromAdminPort = "Microsoft.SharePoint.AdminPort";

	internal const string WEB_CONFIG_PATH = "config";

	internal const string LAYOUTS_PATH = "Template\\layouts";

	internal const string WPRESOURCES_PATH = "wpresources";

	internal const string ADMIN_PATH = "Template\\admin";

	internal const uint LCID_WILDCARD = 9999u;

	public const int AdminPortMinValue = 1150;

	public const int AdminPortMaxValue = 49151;

	private SPRequest m_Request;

	private SPGlobalConfig m_Config;

	private Version m_StsVersion;

	private Hashtable m_ApplicationPools;

	private SPVirtualServerCollection m_VirtualServers;

	public SPGlobalConfig Config
	{
		get
		{
			if (m_Config == null)
			{
				m_Config = new SPGlobalConfig(this);
			}
			return m_Config;
		}
	}

	public Version Version
	{
		get
		{
			if (m_StsVersion == null)
			{
				Request.GetSTSVersion(out var pbstrVersion);
				m_StsVersion = new Version(pbstrVersion);
			}
			return m_StsVersion;
		}
	}

	internal SPRequest Request
	{
		get
		{
			if (m_Request == null)
			{
				m_Request = SPFarm.Request;
			}
			return m_Request;
		}
	}

	public static CultureInfo ServerCulture => SPGlobal.ServerCulture;

	public bool AllowUnsafeUpdates
	{
		get
		{
			return Request.GetIgnoreCanary();
		}
		set
		{
			SetAllowUnsafeUpdates(value);
		}
	}

	[Obsolete("Use SPWebService.ApplicationPools instead.", false)]
	public IDictionary ApplicationPools
	{
		get
		{
			if (m_ApplicationPools == null)
			{
				m_ApplicationPools = new Hashtable();
				using SPIisService sPIisService = new SPIisService();
				foreach (SPIisApplicationPool applicationPool in sPIisService.ApplicationPools)
				{
					string value = applicationPool.CurrentIdentityType switch
					{
						IdentityType.LocalService => SPResource.GetString("LocalService"), 
						IdentityType.LocalSystem => SPResource.GetString("LocalSystem"), 
						IdentityType.NetworkService => SPResource.GetString("NetworkService"), 
						_ => applicationPool.Username, 
					};
					m_ApplicationPools.Add(applicationPool.Path, value);
				}
			}
			return m_ApplicationPools;
		}
	}

	[Obsolete("Call SPAdministrationWebApplication.Local.GetResponseUri() instead.", false)]
	public Uri AdminPortUrl
	{
		get
		{
			if (SPFarm.Joined)
			{
				return SPAdministrationWebApplication.Local.GetResponseUri(SPUrlZone.Default);
			}
			throw new ArgumentException(SPResource.GetString("OperationInvalidInRemoteFarm"));
		}
	}

	[Obsolete("Call SPAdministrationWebApplication.Local.ApplicationPool.Name instead.", false)]
	public string AdminPortApplicationPoolId => SPAdministrationWebApplication.Local.ApplicationPool.Name;

	[Obsolete("Use SPAdministrationWebApplication.Local.IisSettings instead.", false)]
	public int AdminPortIISInstanceId
	{
		get
		{
			List<SPIisWebSite> localIisWebSites = SPAdministrationWebApplication.Local.GetLocalIisWebSites();
			try
			{
				return localIisWebSites[0].InstanceId;
			}
			finally
			{
				foreach (SPIisWebSite item in localIisWebSites)
				{
					item.Dispose();
				}
			}
		}
	}

	[Obsolete("SPGlobalAdmin.VirtualServers is obsolete.  Use SPWebService.ContentService.WebApplications instead.", false)]
	public SPVirtualServerCollection VirtualServers
	{
		get
		{
			if (m_VirtualServers == null)
			{
				m_VirtualServers = new SPVirtualServerCollection();
			}
			return m_VirtualServers;
		}
	}

	[Obsolete("SPGlobalAdmin.VirtualServers is obsolete.  Use SPWebService.ContentService.WebApplications instead.", false)]
	public string[] VirtualServerNames
	{
		get
		{
			List<string> list = new List<string>();
			SPFarm local = SPFarm.Local;
			if (local != null)
			{
				SPWebService value = local.Services.GetValue<SPWebService>();
				if (value != null)
				{
					foreach (SPWebApplication webApplication in value.WebApplications)
					{
						list.Add(webApplication.Name);
					}
				}
			}
			return list.ToArray();
		}
	}

	[Obsolete("The configuration database should not be accessed directly.", false)]
	public SPConfigDatabase ConfigDatabase
	{
		get
		{
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			if (local == null)
			{
				return null;
			}
			SafeSqlConnectionStringBuilder connectionString = local.ConnectionString;
			return new SPConfigDatabase(connectionString.DataSource, connectionString.InitialCatalog, connectionString.IntegratedSecurity, connectionString.UserID, connectionString.Password, Version);
		}
	}

	[Obsolete("The configuration database should not be accessed directly.", false)]
	public string ConfigDatabaseServer => ConfigDatabase?.Server;

	[Obsolete("The configuration database should not be accessed directly.", false)]
	public string ConfigDatabaseName => ConfigDatabase?.Name;

	[Obsolete("The authentication mode can now vary for each database.  A database will use NT authentication if its Username property is null.", false)]
	public bool UseNtAuthenticationForDatabase
	{
		get
		{
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			if (local == null)
			{
				return true;
			}
			return local.Username == null;
		}
	}

	[Obsolete("The configuration database should not be accessed directly.", false)]
	public string ConfigDatabaseUser => ConfigDatabase?.UserName;

	internal SqlSession ConfigurationDatabaseSqlSession => SPConfigurationDatabase.Local.SqlSession;

	[Obsolete("Use SPWebService.AdministrationService.UsageSettings instead.", false)]
	public SPUsageSettings UsageSettings => SPWebService.AdministrationService.UsageSettings;

	[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
	public string OutboundSmtpServer
	{
		get
		{
			SPOutboundMailServiceInstance outboundMailServiceInstance = SPAdministrationWebApplication.Local.OutboundMailServiceInstance;
			if (outboundMailServiceInstance != null)
			{
				return outboundMailServiceInstance.Server.Address;
			}
			return null;
		}
	}

	[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
	public string MailFromAddress => SPAdministrationWebApplication.Local.OutboundMailSenderAddress;

	[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
	public string MailReplyToAddress => SPAdministrationWebApplication.Local.OutboundMailReplyToAddress;

	[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
	internal int OutboundMailPort => SPAdministrationWebApplication.Local.OutboundMailPort;

	[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
	internal bool? OutboundMailEnableSsl => SPAdministrationWebApplication.Local.OutboundMailEnableSsl;

	[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
	public int MailCodePage => SPAdministrationWebApplication.Local.OutboundMailCodePage;

	[Obsolete("Include a FormDigest control instead.")]
	public string AdminFormDigest
	{
		get
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			SPStringCallback sPStringCallback = new SPStringCallback();
			if (null == local || local.Sites.Count < 1)
			{
				throw new ArgumentException();
			}
			Request.RenderFormDigest(local.Sites[0].Url, (ISPDataCallback)(object)sPStringCallback);
			return sPStringCallback.StringResult;
		}
	}

	[Obsolete("Use SPWebService.ContentService.CreateActiveDirectoryAccounts instead.", false)]
	public bool AccountCreationModeEnabled => SPWebService.ContentService.CreateActiveDirectoryAccounts;

	[Obsolete("Use SPLanguageSettings.GetGlobalInstalledLanguages instead.", false)]
	public SPLanguageCollection InstalledLanguages => SPLanguageSettings.GetInstalledLanguages(Request, null, 15, 0u);

	[Obsolete("Use SPRegionalSettings.GlobalServerLanguage instead.", false)]
	public SPLanguage ServerLanguage => SPRegionalSettings.GetServerLanguage(Request, null, 0u);

	[Obsolete("Use SPRegionalSettings.TimeZones instead.", false)]
	public SPTimeZoneCollection TimeZones
	{
		get
		{
			object[,] regionalOptions = SPRegionalSettings.GetRegionalOptions(Request, null, SPRegionalSettingsType.TimeZones, 0u);
			return new SPTimeZoneCollection(regionalOptions);
		}
	}

	[Obsolete("Use Microsoft.SharePoint.SPSite.HostHeaderIsSiteName instead.", false)]
	public bool UseHostHeaderAsSiteName => false;

	[SharePointPermission(SecurityAction.LinkDemand, UnsafeSaveOnGet = true)]
	private void SetAllowUnsafeUpdates(bool allowUnsafeUpdates)
	{
		Request.SetIgnoreCanary(allowUnsafeUpdates);
	}

	public void CheckVirtualServerState(SPVirtualServerState nState)
	{
		switch (nState)
		{
		case SPVirtualServerState.NotAdministrable:
			throw new SPException(SPResource.GetString("VirtualServerNotAdministrable"));
		case SPVirtualServerState.NotNTFS:
			throw new SPException(SPResource.GetString("VirtualServerNotNTFS"));
		}
	}

	[Obsolete("OpenVirtualServer is obsolete.  Use SPWebApplication.Lookup() instead.", false)]
	public SPVirtualServer OpenVirtualServer(Uri uri)
	{
		SPWebApplication sPWebApplication = SPWebApplication.Lookup(uri);
		int instanceId = 0;
		bool flag = false;
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				SPIisWebSite.Lookup(uri, out instanceId);
				if (sPWebApplication != null)
				{
					List<SPIisWebSite> localIisWebSites = sPWebApplication.GetLocalIisWebSites();
					flag = localIisWebSites.Count != 0;
					foreach (SPIisWebSite item in localIisWebSites)
					{
						item.Dispose();
					}
				}
			}
		}
		catch
		{
			throw;
		}
		if (!flag)
		{
			if (instanceId != 0)
			{
				using (SPIisWebSite iisInstance = new SPIisWebSite(instanceId))
				{
					return new SPVirtualServer(iisInstance);
				}
			}
			return null;
		}
		SPUrlZone zone = sPWebApplication.AlternateUrls[SPAlternateUrl.Canonicalize(uri)]?.UrlZone ?? SPUrlZone.Default;
		using SPIisWebSite iisInstance2 = new SPIisWebSite(instanceId);
		return new SPVirtualServer(sPWebApplication, zone, iisInstance2);
	}

	[Obsolete("SPGlobalAdmin.ExtendVirtualServer is obsolete.  To create a new Web application, use the SPWebApplicationBuilder class.", false)]
	public SPVirtualServer ExtendVirtualServer(string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword, Uri uri, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword)
	{
		return ExtendVirtualServer(strDatabaseServer, strDatabaseName, strUserName, strPassword, uri, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, strAppPoolPassword, bAllowAnonymous: false, bEnsureNTLM: true);
	}

	[Obsolete("SPGlobalAdmin.ExtendVirtualServer is obsolete.  To create a new Web application, use the SPWebApplicationBuilder class.", false)]
	public SPVirtualServer ExtendVirtualServer(string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword, Uri uri, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword, bool bAllowAnonymous, bool bEnsureNTLM)
	{
		return ExtendVirtualServerCore(bCreateContentDatabase: true, strDatabaseServer, strDatabaseName, strUserName, strPassword, uri, null, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, SPSecureString.FromString(strAppPoolPassword), bAllowAnonymous, Guid.NewGuid(), bEnsureNTLM, bindHostHeaderInIis: false);
	}

	[Obsolete("SPGlobalAdmin.ExtendVirtualServer is obsolete.  To create a new Web application, use the SPWebApplicationBuilder class.", false)]
	public SPVirtualServer ExtendVirtualServer(Uri uri, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword)
	{
		return ExtendVirtualServer(uri, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, strAppPoolPassword, bAllowAnonymous: false, bEnsureNTLM: true);
	}

	[Obsolete("SPGlobalAdmin.ExtendVirtualServer is obsolete.  To create a new Web application, use the SPWebApplicationBuilder class.", false)]
	public SPVirtualServer ExtendVirtualServer(Uri uri, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword, bool bAllowAnonymous, bool bEnsureNTLM)
	{
		return ExtendVirtualServerCore(bCreateContentDatabase: false, null, null, null, null, uri, null, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, SPSecureString.FromString(strAppPoolPassword), bAllowAnonymous, Guid.NewGuid(), bEnsureNTLM, bindHostHeaderInIis: false);
	}

	internal SPVirtualServer ExtendVirtualServerCore(bool bCreateContentDatabase, string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword, Uri uri, string strIisWebSiteName, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, SecureString sstrAppPoolPassword, bool bAllowAnonymous, Guid webAppId, bool bEnsureNTLM, bool bindHostHeaderInIis)
	{
		return ExtendVirtualServerCore(bCreateContentDatabase, bUseClaimsAuthentication: false, strDatabaseServer, strDatabaseName, strUserName, strPassword, uri, strIisWebSiteName, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, sstrAppPoolPassword, bAllowAnonymous, webAppId, bEnsureNTLM, bindHostHeaderInIis);
	}

	internal SPVirtualServer ExtendVirtualServerCore(bool bCreateContentDatabase, bool bUseClaimsAuthentication, string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword, Uri uri, string strIisWebSiteName, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, SecureString sstrAppPoolPassword, bool bAllowAnonymous, Guid webAppId, bool bEnsureNTLM, bool bindHostHeaderInIis)
	{
		DirectoryInfo iisRootDirectory = null;
		string text = (bindHostHeaderInIis ? uri.Host : string.Empty);
		StringBuilder stringBuilder = new StringBuilder();
		if (strIisWebSiteName != null)
		{
			stringBuilder.Append(strIisWebSiteName);
			try
			{
				if (SPIisWebSite.LookupByServerComment(strIisWebSiteName, out var instanceId))
				{
					using SPIisWebSite sPIisWebSite = new SPIisWebSite(instanceId);
					iisRootDirectory = sPIisWebSite.GetRootVirtualDirectoryPhysicalPath();
				}
			}
			catch
			{
			}
		}
		else
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, SPConstants.SharePointDefaultWebAppName, new object[2]
			{
				string.IsNullOrEmpty(text) ? string.Empty : text,
				uri.Port
			}));
		}
		SPWebApplication sPWebApplication = SPWebApplication.CreateDefaultInstance(SPWebService.ContentService, webAppId, strAppPoolId, bConfigurableAppPoolAccount ? IdentityType.SpecificUser : IdentityType.NetworkService, strAppPoolUserName, sstrAppPoolPassword, stringBuilder.ToString(), uri.Scheme == Uri.UriSchemeHttps, text, uri.Port, bAllowAnonymous, iisRootDirectory, uri, bEnsureNTLM, bCreateContentDatabase, strDatabaseServer, strDatabaseName, strUserName, strPassword, null, autoActivateFeatures: true);
		if (bUseClaimsAuthentication)
		{
			sPWebApplication.UseClaimsAuthentication = true;
			sPWebApplication.Update();
		}
		sPWebApplication.Provision();
		if (SPFarm.Local.TimerService.Instances.Count > 1)
		{
			SPWebApplicationProvisioningJobDefinition sPWebApplicationProvisioningJobDefinition = new SPWebApplicationProvisioningJobDefinition(sPWebApplication);
			sPWebApplicationProvisioningJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			sPWebApplicationProvisioningJobDefinition.Update();
		}
		return new SPVirtualServer(sPWebApplication, SPUrlZone.Default);
	}

	[Obsolete("To extend a web application to a new iis web site, add a new entry to SPWebApplication.IisSettings.  Duplicating IIS Web Sites on other machines in the farm is now handled automattically.", false)]
	public SPVirtualServer ExtendVirtualServerInWebFarm(Uri uri, string strVirtualServerName, bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword)
	{
		return ExtendVirtualServerInWebFarm(uri, strVirtualServerName, bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, strAppPoolPassword, bAllowAnonymous: false, bEnsureNTLM: false);
	}

	[Obsolete("To extend a web application to a new iis web site, add a new entry to SPWebApplication.IisSettings.  Duplicating IIS Web Sites on other machines in the farm is now handled automattically.", false)]
	public SPVirtualServer ExtendVirtualServerInWebFarm(Uri uri, string virtualServerName, bool bCreateNewAppPool, string appPoolId, bool bConfigurableAppPoolAccount, string appPoolUserName, string appPoolPassword, bool bAllowAnonymous, bool bEnsureNTLM)
	{
		SPWebApplication value = SPWebService.ContentService.WebApplications.GetValue<SPWebApplication>(virtualServerName);
		if (value == null)
		{
			throw new ArgumentException(SPResource.GetString("ApplicationNotFound", virtualServerName));
		}
		SPUrlZone zone = SPUrlZone.Default;
		bool flag = true;
		bool flag2 = SPUtilityInternal.StsCompareStrings(uri.Scheme, Uri.UriSchemeHttps);
		foreach (KeyValuePair<SPUrlZone, SPIisSettings> iisSetting in value.IisSettings)
		{
			SPUrlZone key = iisSetting.Key;
			SPIisSettings value2 = iisSetting.Value;
			if (!flag2)
			{
				foreach (SPServerBinding serverBinding in value2.ServerBindings)
				{
					if (serverBinding.Port == uri.Port)
					{
						zone = key;
						flag = false;
						break;
					}
				}
			}
			else
			{
				foreach (SPSecureBinding secureBinding in value2.SecureBindings)
				{
					if (secureBinding.Port == uri.Port)
					{
						zone = key;
						flag = false;
						break;
					}
				}
			}
			if (!flag)
			{
				break;
			}
		}
		if (flag)
		{
			bool flag3 = false;
			foreach (SPUrlZone value3 in Enum.GetValues(typeof(SPUrlZone)))
			{
				if (!value.IisSettings.ContainsKey(value3))
				{
					flag3 = true;
					zone = value3;
					break;
				}
			}
			if (!flag3)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotFindUnusedUrlZone"));
			}
		}
		return ExtendVirtualServerInWebFarm(uri, virtualServerName, zone, bAllowAnonymous, bEnsureNTLM);
	}

	[Obsolete("To extend a web application to a new iis web site, add a new entry to SPWebApplication.IisSettings.  Duplicating IIS Web Sites on other machines in the farm is now handled automattically.", false)]
	public SPVirtualServer ExtendVirtualServerInWebFarm(Uri uri, string virtualServerName, SPUrlZone zone, bool bAllowAnonymous, bool bEnsureNTLM)
	{
		SPWebApplication value = SPWebService.ContentService.WebApplications.GetValue<SPWebApplication>(virtualServerName);
		if (value == null)
		{
			throw new ArgumentException(SPResource.GetString("ApplicationNotFound", virtualServerName));
		}
		if (!value.IisSettings.ContainsKey(zone))
		{
			SPIisSettings value2;
			if (SPIisWebSite.Lookup(uri, out var instanceId))
			{
				using SPIisWebSite sPIisWebSite = new SPIisWebSite(instanceId);
				string serverComment = sPIisWebSite.ServerComment;
				value2 = value.CreateIisSettingsObject(serverComment, SPUtilityInternal.StsCompareStrings(uri.Scheme, Uri.UriSchemeHttps), string.Empty, uri.Port, bAllowAnonymous, bEnsureNTLM, sPIisWebSite.GetRootVirtualDirectoryPhysicalPath(), value.Farm);
			}
			else
			{
				string serverComment = string.Format(CultureInfo.InvariantCulture, SPConstants.SharePointDefaultWebAppName, new object[2]
				{
					string.Empty,
					uri.Port
				});
				value2 = value.CreateIisSettingsObject(serverComment, SPUtilityInternal.StsCompareStrings(uri.Scheme, Uri.UriSchemeHttps), string.Empty, uri.Port, bAllowAnonymous, bEnsureNTLM, null, value.Farm);
			}
			value.IisSettings.Add(zone, value2);
			value.AlternateUrls.SetResponseUrl(new SPAlternateUrl(uri, zone));
			value.AlternateUrls.Update();
			value.Update();
		}
		else
		{
			string serverComment = value.IisSettings[zone].ServerComment;
		}
		value.Provision();
		if (SPFarm.Local.TimerService.Instances.Count > 1)
		{
			SPWebApplicationProvisioningJobDefinition sPWebApplicationProvisioningJobDefinition = new SPWebApplicationProvisioningJobDefinition(value);
			sPWebApplicationProvisioningJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			sPWebApplicationProvisioningJobDefinition.Update();
		}
		return new SPVirtualServer(value, zone);
	}

	[Obsolete("To remove SharePoint from an IIS Web Site, remove the IISSettings object from the Web application that the site is serving, and call SPWebApplication.Unprovision().", false)]
	public void UnextendVirtualServer(Uri uri, bool bDropContentDB)
	{
		UnextendVirtualServer(uri, bDropContentDB, bDropIisSites: false);
	}

	internal void UnextendVirtualServer(Uri uri, bool bDropContentDB, bool bDropIisSites)
	{
		if (!SPIisWebSite.Lookup(uri, out var instanceId))
		{
			throw new ArgumentException(SPResource.GetString("IIsWebSiteNotFound", uri.ToString()));
		}
		SPWebApplication sPWebApplication = SPWebApplication.Lookup(uri);
		if (sPWebApplication == null)
		{
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", uri.ToString()));
		}
		SPUrlZone urlZone = sPWebApplication.AlternateUrls[SPAlternateUrl.Canonicalize(uri)].UrlZone;
		SPVirtualServer sPVirtualServer;
		using (SPIisWebSite iisInstance = new SPIisWebSite(instanceId))
		{
			sPVirtualServer = new SPVirtualServer(iisInstance);
		}
		sPVirtualServer.InitializeApplicationComponents(sPWebApplication, urlZone);
		UnextendVirtualServer(sPVirtualServer, bDropContentDB, bDropIisSites);
	}

	[Obsolete("To remove SharePoint from an IIS Web Site, remove the IISSettings object from the Web application that the site is serving, and call SPWebApplication.Unprovision().", false)]
	public void UnextendVirtualServer(SPVirtualServer vs, bool bDropContentDB)
	{
		UnextendVirtualServer(vs, bDropContentDB, bDropIisSites: false);
	}

	internal void UnextendVirtualServer(SPVirtualServer vs, bool bDropContentDB, bool bDropIisSites)
	{
		if (vs.State != SPVirtualServerState.Ready)
		{
			return;
		}
		SPWebApplication webApplication = vs.WebApplication;
		if (webApplication.IisSettings.Count > 0 && webApplication.IisSettings.TryGetValue(vs.Zone, out var value))
		{
			string[] serverComments = new string[1] { value.ServerComment };
			string[] vdirs = new string[1] { value.Path.ToString() };
			bool flag = webApplication.IisSettings.Count == 1;
			SPWebApplication.UnprovisionIisWebSites(bDropIisSites, serverComments, webApplication.ApplicationPool.Name);
			SPSolution.RetractSolutions(webApplication.Farm, webApplication.Id, vdirs, serverComments, flag);
			if (SPFarm.Local.TimerService.Instances.Count > 1)
			{
				SPIisWebsiteUnprovisioningJobDefinition sPIisWebsiteUnprovisioningJobDefinition = new SPIisWebsiteUnprovisioningJobDefinition(bDropIisSites, serverComments, webApplication.ApplicationPool.Name, vdirs, webApplication.Id, flag);
				sPIisWebsiteUnprovisioningJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
				sPIisWebsiteUnprovisioningJobDefinition.Update();
			}
			webApplication.IisSettings.Remove(vs.Zone);
			if (vs.Zone != SPUrlZone.Default)
			{
				webApplication.AlternateUrls.UnsetResponseUrl(vs.Zone);
				webApplication.AlternateUrls.Update();
			}
			webApplication.Update();
		}
		if (!bDropContentDB)
		{
			return;
		}
		foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
		{
			contentDatabase.Unprovision();
		}
		webApplication.Delete();
	}

	[Obsolete("The Administration Web application is now created at the same time as the server farm.  To provision the central administration site on a server, enable the central administration web service instance.", false)]
	public Uri CreateAdminVirtualServer(bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword)
	{
		Log(7, "Creating admin virtual server.");
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminVSCreatedInNullFarm"));
		}
		SPServer local = SPServer.Local;
		foreach (SPServiceInstance serviceInstance in local.ServiceInstances)
		{
			if (serviceInstance.Service.Id == SPWebService.AdministrationService.Id)
			{
				serviceInstance.Provision();
				break;
			}
		}
		return SPAdministrationWebApplication.Local.GetResponseUri(SPUrlZone.Default);
	}

	internal static int GenerateRandomPort()
	{
		return GenerateRandomPort(0);
	}

	internal static int GenerateRandomPort(int initialValue)
	{
		using ServiceController serviceController = new ServiceController("W3SVC");
		ServiceControllerStatus status = serviceController.Status;
		if (serviceController.Status != ServiceControllerStatus.Running)
		{
			try
			{
				serviceController.Start();
			}
			catch (Exception)
			{
			}
		}
		string machineName = Environment.MachineName;
		bool flag = false;
		int i = 0;
		Random random = new Random();
		int num = initialValue;
		if (initialValue == 0)
		{
			num = random.Next(1150, 49151);
		}
		for (; i < 48001; i++)
		{
			if (flag)
			{
				break;
			}
			try
			{
				using (new TcpClient(machineName, num))
				{
				}
			}
			catch (Exception)
			{
				flag = true;
			}
			if (!flag)
			{
				num = random.Next(1150, 49151);
			}
		}
		if (!flag)
		{
			throw new SPException(SPResource.GetString("CantFindUnusedPort"));
		}
		if (status == ServiceControllerStatus.Stopped)
		{
			try
			{
				serviceController.Stop();
			}
			catch (Exception)
			{
			}
		}
		return num;
	}

	[Obsolete("To change the port of the administration site, update the SPIisSettings associated with SPAdministrationWebApplication.Local and call SPWebApplication.Provision().", false)]
	public void SetAdminPort(int nPort, bool bSsl)
	{
		SetAdminPort(nPort, bSsl, bCreateJob: true);
	}

	internal void SetAdminPort(int nPort, bool bSsl, bool bCreateJob)
	{
		if (!SPFarm.Joined)
		{
			throw new InvalidOperationException(SPResource.GetString("OperationInvalidInRemoteFarm"));
		}
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		SPIisSettings sPIisSettings = local.IisSettings[SPUrlZone.Default];
		if (bSsl)
		{
			SPSecureBinding sPSecureBinding;
			if (sPIisSettings.SecureBindings.Count == 0)
			{
				sPSecureBinding = new SPSecureBinding();
				sPIisSettings.SecureBindings.Add(sPSecureBinding);
			}
			else
			{
				sPSecureBinding = sPIisSettings.SecureBindings[0];
			}
			sPSecureBinding.Port = nPort;
			sPIisSettings.ServerBindings.Clear();
		}
		else
		{
			SPServerBinding sPServerBinding;
			if (sPIisSettings.ServerBindings.Count == 0)
			{
				sPServerBinding = new SPServerBinding();
				sPIisSettings.ServerBindings.Add(sPServerBinding);
			}
			else
			{
				sPServerBinding = sPIisSettings.ServerBindings[0];
			}
			sPServerBinding.Port = nPort;
			sPIisSettings.SecureBindings.Clear();
		}
		SPAlternateUrlCollection alternateUrls = local.AlternateUrls;
		UriBuilder uriBuilder = new UriBuilder(alternateUrls.GetResponseUrl(SPUrlZone.Default).Uri);
		uriBuilder.Port = nPort;
		uriBuilder.Host = Environment.MachineName;
		if (bSsl)
		{
			uriBuilder.Scheme = Uri.UriSchemeHttps;
		}
		else
		{
			uriBuilder.Scheme = Uri.UriSchemeHttp;
		}
		alternateUrls.SetResponseUrl(new SPAlternateUrl(uriBuilder.Uri, SPUrlZone.Default));
		alternateUrls.Update();
		local.Update();
		local.Provision();
		if (bCreateJob && SPFarm.Local.TimerService.Instances.Count > 1)
		{
			SPWebApplicationProvisioningJobDefinition sPWebApplicationProvisioningJobDefinition = new SPWebApplicationProvisioningJobDefinition(local);
			sPWebApplicationProvisioningJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			sPWebApplicationProvisioningJobDefinition.Update();
		}
	}

	[Obsolete("Use SPAdministrationWebApplication.Local to change this setting.", false)]
	public void SetAdminPortAppPool(bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword)
	{
		SetAdminPortAppPool(bCreateNewAppPool, strAppPoolId, bConfigurableAppPoolAccount, strAppPoolUserName, strAppPoolPassword, IdentityType.SpecificUser, bDeployPool: true, bProvision: true);
	}

	internal void SetAdminPortAppPool(bool bCreateNewAppPool, string strAppPoolId, bool bConfigurableAppPoolAccount, string strAppPoolUserName, string strAppPoolPassword, IdentityType identity, bool bDeployPool, bool bProvision)
	{
		Log(7, "Changing admin virtual server's application pool");
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		SPWebService administrationService = SPWebService.AdministrationService;
		SPApplicationPool applicationPool = local.ApplicationPool;
		SPApplicationPool sPApplicationPool = new SPApplicationPool(strAppPoolId, administrationService);
		using (SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(strAppPoolId))
		{
			if (bCreateNewAppPool && sPIisApplicationPool.Exists)
			{
				throw new SPDuplicateObjectException(sPApplicationPool);
			}
			if (!bCreateNewAppPool && !sPIisApplicationPool.Exists)
			{
				throw new SPException(SPResource.GetString("AppPoolDoesNotExist", strAppPoolId));
			}
		}
		SPApplicationPool sPApplicationPool2 = administrationService.ApplicationPools.Ensure(sPApplicationPool);
		if (bConfigurableAppPoolAccount)
		{
			sPApplicationPool2.CurrentIdentityType = identity;
			sPApplicationPool2.Username = strAppPoolUserName;
			sPApplicationPool2.SecurePassword = SPSecureString.FromString(strAppPoolPassword);
		}
		sPApplicationPool2.Update();
		SPServer.AddMemberToLocalAdministrationWorkerProcessGroup(sPApplicationPool2.Username);
		SPServer.SetMemberInLocalFarmAdministrationGroup(sPApplicationPool2.Username);
		local.ApplicationPool = sPApplicationPool2;
		local.Update();
		if (bDeployPool)
		{
			local.ApplicationPool.Deploy();
		}
		if (bCreateNewAppPool && applicationPool.Id != sPApplicationPool2.Id)
		{
			applicationPool.Delete();
			applicationPool.Recycle();
		}
		if (bProvision)
		{
			local.Provision();
			if (SPFarm.Local.TimerService.Instances.Count > 1)
			{
				SPWebApplicationProvisioningJobDefinition sPWebApplicationProvisioningJobDefinition = new SPWebApplicationProvisioningJobDefinition(local);
				sPWebApplicationProvisioningJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
				sPWebApplicationProvisioningJobDefinition.Update();
			}
		}
	}

	[Obsolete("DeleteAdminVirtualServer is obsolete.  Call SPWebServiceInstance.LocalAdministration.Unprovision() instead.", false)]
	public void DeleteAdminVirtualServer()
	{
		SPWebServiceInstance localAdministration = SPWebServiceInstance.LocalAdministration;
		if (localAdministration != null)
		{
			localAdministration.Unprovision();
		}
	}

	[Obsolete("Use SPFarm.Create instead.")]
	public SPConfigDatabase CreateConfigDatabase(string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword)
	{
		throw new NotSupportedException();
	}

	[Obsolete("Use SPFarm.Create instead.")]
	public SPConfigDatabase CreateConfigDatabase(string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword, bool bHostHeaderAsSiteName, bool bIsADMode, string strADDomain, string strADOU)
	{
		throw new NotSupportedException();
	}

	[Obsolete("UpgradeApplication() is a deprecated method")]
	public void UpgradeApplication()
	{
		UpgradeConfigDB(bForceUpgrade: false);
	}

	[Obsolete("UpgradeConfigDB() is a deprecated method")]
	public void UpgradeConfigDB()
	{
		UpgradeConfigDB(bForceUpgrade: false);
	}

	[Obsolete("UpgradeConfigDB() is a deprecated method")]
	public void UpgradeConfigDB(bool bForceUpgrade)
	{
	}

	[Obsolete("Use SPFarm.Join() instead.")]
	public SPConfigDatabase UpdateConfigDatabaseConnection(string strDatabaseServer, string strDatabaseName, string strUserName, string strPassword)
	{
		throw new NotSupportedException();
	}

	[Obsolete("Use SPFarm.UnJoin()instead.", false)]
	public void DeleteConfigDB()
	{
		SPConfigurationDatabase local = SPConfigurationDatabase.Local;
		if (local != null)
		{
			local.Farm.Unjoin();
			local.Delete();
		}
	}

	[Obsolete("This method is no longer necessary.", false)]
	public void RegisterASPNETClient()
	{
		SPProvisioningAssistant.RegisterAspNetClientFiles();
	}

	[Obsolete("Call SPWindowsServiceInstance.Provision().", false)]
	public void StartDBService(string strDatabaseServer)
	{
		string instanceFromServerName = SPSqlConnectionString.GetInstanceFromServerName(strDatabaseServer);
		if (instanceFromServerName != null && !(instanceFromServerName == string.Empty))
		{
			string text = $"MSSQL${instanceFromServerName}";
			SPWindowsServiceInstance.Enable(text, autoStart: true);
			SPAdvApi32.StartService(text);
		}
	}

	[Obsolete("Call SPWindowsServiceInstance.Provision().", false)]
	public void StartTimerService()
	{
		SPTimerServiceInstance.Local.Start();
	}

	internal TraceSeverity SPLogSeverityToULSTraceSeverity(SPLogSeverity severity)
	{
		if (severity <= SPLogSeverity.Error)
		{
			return TraceSeverity.Unexpected;
		}
		if (severity <= SPLogSeverity.Warning)
		{
			return TraceSeverity.Monitorable;
		}
		if (severity <= SPLogSeverity.Infrequent)
		{
			return TraceSeverity.High;
		}
		if (severity <= SPLogSeverity.Common)
		{
			return TraceSeverity.Medium;
		}
		return TraceSeverity.Verbose;
	}

	[Obsolete("Use the SPDiagnosticsService.SetAll(TraceSeverity) api instead.", false)]
	public void SetLogThreshold(int iThreshold)
	{
		Request.LogHelper((SPREQUEST_LOGHELPER_ENUM)1, iThreshold, null);
		if (!(SPDiagnosticsService.Local == null))
		{
			IDiagnosticsManager local = SPDiagnosticsService.Local;
			if (local != null)
			{
				local.SetAll(SPLogSeverityToULSTraceSeverity((SPLogSeverity)iThreshold));
				local.Update();
			}
		}
	}

	[Obsolete("This method is obsolete.", false)]
	public void Log(int iSeverity, string strMessage)
	{
		Request.LogHelper((SPREQUEST_LOGHELPER_ENUM)0, iSeverity, strMessage);
	}

	[Obsolete("Web Templates are now accessed via SPWebService.", false)]
	public string ListCustomGlobalWebTemplates(uint lcid)
	{
		SPWebService contentService = SPWebService.ContentService;
		if (contentService == null)
		{
			throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate"));
		}
		StringBuilder stringBuilder = new StringBuilder(contentService.GalleryCustomTemplates.Count * 40);
		foreach (SPPersistedCustomWebTemplate galleryCustomTemplate in contentService.GalleryCustomTemplates)
		{
			if (lcid == 9999 || lcid == galleryCustomTemplate.LocaleId)
			{
				stringBuilder.Append(galleryCustomTemplate.ToString());
			}
		}
		return stringBuilder.ToString();
	}

	[Obsolete("Web Templates are now accessed via SPWebService.", false)]
	public void AddCustomGlobalWebTemplate(string strFwp, string strTitle, string strDescription)
	{
		int TemplateID = -1;
		uint lang = 0u;
		try
		{
			Request.GetInfoFromCabinet(strFwp, out lang, out TemplateID);
		}
		catch (SPException)
		{
			throw new SPException(SPResource.GetString("CannotParseWebTemplateFile", strFwp));
		}
		SPWebService contentService = SPWebService.ContentService;
		if (contentService == null)
		{
			throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate"));
		}
		contentService.GalleryCustomTemplates.Add(new SPPersistedCustomWebTemplate(contentService, contentService.m_GalleryCustomTemplateRefCount++, TemplateID, strTitle, strDescription, strFwp, lang));
		contentService.Update();
	}

	[Obsolete("Web Templates are now accessed via SPWebService.", false)]
	public void DeleteCustomGlobalWebTemplate(string strTitle, uint lcid)
	{
		SPWebService contentService = SPWebService.ContentService;
		if (contentService == null)
		{
			throw new SPException(SPResource.GetString("DoesNotSupportWebTemplate"));
		}
		ArrayList arrayList = new ArrayList();
		foreach (SPPersistedCustomWebTemplate galleryCustomTemplate in contentService.GalleryCustomTemplates)
		{
			if ((lcid == 9999 || lcid == galleryCustomTemplate.LocaleId) && SPUtility.StsCompareStrings(galleryCustomTemplate.Title, strTitle))
			{
				arrayList.Add(galleryCustomTemplate.Id);
			}
		}
		if (arrayList.Count == 0)
		{
			throw new SPException(SPResource.GetString("NoWebTemplatesDeleted", strTitle));
		}
		foreach (Guid item in arrayList)
		{
			contentService.GalleryCustomTemplates.Remove(item);
		}
	}

	[Obsolete("Use the SPSolution objects instead.", false)]
	public string EnumWPPacks(string strName, string strUrl, bool bEntireFarm)
	{
		SPSolutionCollection solutions = SPFarm.Local.Solutions;
		StringBuilder stringBuilder = new StringBuilder(1024);
		SPWebApplication webapp = null;
		SPUrlZone zone = SPUrlZone.Default;
		if (strUrl != null && strUrl.Length > 0)
		{
			webapp = WebApplicationFromUrl(strUrl);
			Uri uri = new Uri(strUrl);
			SPAlternateUrl sPAlternateUrl = SPAlternateUrl.Lookup(uri);
			if (sPAlternateUrl != null)
			{
				zone = sPAlternateUrl.UrlZone;
			}
		}
		if (strName != null && strName.Length > 0)
		{
			SPSolution sPSolution = solutions[strName];
			if (sPSolution == null)
			{
				throw new SPException(SPResource.GetString("SolutionNotInStore", strName));
			}
			if (!sPSolution.IsWebPartPackage)
			{
				throw new SPException(SPResource.GetString("SolutionUseDisplaySolution"));
			}
			foreach (SPSolutionLanguagePack languagePack in sPSolution.LanguagePacks)
			{
				stringBuilder.Append(EnumWPLangPack(sPSolution.Name, languagePack, webapp, zone, bEntireFarm));
			}
		}
		else
		{
			foreach (SPSolution item in solutions)
			{
				if (!item.IsWebPartPackage)
				{
					continue;
				}
				foreach (SPSolutionLanguagePack languagePack2 in item.LanguagePacks)
				{
					stringBuilder.Append(EnumWPLangPack(item.Name, languagePack2, webapp, zone, bEntireFarm));
				}
			}
		}
		return stringBuilder.ToString();
	}

	[Obsolete("Use the SPSolution objects instead.", false)]
	private string EnumWPLangPack(string wppackName, SPSolutionLanguagePack langpack, SPWebApplication webapp, SPUrlZone zone, bool bEntireFarm)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		if (langpack.LocaleId != 0)
		{
			wppackName = wppackName + "/" + Convert.ToString(langpack.LocaleId, CultureInfo.InvariantCulture);
		}
		if (webapp != null)
		{
			string empty = string.Empty;
			SPSolutionLanguagePack.DeploymentConfig deploymentConfig = langpack.DeploymentConfigs[webapp.Id.ToString()];
			if (deploymentConfig == null)
			{
				return string.Empty;
			}
			empty = string.Concat(wppackName, ", ", webapp.GetResponseUri(zone), "\n");
			if (bEntireFarm)
			{
				foreach (Guid serverId in deploymentConfig.ServerIds)
				{
					SPServer sPServer = (SPServer)SPFarm.Local.GetObject(serverId);
					stringBuilder.Append(sPServer.Name + ", ");
					stringBuilder.Append(empty);
				}
			}
			else
			{
				stringBuilder.Append(empty);
			}
		}
		else
		{
			string empty2 = string.Empty;
			if (langpack.DeploymentConfigs.Count == 0)
			{
				string text = SPResource.GetString("WppackNotDeployed");
				return wppackName + ", " + text + "\n";
			}
			foreach (SPSolutionLanguagePack.DeploymentConfig deploymentConfig2 in langpack.DeploymentConfigs)
			{
				Guid id = new Guid(deploymentConfig2.Name);
				SPWebApplication sPWebApplication = langpack.Farm.GetObject(id) as SPWebApplication;
				if (!(sPWebApplication != null))
				{
					continue;
				}
				empty2 = string.Concat(wppackName, ", ", sPWebApplication.GetResponseUri(zone), "\n");
				if (bEntireFarm)
				{
					foreach (Guid serverId2 in deploymentConfig2.ServerIds)
					{
						stringBuilder.Append(serverId2.ToString() + ", ");
						stringBuilder.Append(empty2);
					}
				}
				else
				{
					stringBuilder.Append(empty2);
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal static SPWebApplication WebApplicationFromUrl(string url)
	{
		if (url.IndexOf('\\') >= 0)
		{
			throw new SPException(SPResource.GetString("InvalidUrl", url));
		}
		Uri uri;
		try
		{
			uri = new Uri(url);
		}
		catch (Exception innerEx)
		{
			throw new SPException(SPResource.GetString("InvalidUrl", url), innerEx);
		}
		if (uri.Fragment.Length > 0 || uri.Query.Length > 0)
		{
			throw new UriFormatException();
		}
		SPWebApplication sPWebApplication = SPWebApplication.Lookup(uri);
		if (sPWebApplication == null)
		{
			throw new FileNotFoundException(SPResource.GetString("WebApplicationLookupFailed", url));
		}
		if (!SPSolution.IsWebApplicationReady(sPWebApplication))
		{
			throw new SPException(SPResource.GetString("SolutionNeedsWssWebApplication", sPWebApplication.GetResponseUri(SPUrlZone.Default).ToString()));
		}
		return sPWebApplication;
	}

	internal static Collection<SPWebApplication> ListWebApplicationsFromUrl(string url)
	{
		Collection<SPWebApplication> collection = new Collection<SPWebApplication>();
		if (url != null)
		{
			collection.Add(WebApplicationFromUrl(url));
		}
		else
		{
			SPWebService contentService = SPWebService.ContentService;
			foreach (SPWebApplication webApplication in contentService.WebApplications)
			{
				if (SPSolution.IsWebApplicationReady(webApplication))
				{
					collection.Add(webApplication);
				}
			}
		}
		return collection;
	}

	[Obsolete("Use the SPSolution objects instead.", false)]
	public int AddWPPack(string strPathname, string strBaseName, uint nLang, string strUrl, bool bGlobalInstall, bool bForce, TextWriter logWriter)
	{
		SPSolutionCollection solutions = SPFarm.Local.Solutions;
		bool flag = false;
		SPSolutionLanguagePack sPSolutionLanguagePack = null;
		if (strPathname != null && strBaseName != null)
		{
			throw new SPException(SPResource.GetString("NoFileAndName"));
		}
		if (strPathname == null && strBaseName == null)
		{
			throw new SPException(SPResource.GetString("OneOfFileAndName"));
		}
		if (nLang != 0 && !bGlobalInstall)
		{
			throw new SPException(SPResource.GetString("WppackLangPacksNeedsGlobalInst"));
		}
		SPSolution sPSolution;
		if (strPathname != null)
		{
			strPathname = strPathname.ToLower();
			string fileName = Path.GetFileName(strPathname);
			sPSolution = solutions[fileName];
			if (sPSolution != null)
			{
				sPSolutionLanguagePack = sPSolution.GetLanguagePack(nLang);
				if (sPSolutionLanguagePack != null)
				{
					if (!sPSolutionLanguagePack.IsWebPartPackage)
					{
						throw new SPException(SPResource.GetString("SolutionUseAddSolution"));
					}
					if (!bForce)
					{
						throw new SPException(SPResource.GetString("PackageAlreadyInstalled"));
					}
					SPFarmSolutionPackage solnPackage = SPSolutionLanguagePack.CreateSolutionPackageFromFile(strPathname);
					sPSolutionLanguagePack.UpdateCabFile(solnPackage, strPathname);
				}
			}
			if (sPSolution == null || sPSolutionLanguagePack == null)
			{
				sPSolution = solutions.Add(strPathname, nLang);
			}
			flag = true;
		}
		else
		{
			sPSolution = solutions[strBaseName];
			if (sPSolution == null)
			{
				throw new SPException(SPResource.GetString("SolutionNotInStore", strBaseName));
			}
		}
		if (sPSolution.IsWebPartPackage)
		{
			try
			{
				Collection<SPWebApplication> webApplications = ListWebApplicationsFromUrl(strUrl);
				if (sPSolutionLanguagePack == null)
				{
					sPSolutionLanguagePack = sPSolution.EnsureLanguagePack(nLang);
				}
				if (bGlobalInstall)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMDEPLOYWEBPARTPACKAGEGLOBAL);
				}
				else
				{
					SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMDEPLOYWEBPARTPACKAGEBIN);
				}
				sPSolutionLanguagePack.DeployLocalCore(bGlobalInstall, webApplications, useAdminService: false, bForce, checkIfDeployed: true, null);
			}
			catch (Exception)
			{
				if (flag)
				{
					try
					{
						if (sPSolutionLanguagePack != null && !sPSolutionLanguagePack.Deployed)
						{
							solutions.Remove(sPSolution.Name, nLang);
						}
					}
					catch
					{
					}
				}
				throw;
			}
			if (sPSolutionLanguagePack != null)
			{
				if (sPSolutionLanguagePack.LastOperationResult == SPSolutionOperationResult.DeploymentSucceeded)
				{
					return 0;
				}
				if (sPSolutionLanguagePack.LastOperationResult == SPSolutionOperationResult.DeploymentWarningsOccurred)
				{
					logWriter?.WriteLine(sPSolutionLanguagePack.LastOperationDetails);
					return 1;
				}
				logWriter?.WriteLine(sPSolutionLanguagePack.LastOperationDetails);
				return 2;
			}
			return 2;
		}
		if (flag)
		{
			try
			{
				solutions.Remove(sPSolution.Name, nLang);
			}
			catch (Exception)
			{
			}
			throw new SPException(SPResource.GetString("SolutionUseAddSolution"));
		}
		throw new SPException(SPResource.GetString("SolutionUseDeploySolution"));
	}

	[Obsolete("Use the SPSolution objects instead.", false)]
	public int RemoveWPPack(string strBaseName, uint nLang, string strUrl, TextWriter logWriter)
	{
		SPSolutionCollection solutions = SPFarm.Local.Solutions;
		SPSolution sPSolution = solutions[strBaseName];
		SPSolutionLanguagePack sPSolutionLanguagePack = null;
		SPDeployStatus sPDeployStatus = SPDeployStatus.Success;
		if (sPSolution == null)
		{
			throw new SPException(SPResource.GetString("SolutionNotInStore", strBaseName));
		}
		if (sPSolution.IsWebPartPackage)
		{
			Collection<SPWebApplication> webApplications = ListWebApplicationsFromUrl(strUrl);
			sPSolutionLanguagePack = sPSolution.EnsureLanguagePack(nLang);
			try
			{
				SQM.DpIncrementOne(SQMDP.DATAID_SOLUTIONFARMRETRACT);
				sPSolutionLanguagePack.RetractLocalCore(webApplications, useAdminService: false, SPCompatibilityRange.AllVersions);
			}
			catch (Exception ex)
			{
				if (sPSolutionLanguagePack.DeploymentConfigs.Count == 0)
				{
					solutions.Remove(strBaseName, nLang);
					throw new SPException(SPResource.GetString("SolutionRemovedButRetractionErrors", ex.Message));
				}
				throw;
			}
			if (sPSolutionLanguagePack.LastOperationResult == SPSolutionOperationResult.RetractionWarningsOccurred)
			{
				logWriter?.WriteLine(sPSolutionLanguagePack.LastOperationDetails);
				sPDeployStatus = SPDeployStatus.Warning;
			}
			else if (sPSolutionLanguagePack.LastOperationResult == SPSolutionOperationResult.RetractionSucceeded)
			{
				sPDeployStatus = SPDeployStatus.Success;
			}
			else
			{
				logWriter?.WriteLine(sPSolutionLanguagePack.LastOperationDetails);
				sPDeployStatus = SPDeployStatus.Error;
			}
			if (sPSolutionLanguagePack.DeploymentConfigs.Count == 0)
			{
				solutions.Remove(strBaseName, nLang);
			}
			return (int)sPDeployStatus;
		}
		throw new SPException(SPResource.GetString("SolutionUseRetractSolution"));
	}

	[Obsolete("This method is no longer necessary.", false)]
	public void IIS6EnableSTS(bool bEnable)
	{
	}

	[Obsolete("SPGlobalAdmin.RefreshConfigCache() is obsolete.  The configuration cache is now refreshed automatically by the timer service.", false)]
	public void RefreshConfigCache()
	{
	}

	[Obsolete("SPGlobalAdmin.RefreshConfigCache() is obsolete.  The configuration cache is now refreshed automatically by the timer service.", false)]
	public void RefreshConfigCache(Guid guidVirtualServerId, bool bAdminGroupChanged)
	{
	}

	[Obsolete("SPGlobalAdmin.RefreshConfigCache() is obsolete.  The configuration cache is now refreshed automatically by the timer service.", false)]
	public void RefreshConfigCacheOnRemoteServers()
	{
	}

	[Obsolete("SPGlobalAdmin.RefreshConfigCacheOnRemoteServers() is obsolete.  The configuration cache is now refreshed automatically by the timer service.", false)]
	public void RefreshConfigCacheOnRemoteServers(Guid guidVirtualServerId, bool bAdminGroupChanged)
	{
	}

	public bool IsCurrentUserMachineAdmin()
	{
		if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
		{
			return Request.IsCurrentUserMachineAdmin();
		}
		return false;
	}

	[Obsolete("This method is no longer necessary.", false)]
	public bool IsCurrentUserGlobalAdmin()
	{
		return SPFarm.Local.CurrentUserIsAdministrator();
	}

	[Obsolete("This method is no longer necessary.", false)]
	public void Close()
	{
		if (m_Request != null)
		{
			m_Request.Dispose();
		}
	}

	[Obsolete("This method is no longer necessary.", false)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		Close();
	}

	[Obsolete("Default mail settings are now updated through SPAdministrationWebApplication.Local.UpdateMailSettings().", false)]
	public void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage)
	{
		UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, OutboundMailEnableSsl, OutboundMailPort);
	}

	internal void UpdateMailSettings(string strOutboundSMTPServer, string strFromAddress, string strReplyToAddress, int nCodePage, bool? bOutboundSMTPServerEnableSsl, int nOutboundSMTPServerPortNumber)
	{
		SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
		if (local == null)
		{
			throw new InvalidOperationException(SPResource.GetString("AdminVSCreatedInNullFarm"));
		}
		local.UpdateMailSettings(strOutboundSMTPServer, strFromAddress, strReplyToAddress, nCodePage, bOutboundSMTPServerEnableSsl, nOutboundSMTPServerPortNumber);
	}
}
