using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Xml;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.Web.Hosting.Administration;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

internal class AntaresDeploymentClient
{
	private const int RetryCount = 5;

	private const string DefaultDotNetVersion = "v4.0";

	private const string WebSiteStateEnabled = "Running";

	private const string WebSiteStateDisabled = "Stopped";

	private AntaresConfiguration config;

	private SubscriptionClient subClient;

	internal WebClient webClient;

	public AntaresDeploymentClient(AntaresConfiguration antaresConfig)
	{
		CheckConfigInfo(antaresConfig, "config");
		config = antaresConfig;
		if (string.IsNullOrEmpty(antaresConfig.UserName))
		{
			if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps))
			{
				throw new NotSupportedException();
			}
			subClient = new SubscriptionClient(antaresConfig.WebServiceAddress, antaresConfig.WebServiceCertificate);
			webClient = new PublicAzureWebClient(antaresConfig.WebServiceAddress, antaresConfig.WebServiceCertificate, antaresConfig.HostNameFormat);
		}
		else
		{
			subClient = new SubscriptionClient(antaresConfig.WebServiceAddress, antaresConfig.UserName, antaresConfig.Password);
			webClient = new WebClient(antaresConfig.WebServiceAddress, antaresConfig.UserName, antaresConfig.Password);
		}
	}

	public bool TryGetSubscription(string subscriptionId, out Subscription subscription)
	{
		subscription = null;
		bool result = false;
		try
		{
			subscription = GetSubscription(subscriptionId);
			result = true;
		}
		catch (AntaresDeploymentException ex)
		{
			if (ex.Recoverable)
			{
				throw;
			}
		}
		return result;
	}

	public bool TryGetWebSpace(string subscriptionId, string webspaceName, out WebSpace webspace)
	{
		webspace = null;
		bool result = false;
		try
		{
			webspace = GetWebSpace(subscriptionId, webspaceName);
			result = true;
		}
		catch (AntaresDeploymentException ex)
		{
			if (ex.Recoverable)
			{
				throw;
			}
		}
		return result;
	}

	public Site CreateWebSite(string subscriptionId, string webspaceName, string websiteName, string[] hostNamePrefixes)
	{
		ChecksubscriptionId(subscriptionId, "subscriptionId");
		CheckWebSpaceName(webspaceName, "webspaceName");
		CheckWebSiteName(websiteName, "websiteName");
		if (hostNamePrefixes == null || hostNamePrefixes.Length == 0)
		{
			throw new ArgumentException(SPResource.GetString("RemoteWebHostClient_ArgumentExceptionRequireAtleastOneHostName"));
		}
		string[] array = new string[hostNamePrefixes.Length];
		for (int i = 0; i < hostNamePrefixes.Length; i++)
		{
			string text = hostNamePrefixes[i];
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentException(SPResource.GetString("RemoteWebHostClient_ArgumentExceptionInvalidHostNamePrefix"));
			}
			array[i] = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { text, config.SubDomain });
		}
		Site site = new Site();
		site.Name = websiteName;
		Site site2 = site;
		site2.HostNames = array;
		webClient.CreateSite(subscriptionId, webspaceName, site2);
		return GetWebSite(subscriptionId, webspaceName, websiteName);
	}

	public Site CreatePublicAzureWebSite(string subscriptionId, string webspaceName, string webspaceRegion, string websiteName, string[] hostNames)
	{
		ChecksubscriptionId(subscriptionId, "subscriptionId");
		CheckWebSpaceName(webspaceName, "webspaceName");
		CheckWebSiteName(websiteName, "websiteName");
		PublicAzureSite publicAzureSite = new PublicAzureSite();
		publicAzureSite.Name = websiteName;
		PublicAzureSite publicAzureSite2 = publicAzureSite;
		publicAzureSite2.HostNames = hostNames;
		PublicAzureWebSpace publicAzureWebSpace = new PublicAzureWebSpace();
		publicAzureWebSpace.GeoRegion = webspaceRegion;
		publicAzureWebSpace.Name = webspaceName;
		publicAzureWebSpace.Plan = "VirtualDedicatedPlan";
		publicAzureSite2.WebSpaceToCreate = publicAzureWebSpace;
		ULS.SendTraceTag(4507786u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: CreatePublicAzureWebSite: Creating new azure web site named {0}, web space name {1}, web space region {2}, host name: {3}, in subscription {4}", websiteName, webspaceName, webspaceRegion, hostNames[0], subscriptionId);
		webClient.CreateSite(subscriptionId, publicAzureWebSpace.Name, publicAzureSite2);
		ULS.SendTraceTag(4507787u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: CreatePublicAzureWebSite: Successfully created new azure web site named {0} in subscription {1}", websiteName, subscriptionId);
		return GetWebSite(subscriptionId, webspaceName, websiteName);
	}

	public bool TryGetWebSite(string subscriptionId, string webspaceName, string webSiteName, out Site site)
	{
		site = null;
		bool result = false;
		try
		{
			site = GetWebSite(subscriptionId, webspaceName, webSiteName);
			result = true;
		}
		catch (AntaresDeploymentException ex)
		{
			if (ex.Recoverable)
			{
				throw;
			}
		}
		return result;
	}

	public void UpdateWebSiteConfig(string subscriptionId, string webspaceName, string websiteName, SiteConfig siteConfig)
	{
		ChecksubscriptionId(subscriptionId, "subscriptionId");
		CheckWebSpaceName(webspaceName, "webspaceName");
		CheckWebSiteName(websiteName, "websiteName");
		webClient.UpdateSiteConfig(subscriptionId, webspaceName, websiteName, siteConfig);
	}

	public void GetSiteWebConfiguration(string subscriptionId, Site siteInfo, string configFileLocation)
	{
		try
		{
			object deploymentBaseOptions = CreateAntaresWebdeployOptions(subscriptionId, siteInfo, 5);
			using DeploymentObjectWrapper deploymentObjectWrapper = new DeploymentObjectWrapper("ContentPath", string.Format(CultureInfo.InvariantCulture, "{0}/web.config", new object[1] { siteInfo.Name }), deploymentBaseOptions);
			DeploymentBaseOptionsWrapper deploymentBaseOptionsWrapper = new DeploymentBaseOptionsWrapper();
			deploymentBaseOptionsWrapper.TraceLevelProperty = TraceLevel.Verbose;
			deploymentObjectWrapper.SyncTo("ContentPath", configFileLocation, deploymentBaseOptionsWrapper.DeploymentBaseOptions, DeploymentSyncOptionWrapper.CreateDeploymentSyncOptions());
		}
		catch (Exception ex)
		{
			LogException(ex);
			throw new AntaresDeploymentException(SPResource.GetString("RemoteWebHostClient_ExceptionGetConfigFile"), ex, recoverable: true);
		}
	}

	public void SetSiteWebConfiguration(string subscriptionId, Site siteInfo, string configFile)
	{
		try
		{
			using DeploymentObjectWrapper deploymentObjectWrapper = new DeploymentObjectWrapper("ContentPath", configFile);
			object baseOptions = CreateAntaresWebdeployOptions(subscriptionId, siteInfo, 5);
			deploymentObjectWrapper.SyncTo("ContentPath", string.Format(CultureInfo.InvariantCulture, "{0}/web.config", new object[1] { siteInfo.Name }), baseOptions, DeploymentSyncOptionWrapper.CreateDeploymentSyncOptions());
		}
		catch (Exception ex)
		{
			LogException(ex);
			throw new AntaresDeploymentException(SPResource.GetString("RemoteWebHostClient_ExceptionUpdateConfigFile"), ex, recoverable: true);
		}
	}

	public void Publish(string subscriptionId, Site siteInfo, string webDeployPackagePath)
	{
		try
		{
			using DeploymentObjectWrapper deploymentObjectWrapper = new DeploymentObjectWrapper("Package", webDeployPackagePath);
			object syncParameters = deploymentObjectWrapper.SyncParameters;
			if (syncParameters is IEnumerable enumerable)
			{
				foreach (object item in enumerable)
				{
					if (DeploymentSyncParameterWrapper.HasWellKnownTag(item, "IisApp"))
					{
						DeploymentSyncParameterWrapper.SetValue(item, siteInfo.Name);
					}
				}
			}
			object baseOptions = CreateAntaresWebdeployOptions(subscriptionId, siteInfo, 5);
			deploymentObjectWrapper.SyncTo("Auto", string.Empty, baseOptions, DeploymentSyncOptionWrapper.CreateDeploymentSyncOptions());
		}
		catch (Exception ex)
		{
			LogException(ex);
			throw new AntaresDeploymentException(SPResource.GetString("RemoteWebHostClient_ExceptionPublishing"), ex, recoverable: true);
		}
	}

	public void DeleteWebSite(string subscriptionId, string webspaceName, string websiteName)
	{
		ChecksubscriptionId(subscriptionId, "subscriptionId");
		CheckWebSpaceName(webspaceName, "webspaceName");
		CheckWebSiteName(websiteName, "websiteName");
		ULS.SendTraceTag(4507788u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: DeleteWebSite: Deleting web site {0} from subscription {1}", websiteName, subscriptionId);
		webClient.DeleteSite(subscriptionId, webspaceName, websiteName, "true");
		ULS.SendTraceTag(4507789u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: DeleteWebSite: Successfully deleted web site {0} from subscription {1}", websiteName, subscriptionId);
	}

	public bool SetWebSiteEnabled(string subscriptionId, string webspaceName, string websiteName, bool enabled)
	{
		ChecksubscriptionId(subscriptionId, "subscriptionId");
		CheckWebSpaceName(webspaceName, "webspaceName");
		CheckWebSiteName(websiteName, "websiteName");
		bool result = false;
		Site site = webClient.GetSite(subscriptionId, webspaceName, websiteName);
		string text = (enabled ? "Running" : "Stopped");
		if (!text.Equals(site.State, StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(4507790u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: SetWebSiteEnabled: Changing web site {0} enabled state to {1} on subscription {2}", websiteName, enabled, subscriptionId);
			site.State = text;
			webClient.UpdateSite(subscriptionId, webspaceName, websiteName, site);
			result = true;
			ULS.SendTraceTag(4507791u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: SetWebSiteEnabled: Successfully changed web site {0} enabled state to {1} on subscription {2}", websiteName, enabled, subscriptionId);
		}
		return result;
	}

	public void Swap(string subscriptionId, string webSpaceName, Site website1, Site website2)
	{
		webClient.SwapSite(subscriptionId, webSpaceName, website1, "Swap", website2);
	}

	private Site GetWebSite(string subscriptionId, string webspaceName, string websiteName)
	{
		ChecksubscriptionId(subscriptionId, "subscriptionId");
		CheckWebSpaceName(webspaceName, "webspaceName");
		CheckWebSiteName(websiteName, "websiteName");
		return webClient.GetSite(subscriptionId, webspaceName, websiteName);
	}

	public SiteConfig GetWebSiteConfig(string subscriptionId, string webspaceName, string websiteName)
	{
		ChecksubscriptionId(subscriptionId, "subscriptionId");
		CheckWebSpaceName(webspaceName, "webspaceName");
		CheckWebSiteName(websiteName, "websiteName");
		return webClient.GetSiteConfig(subscriptionId, webspaceName, websiteName);
	}

	private WebSpace GetWebSpace(string subscriptionId, string webspaceName)
	{
		ChecksubscriptionId(subscriptionId, "subscriptionId");
		CheckWebSpaceName(webspaceName, "webspaceName");
		return subClient.GetWebSpace(subscriptionId, webspaceName);
	}

	private Subscription GetSubscription(string subscriptionId)
	{
		ChecksubscriptionId(subscriptionId, "subscriptionId");
		return subClient.GetSubscription(subscriptionId);
	}

	private XmlElement GetPublishingProfile(string subscriptionId, Site webSite)
	{
		ULS.SendTraceTag(4507792u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: GetPublishingProfile: Retrieving publishing profile for web site {0} on subscription {1}", webSite.Name, subscriptionId);
		return webClient.GetPublishingProfileXml(subscriptionId, webSite.WebSpace, webSite.Name);
	}

	private static void CheckWebSiteName(string webSiteName, string paramName)
	{
		if (webSiteName == null)
		{
			throw new ArgumentNullException(paramName);
		}
		if (string.IsNullOrEmpty(webSiteName))
		{
			throw new ArgumentException(SPResource.GetString("RemoteWebHostClient_ArgumentExceptionSiteNameEmpty"), paramName);
		}
	}

	private static void CheckWebSpaceName(string webspaceName, string paramName)
	{
		if (webspaceName == null)
		{
			throw new ArgumentNullException(paramName);
		}
		if (string.IsNullOrEmpty(webspaceName))
		{
			throw new ArgumentException(SPResource.GetString("RemoteWebHostClient_ArgumentExceptionWebSpaceEmpty"), paramName);
		}
	}

	private static void CheckConfigInfo(AntaresConfiguration antaresConfig, string paramName)
	{
		if (antaresConfig == null)
		{
			throw new ArgumentNullException(paramName);
		}
	}

	private static void ChecksubscriptionId(string subscriptionId, string paramName)
	{
		if (subscriptionId == null)
		{
			throw new ArgumentNullException(paramName);
		}
	}

	private object CreateAntaresWebdeployOptions(string subscriptionId, Site webSite, int retryCount)
	{
		XmlElement publishingProfile = GetPublishingProfile(subscriptionId, webSite);
		string webdeployUrl = null;
		string userName = null;
		string password = null;
		webClient.ParsePublishingProfile(publishingProfile, webSite.Name, out webdeployUrl, out userName, out password);
		DeploymentBaseOptionsWrapper deploymentBaseOptionsWrapper = new DeploymentBaseOptionsWrapper();
		deploymentBaseOptionsWrapper.SetTraceHandler("WebDeployTraceCallback", this);
		deploymentBaseOptionsWrapper.IncludeAclsProperty = false;
		deploymentBaseOptionsWrapper.TraceLevelProperty = TraceLevel.Verbose;
		deploymentBaseOptionsWrapper.ComputerNameProperty = webdeployUrl;
		deploymentBaseOptionsWrapper.UserNameProperty = userName;
		deploymentBaseOptionsWrapper.PasswordProperty = password;
		deploymentBaseOptionsWrapper.AuthenticationTypeProperty = "basic";
		deploymentBaseOptionsWrapper.RetryAttemptsProperty = retryCount;
		return deploymentBaseOptionsWrapper.DeploymentBaseOptions;
	}

	public static void WebDeployTraceCallback(object sender, EventArgs e)
	{
		ULS.SendTraceTag(2412940u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: WebDeployTrace: {0}", DeploymentBaseOptionsWrapper.GetTraceMessage(e));
	}

	internal static string LogException(Exception e)
	{
		string text = string.Empty;
		try
		{
			while (e != null)
			{
				if (e is WebException ex)
				{
					text = ex.GetResponseStreamCultureInvariant();
					ULS.SendTraceTag(2142785u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AntaresDeploymentClient: WebException Caught:  {0}, {1}", text, ex);
				}
				e = e.InnerException;
			}
		}
		catch (Exception ex2)
		{
			try
			{
				ULS.SendTraceTag(2142786u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AntaresDeploymentClient: Exception caught trying to log WebException: {0}", ex2.ToString());
			}
			catch (Exception)
			{
			}
		}
		return text;
	}
}
