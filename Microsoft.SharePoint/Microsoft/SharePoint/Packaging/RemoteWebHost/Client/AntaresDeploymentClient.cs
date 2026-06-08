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

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000CE0 RID: 3296
	internal class AntaresDeploymentClient
	{
		// Token: 0x06008D6D RID: 36205 RVA: 0x003E0A58 File Offset: 0x003DEC58
		public AntaresDeploymentClient(AntaresConfiguration antaresConfig)
		{
			AntaresDeploymentClient.CheckConfigInfo(antaresConfig, "config");
			this.config = antaresConfig;
			if (!string.IsNullOrEmpty(antaresConfig.UserName))
			{
				this.subClient = new SubscriptionClient(antaresConfig.WebServiceAddress, antaresConfig.UserName, antaresConfig.Password);
				this.webClient = new WebClient(antaresConfig.WebServiceAddress, antaresConfig.UserName, antaresConfig.Password);
				return;
			}
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PublicAzureAutohostedApps, null))
			{
				this.subClient = new SubscriptionClient(antaresConfig.WebServiceAddress, antaresConfig.WebServiceCertificate);
				this.webClient = new PublicAzureWebClient(antaresConfig.WebServiceAddress, antaresConfig.WebServiceCertificate, antaresConfig.HostNameFormat);
				return;
			}
			throw new NotSupportedException();
		}

		// Token: 0x06008D6E RID: 36206 RVA: 0x003E0B0C File Offset: 0x003DED0C
		public bool TryGetSubscription(string subscriptionId, out Subscription subscription)
		{
			subscription = null;
			bool flag = false;
			try
			{
				subscription = this.GetSubscription(subscriptionId);
				flag = true;
			}
			catch (AntaresDeploymentException ex)
			{
				if (ex.Recoverable)
				{
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06008D6F RID: 36207 RVA: 0x003E0B4C File Offset: 0x003DED4C
		public bool TryGetWebSpace(string subscriptionId, string webspaceName, out WebSpace webspace)
		{
			webspace = null;
			bool flag = false;
			try
			{
				webspace = this.GetWebSpace(subscriptionId, webspaceName);
				flag = true;
			}
			catch (AntaresDeploymentException ex)
			{
				if (ex.Recoverable)
				{
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06008D70 RID: 36208 RVA: 0x003E0B8C File Offset: 0x003DED8C
		public Site CreateWebSite(string subscriptionId, string webspaceName, string websiteName, string[] hostNamePrefixes)
		{
			AntaresDeploymentClient.ChecksubscriptionId(subscriptionId, "subscriptionId");
			AntaresDeploymentClient.CheckWebSpaceName(webspaceName, "webspaceName");
			AntaresDeploymentClient.CheckWebSiteName(websiteName, "websiteName");
			if (hostNamePrefixes == null || hostNamePrefixes.Length == 0)
			{
				throw new ArgumentException(SPResource.GetString("RemoteWebHostClient_ArgumentExceptionRequireAtleastOneHostName", new object[0]));
			}
			string[] array = new string[hostNamePrefixes.Length];
			for (int i = 0; i < hostNamePrefixes.Length; i++)
			{
				string text = hostNamePrefixes[i];
				if (string.IsNullOrEmpty(text))
				{
					throw new ArgumentException(SPResource.GetString("RemoteWebHostClient_ArgumentExceptionInvalidHostNamePrefix", new object[0]));
				}
				array[i] = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[]
				{
					text,
					this.config.SubDomain
				});
			}
			Site site = new Site
			{
				Name = websiteName
			};
			site.HostNames = array;
			this.webClient.CreateSite(subscriptionId, webspaceName, site);
			return this.GetWebSite(subscriptionId, webspaceName, websiteName);
		}

		// Token: 0x06008D71 RID: 36209 RVA: 0x003E0C78 File Offset: 0x003DEE78
		public Site CreatePublicAzureWebSite(string subscriptionId, string webspaceName, string webspaceRegion, string websiteName, string[] hostNames)
		{
			AntaresDeploymentClient.ChecksubscriptionId(subscriptionId, "subscriptionId");
			AntaresDeploymentClient.CheckWebSpaceName(webspaceName, "webspaceName");
			AntaresDeploymentClient.CheckWebSiteName(websiteName, "websiteName");
			PublicAzureSite publicAzureSite = new PublicAzureSite
			{
				Name = websiteName
			};
			publicAzureSite.HostNames = hostNames;
			PublicAzureWebSpace publicAzureWebSpace = new PublicAzureWebSpace();
			publicAzureWebSpace.GeoRegion = webspaceRegion;
			publicAzureWebSpace.Name = webspaceName;
			publicAzureWebSpace.Plan = "VirtualDedicatedPlan";
			publicAzureSite.WebSpaceToCreate = publicAzureWebSpace;
			ULS.SendTraceTag(4507786U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: CreatePublicAzureWebSite: Creating new azure web site named {0}, web space name {1}, web space region {2}, host name: {3}, in subscription {4}", new object[]
			{
				websiteName,
				webspaceName,
				webspaceRegion,
				hostNames[0],
				subscriptionId
			});
			this.webClient.CreateSite(subscriptionId, publicAzureWebSpace.Name, publicAzureSite);
			ULS.SendTraceTag(4507787U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: CreatePublicAzureWebSite: Successfully created new azure web site named {0} in subscription {1}", new object[] { websiteName, subscriptionId });
			return this.GetWebSite(subscriptionId, webspaceName, websiteName);
		}

		// Token: 0x06008D72 RID: 36210 RVA: 0x003E0D64 File Offset: 0x003DEF64
		public bool TryGetWebSite(string subscriptionId, string webspaceName, string webSiteName, out Site site)
		{
			site = null;
			bool flag = false;
			try
			{
				site = this.GetWebSite(subscriptionId, webspaceName, webSiteName);
				flag = true;
			}
			catch (AntaresDeploymentException ex)
			{
				if (ex.Recoverable)
				{
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06008D73 RID: 36211 RVA: 0x003E0DA8 File Offset: 0x003DEFA8
		public void UpdateWebSiteConfig(string subscriptionId, string webspaceName, string websiteName, SiteConfig siteConfig)
		{
			AntaresDeploymentClient.ChecksubscriptionId(subscriptionId, "subscriptionId");
			AntaresDeploymentClient.CheckWebSpaceName(webspaceName, "webspaceName");
			AntaresDeploymentClient.CheckWebSiteName(websiteName, "websiteName");
			this.webClient.UpdateSiteConfig(subscriptionId, webspaceName, websiteName, siteConfig);
		}

		// Token: 0x06008D74 RID: 36212 RVA: 0x003E0DDC File Offset: 0x003DEFDC
		public void GetSiteWebConfiguration(string subscriptionId, Site siteInfo, string configFileLocation)
		{
			try
			{
				object obj = this.CreateAntaresWebdeployOptions(subscriptionId, siteInfo, 5);
				using (DeploymentObjectWrapper deploymentObjectWrapper = new DeploymentObjectWrapper("ContentPath", string.Format(CultureInfo.InvariantCulture, "{0}/web.config", new object[] { siteInfo.Name }), obj))
				{
					deploymentObjectWrapper.SyncTo("ContentPath", configFileLocation, new DeploymentBaseOptionsWrapper
					{
						TraceLevelProperty = TraceLevel.Verbose
					}.DeploymentBaseOptions, DeploymentSyncOptionWrapper.CreateDeploymentSyncOptions());
				}
			}
			catch (Exception ex)
			{
				AntaresDeploymentClient.LogException(ex);
				throw new AntaresDeploymentException(SPResource.GetString("RemoteWebHostClient_ExceptionGetConfigFile", new object[0]), ex, true);
			}
		}

		// Token: 0x06008D75 RID: 36213 RVA: 0x003E0E90 File Offset: 0x003DF090
		public void SetSiteWebConfiguration(string subscriptionId, Site siteInfo, string configFile)
		{
			try
			{
				using (DeploymentObjectWrapper deploymentObjectWrapper = new DeploymentObjectWrapper("ContentPath", configFile))
				{
					object obj = this.CreateAntaresWebdeployOptions(subscriptionId, siteInfo, 5);
					deploymentObjectWrapper.SyncTo("ContentPath", string.Format(CultureInfo.InvariantCulture, "{0}/web.config", new object[] { siteInfo.Name }), obj, DeploymentSyncOptionWrapper.CreateDeploymentSyncOptions());
				}
			}
			catch (Exception ex)
			{
				AntaresDeploymentClient.LogException(ex);
				throw new AntaresDeploymentException(SPResource.GetString("RemoteWebHostClient_ExceptionUpdateConfigFile", new object[0]), ex, true);
			}
		}

		// Token: 0x06008D76 RID: 36214 RVA: 0x003E0F30 File Offset: 0x003DF130
		public void Publish(string subscriptionId, Site siteInfo, string webDeployPackagePath)
		{
			try
			{
				using (DeploymentObjectWrapper deploymentObjectWrapper = new DeploymentObjectWrapper("Package", webDeployPackagePath))
				{
					object syncParameters = deploymentObjectWrapper.SyncParameters;
					IEnumerable enumerable = syncParameters as IEnumerable;
					if (enumerable != null)
					{
						foreach (object obj in enumerable)
						{
							if (DeploymentSyncParameterWrapper.HasWellKnownTag(obj, "IisApp"))
							{
								DeploymentSyncParameterWrapper.SetValue(obj, siteInfo.Name);
							}
						}
					}
					object obj2 = this.CreateAntaresWebdeployOptions(subscriptionId, siteInfo, 5);
					deploymentObjectWrapper.SyncTo("Auto", string.Empty, obj2, DeploymentSyncOptionWrapper.CreateDeploymentSyncOptions());
				}
			}
			catch (Exception ex)
			{
				AntaresDeploymentClient.LogException(ex);
				throw new AntaresDeploymentException(SPResource.GetString("RemoteWebHostClient_ExceptionPublishing", new object[0]), ex, true);
			}
		}

		// Token: 0x06008D77 RID: 36215 RVA: 0x003E1020 File Offset: 0x003DF220
		public void DeleteWebSite(string subscriptionId, string webspaceName, string websiteName)
		{
			AntaresDeploymentClient.ChecksubscriptionId(subscriptionId, "subscriptionId");
			AntaresDeploymentClient.CheckWebSpaceName(webspaceName, "webspaceName");
			AntaresDeploymentClient.CheckWebSiteName(websiteName, "websiteName");
			ULS.SendTraceTag(4507788U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: DeleteWebSite: Deleting web site {0} from subscription {1}", new object[] { websiteName, subscriptionId });
			this.webClient.DeleteSite(subscriptionId, webspaceName, websiteName, "true");
			ULS.SendTraceTag(4507789U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: DeleteWebSite: Successfully deleted web site {0} from subscription {1}", new object[] { websiteName, subscriptionId });
		}

		// Token: 0x06008D78 RID: 36216 RVA: 0x003E10B0 File Offset: 0x003DF2B0
		public bool SetWebSiteEnabled(string subscriptionId, string webspaceName, string websiteName, bool enabled)
		{
			AntaresDeploymentClient.ChecksubscriptionId(subscriptionId, "subscriptionId");
			AntaresDeploymentClient.CheckWebSpaceName(webspaceName, "webspaceName");
			AntaresDeploymentClient.CheckWebSiteName(websiteName, "websiteName");
			bool flag = false;
			Site site = this.webClient.GetSite(subscriptionId, webspaceName, websiteName);
			string text = (enabled ? "Running" : "Stopped");
			if (!text.Equals(site.State, StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(4507790U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: SetWebSiteEnabled: Changing web site {0} enabled state to {1} on subscription {2}", new object[] { websiteName, enabled, subscriptionId });
				site.State = text;
				this.webClient.UpdateSite(subscriptionId, webspaceName, websiteName, site);
				flag = true;
				ULS.SendTraceTag(4507791U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: SetWebSiteEnabled: Successfully changed web site {0} enabled state to {1} on subscription {2}", new object[] { websiteName, enabled, subscriptionId });
			}
			return flag;
		}

		// Token: 0x06008D79 RID: 36217 RVA: 0x003E118D File Offset: 0x003DF38D
		public void Swap(string subscriptionId, string webSpaceName, Site website1, Site website2)
		{
			this.webClient.SwapSite(subscriptionId, webSpaceName, website1, "Swap", website2);
		}

		// Token: 0x06008D7A RID: 36218 RVA: 0x003E11A4 File Offset: 0x003DF3A4
		private Site GetWebSite(string subscriptionId, string webspaceName, string websiteName)
		{
			AntaresDeploymentClient.ChecksubscriptionId(subscriptionId, "subscriptionId");
			AntaresDeploymentClient.CheckWebSpaceName(webspaceName, "webspaceName");
			AntaresDeploymentClient.CheckWebSiteName(websiteName, "websiteName");
			return this.webClient.GetSite(subscriptionId, webspaceName, websiteName);
		}

		// Token: 0x06008D7B RID: 36219 RVA: 0x003E11D5 File Offset: 0x003DF3D5
		public SiteConfig GetWebSiteConfig(string subscriptionId, string webspaceName, string websiteName)
		{
			AntaresDeploymentClient.ChecksubscriptionId(subscriptionId, "subscriptionId");
			AntaresDeploymentClient.CheckWebSpaceName(webspaceName, "webspaceName");
			AntaresDeploymentClient.CheckWebSiteName(websiteName, "websiteName");
			return this.webClient.GetSiteConfig(subscriptionId, webspaceName, websiteName);
		}

		// Token: 0x06008D7C RID: 36220 RVA: 0x003E1206 File Offset: 0x003DF406
		private WebSpace GetWebSpace(string subscriptionId, string webspaceName)
		{
			AntaresDeploymentClient.ChecksubscriptionId(subscriptionId, "subscriptionId");
			AntaresDeploymentClient.CheckWebSpaceName(webspaceName, "webspaceName");
			return this.subClient.GetWebSpace(subscriptionId, webspaceName);
		}

		// Token: 0x06008D7D RID: 36221 RVA: 0x003E122B File Offset: 0x003DF42B
		private Subscription GetSubscription(string subscriptionId)
		{
			AntaresDeploymentClient.ChecksubscriptionId(subscriptionId, "subscriptionId");
			return this.subClient.GetSubscription(subscriptionId);
		}

		// Token: 0x06008D7E RID: 36222 RVA: 0x003E1244 File Offset: 0x003DF444
		private XmlElement GetPublishingProfile(string subscriptionId, Site webSite)
		{
			ULS.SendTraceTag(4507792U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: GetPublishingProfile: Retrieving publishing profile for web site {0} on subscription {1}", new object[] { webSite.Name, subscriptionId });
			return this.webClient.GetPublishingProfileXml(subscriptionId, webSite.WebSpace, webSite.Name);
		}

		// Token: 0x06008D7F RID: 36223 RVA: 0x003E1294 File Offset: 0x003DF494
		private static void CheckWebSiteName(string webSiteName, string paramName)
		{
			if (webSiteName == null)
			{
				throw new ArgumentNullException(paramName);
			}
			if (string.IsNullOrEmpty(webSiteName))
			{
				throw new ArgumentException(SPResource.GetString("RemoteWebHostClient_ArgumentExceptionSiteNameEmpty", new object[0]), paramName);
			}
		}

		// Token: 0x06008D80 RID: 36224 RVA: 0x003E12BF File Offset: 0x003DF4BF
		private static void CheckWebSpaceName(string webspaceName, string paramName)
		{
			if (webspaceName == null)
			{
				throw new ArgumentNullException(paramName);
			}
			if (string.IsNullOrEmpty(webspaceName))
			{
				throw new ArgumentException(SPResource.GetString("RemoteWebHostClient_ArgumentExceptionWebSpaceEmpty", new object[0]), paramName);
			}
		}

		// Token: 0x06008D81 RID: 36225 RVA: 0x003E12EA File Offset: 0x003DF4EA
		private static void CheckConfigInfo(AntaresConfiguration antaresConfig, string paramName)
		{
			if (antaresConfig == null)
			{
				throw new ArgumentNullException(paramName);
			}
		}

		// Token: 0x06008D82 RID: 36226 RVA: 0x003E12F6 File Offset: 0x003DF4F6
		private static void ChecksubscriptionId(string subscriptionId, string paramName)
		{
			if (subscriptionId == null)
			{
				throw new ArgumentNullException(paramName);
			}
		}

		// Token: 0x06008D83 RID: 36227 RVA: 0x003E1304 File Offset: 0x003DF504
		private object CreateAntaresWebdeployOptions(string subscriptionId, Site webSite, int retryCount)
		{
			XmlElement publishingProfile = this.GetPublishingProfile(subscriptionId, webSite);
			string text = null;
			string text2 = null;
			string text3 = null;
			this.webClient.ParsePublishingProfile(publishingProfile, webSite.Name, out text, out text2, out text3);
			DeploymentBaseOptionsWrapper deploymentBaseOptionsWrapper = new DeploymentBaseOptionsWrapper();
			deploymentBaseOptionsWrapper.SetTraceHandler("WebDeployTraceCallback", this);
			deploymentBaseOptionsWrapper.IncludeAclsProperty = false;
			deploymentBaseOptionsWrapper.TraceLevelProperty = TraceLevel.Verbose;
			deploymentBaseOptionsWrapper.ComputerNameProperty = text;
			deploymentBaseOptionsWrapper.UserNameProperty = text2;
			deploymentBaseOptionsWrapper.PasswordProperty = text3;
			deploymentBaseOptionsWrapper.AuthenticationTypeProperty = "basic";
			deploymentBaseOptionsWrapper.RetryAttemptsProperty = retryCount;
			return deploymentBaseOptionsWrapper.DeploymentBaseOptions;
		}

		// Token: 0x06008D84 RID: 36228 RVA: 0x003E1390 File Offset: 0x003DF590
		public static void WebDeployTraceCallback(object sender, EventArgs e)
		{
			ULS.SendTraceTag(2412940U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentClient: WebDeployTrace: {0}", new object[] { DeploymentBaseOptionsWrapper.GetTraceMessage(e) });
		}

		// Token: 0x06008D85 RID: 36229 RVA: 0x003E13C4 File Offset: 0x003DF5C4
		internal static string LogException(Exception e)
		{
			string text = string.Empty;
			try
			{
				while (e != null)
				{
					WebException ex = e as WebException;
					if (ex != null)
					{
						text = ex.GetResponseStreamCultureInvariant();
						ULS.SendTraceTag(2142785U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AntaresDeploymentClient: WebException Caught:  {0}, {1}", new object[] { text, ex });
					}
					e = e.InnerException;
				}
			}
			catch (Exception ex2)
			{
				try
				{
					ULS.SendTraceTag(2142786U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "AntaresDeploymentClient: Exception caught trying to log WebException: {0}", new object[] { ex2.ToString() });
				}
				catch (Exception)
				{
				}
			}
			return text;
		}

		// Token: 0x04004F24 RID: 20260
		private const int RetryCount = 5;

		// Token: 0x04004F25 RID: 20261
		private const string DefaultDotNetVersion = "v4.0";

		// Token: 0x04004F26 RID: 20262
		private const string WebSiteStateEnabled = "Running";

		// Token: 0x04004F27 RID: 20263
		private const string WebSiteStateDisabled = "Stopped";

		// Token: 0x04004F28 RID: 20264
		private AntaresConfiguration config;

		// Token: 0x04004F29 RID: 20265
		private SubscriptionClient subClient;

		// Token: 0x04004F2A RID: 20266
		internal WebClient webClient;
	}
}
