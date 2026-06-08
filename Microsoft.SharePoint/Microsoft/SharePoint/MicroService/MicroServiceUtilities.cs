using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web;
using Cil.Context;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MicroService
{
	// Token: 0x02001D16 RID: 7446
	[ClientCallableType(ServerTypeId = "{31B922BF-3792-4F68-B6B4-5BE0B64A0F08}")]
	internal static class MicroServiceUtilities
	{
		// Token: 0x1700596D RID: 22893
		// (get) Token: 0x0601269D RID: 75421 RVA: 0x00711308 File Offset: 0x0070F508
		public static bool UseEdgeUrl
		{
			get
			{
				if (SPContext.Current == null)
				{
					return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseEdgeUrl);
				}
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseEdgeUrl);
			}
		}

		// Token: 0x0601269E RID: 75422 RVA: 0x0071132C File Offset: 0x0070F52C
		internal static string GetSharePointEnvironment()
		{
			string empty = string.Empty;
			if (SPFarm.Local == null)
			{
				ULS.SendTraceTag(18358424U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Farm is null.");
				return string.Empty;
			}
			string text;
			string text2;
			int num;
			int num2;
			bool flag;
			if (!SPUtility.TryGetGridInformation(SPFarm.Local, out text, out text2, out num, out num2, out flag))
			{
				ULS.SendTraceTag(18358426U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can't retrieve environment information from farm.");
				return string.Empty;
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(19462150U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Environment can't be retrieved.");
				return string.Empty;
			}
			if (flag)
			{
				return "spdf";
			}
			string text3;
			if ((text3 = text.ToLower()) != null)
			{
				if (text3 == "devbox")
				{
					return "test";
				}
				if (!(text3 == "datacenter"))
				{
				}
			}
			if (text2 == null)
			{
				ULS.SendTraceTag(19462151U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Environment can't be retrieved.");
				return string.Empty;
			}
			return text2.ToLower();
		}

		// Token: 0x0601269F RID: 75423 RVA: 0x00711425 File Offset: 0x0070F625
		public static List<string> GetServiceEndpointUrl(string serviceName)
		{
			return MicroServiceUtilities.GetServiceEndpointUrl(serviceName, true);
		}

		// Token: 0x060126A0 RID: 75424 RVA: 0x0071142E File Offset: 0x0070F62E
		internal static List<string> GetServiceInternalEndpointUrl(string serviceName)
		{
			return MicroServiceUtilities.GetServiceEndpointUrl(serviceName, false);
		}

		// Token: 0x060126A1 RID: 75425 RVA: 0x00711438 File Offset: 0x0070F638
		internal static List<string> GetServiceEndpointUrl(string serviceName, bool publicFacingUrl)
		{
			List<string> microservicesRegions = MicroServiceUtilities.getMicroservicesRegions();
			if (microservicesRegions == null || microservicesRegions.Count == 0)
			{
				ULS.SendTraceTag(18358428U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can't get list of microservice region locations.");
				return null;
			}
			string text = string.Empty;
			string sharePointEnvironment = MicroServiceUtilities.GetSharePointEnvironment();
			if (string.IsNullOrEmpty(sharePointEnvironment))
			{
				ULS.SendTraceTag(18358429U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can't retrieve correct environment subtype");
				return null;
			}
			string text2;
			switch (text2 = sharePointEnvironment)
			{
			case "test":
				text = "d";
				goto IL_011D;
			case "prodbubble":
				text = "b";
				goto IL_011D;
			case "prod":
			case "dprod":
				text = "p";
				goto IL_011D;
			case "edog":
				text = "d";
				goto IL_011D;
			case "spdf":
				text = "s";
				goto IL_011D;
			}
			text = string.Empty;
			IL_011D:
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(18358430U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can't retrieve correct environment subtype for the targetEnvironmentSubtype [{0}]", new object[] { sharePointEnvironment });
				return null;
			}
			int microservicesSlot = MicroServiceUtilities.getMicroservicesSlot(serviceName);
			if (-1 == microservicesSlot)
			{
				ULS.SendTraceTag(19462152U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Unable to find the Slot manifest for [{0}]!", new object[] { serviceName });
				return null;
			}
			List<string> list = new List<string>();
			foreach (string text3 in microservicesRegions)
			{
				if (publicFacingUrl && MicroServiceUtilities.UseEdgeUrl)
				{
					list.Add(string.Format(CultureInfo.InvariantCulture, "https://{0}{1}{2}{3}{4}.svc.ms", new object[] { text3, microservicesSlot, "-", serviceName, text }));
				}
				else
				{
					list.Add(string.Format(CultureInfo.InvariantCulture, "https://{0}{1}{2}{3}{4}.svc.ms", new object[] { text3, microservicesSlot, ".", serviceName, text }));
				}
			}
			return list;
		}

		// Token: 0x060126A2 RID: 75426 RVA: 0x007116A4 File Offset: 0x0070F8A4
		internal static List<string> GetServiceEndpointUrlWithCookie(string serviceName)
		{
			List<string> list = new List<string>();
			if (!SPKillSwitch.IsActivated(MicroServiceUtilities.DisableFarmSettingForMicroServiceHostUrl, "6/9/2017", "ODWeb_FarmSettingForMicroServiceServiceHostUrl"))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}ServiceHostUrl", new object[] { serviceName });
				string farmSettingsValue = MicroServiceUtilities.GetFarmSettingsValue(text);
				if (!string.IsNullOrEmpty(farmSettingsValue))
				{
					list.Add(farmSettingsValue);
					return list;
				}
			}
			Uri uri = MicroServiceUtilities.RedirectCookieUri(serviceName);
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NotificationMicroserviceDebug) && uri != null)
			{
				list.Add(uri.ToString());
			}
			else
			{
				list = MicroServiceUtilities.GetServiceEndpointUrl(serviceName);
			}
			return list;
		}

		// Token: 0x060126A3 RID: 75427 RVA: 0x00711744 File Offset: 0x0070F944
		internal static Uri RedirectCookieUri(string serviceName)
		{
			Uri uri = null;
			if (SPContext.Current != null)
			{
				HttpRequest request = SPContext.Current.HttpRequestContext.Request;
				HttpCookie httpCookie = request.Cookies[serviceName];
				if (httpCookie != null)
				{
					string text = (httpCookie.Value.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? httpCookie.Value : (SPAlternateUrl.ContextUri.Scheme + "://" + httpCookie.Value));
					if (Uri.TryCreate(text, UriKind.Absolute, out uri))
					{
						uri = SPAlternateUrl.FixupScheme(uri, request);
					}
				}
			}
			return uri;
		}

		// Token: 0x060126A4 RID: 75428 RVA: 0x007117C4 File Offset: 0x0070F9C4
		internal static string GetMicroserviceSharePointTenantId(string serviceName, SPServiceContext serviceContext = null)
		{
			if (!SPKillSwitch.IsActivated(MicroServiceUtilities.DisableFarmSettingForMicroServiceHostUrl, "6/9/2017", "ODWeb_FarmSettingForMicroServiceServiceHostUrl"))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "{0}ServiceTenantId", new object[] { serviceName });
				string farmSettingsValue = MicroServiceUtilities.GetFarmSettingsValue(text);
				if (!string.IsNullOrEmpty(farmSettingsValue))
				{
					return farmSettingsValue;
				}
			}
			if (serviceContext == null)
			{
				serviceContext = MicroServiceUtilities.GetServiceContext();
			}
			return SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
		}

		// Token: 0x060126A5 RID: 75429 RVA: 0x0071182C File Offset: 0x0070FA2C
		internal static SPServiceContext GetServiceContext()
		{
			SPServiceContext spserviceContext = SPServiceContext.Current;
			if (spserviceContext == null)
			{
				spserviceContext = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
			}
			return spserviceContext;
		}

		// Token: 0x060126A6 RID: 75430 RVA: 0x00711859 File Offset: 0x0070FA59
		internal static ICredentials GetSPCredentialForAppOnly()
		{
			return MicroServiceUtilities.GetSPCredentialForAppOnly(SPServiceContext.Current);
		}

		// Token: 0x060126A7 RID: 75431 RVA: 0x00711868 File Offset: 0x0070FA68
		internal static ICredentials GetSPCredentialForAppOnly(SPWebApplication webApplication, Guid siteSubscriptionId)
		{
			if (webApplication == null)
			{
				throw new ArgumentNullException("webApplication");
			}
			if (siteSubscriptionId == Guid.Empty)
			{
				throw new ArgumentException("Site subscription cannot be empty");
			}
			SPServiceContext context = SPServiceContext.GetContext(webApplication, siteSubscriptionId);
			return MicroServiceUtilities.GetSPCredentialForAppOnly(context);
		}

		// Token: 0x060126A8 RID: 75432 RVA: 0x00711914 File Offset: 0x0070FB14
		internal static ICredentials GetSPCredentialForAppOnly(SPServiceContext serviceContext)
		{
			if (serviceContext == null)
			{
				throw new InvalidOperationException("Cannot find service context");
			}
			ICredentials credentials2;
			try
			{
				string authenticationRealm = MicroServiceUtilities.GetAuthenticationRealmFromServiceContext(serviceContext);
				ICredentials credentials = null;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (new SPServiceContextScope(serviceContext))
					{
						credentials = SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, null, authenticationRealm);
					}
				});
				credentials2 = credentials;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20714656U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Unexpected, "GetSPCredentialForAppOnly: creating SPOAuth2Bearer credential failed: {0}", new object[] { ex.ToString() });
				throw;
			}
			return credentials2;
		}

		// Token: 0x060126A9 RID: 75433 RVA: 0x007119C4 File Offset: 0x0070FBC4
		internal static ICredentials GetSPCredentialForAppAndUser(SPWebApplication webApplication, Guid siteSubscriptionId, SPUserToken userToken)
		{
			if (webApplication == null)
			{
				throw new ArgumentNullException("webApplication");
			}
			if (userToken == null)
			{
				throw new ArgumentNullException("SPUserToken");
			}
			if (siteSubscriptionId == Guid.Empty)
			{
				throw new ArgumentException("Site subscription cannot be empty");
			}
			SPServiceContext context = SPServiceContext.GetContext(webApplication, siteSubscriptionId);
			if (context == null)
			{
				throw new InvalidOperationException("Can not find serviceContext");
			}
			ICredentials credentials;
			try
			{
				string authenticationRealmFromServiceContext = MicroServiceUtilities.GetAuthenticationRealmFromServiceContext(context);
				SPIdentityContext spidentityContext = SPIdentityContext.Create(userToken);
				if (spidentityContext != null)
				{
					ULS.SendTraceTag(21599437U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "GetSPCredentialForAppAndUser: created SPIdentityContext credential: isAppOnly={0}, isElevated={1}. [{2}]", new object[]
					{
						spidentityContext.IsAppOnly,
						spidentityContext.IsElevated,
						spidentityContext.ToString()
					});
				}
				else
				{
					ULS.SendTraceTag(21599438U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "GetSPCredentialForAppAndUser: current identity context is NULL");
				}
				using (new SPServiceContextScope(context))
				{
					credentials = SPOAuth2BearerCredentials.CreateESTSCredential(spidentityContext, null, authenticationRealmFromServiceContext);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20714657U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Unexpected, "GetSPCredentialForAppAndUser: creating SPOAuth2Bearer credential failed: {0}", new object[] { ex.ToString() });
				throw;
			}
			return credentials;
		}

		// Token: 0x060126AA RID: 75434 RVA: 0x00711B04 File Offset: 0x0070FD04
		internal static void AddAuthentication(WebRequest request)
		{
			ICredentials spcredentialForAppOnly = MicroServiceUtilities.GetSPCredentialForAppOnly();
			MicroServiceUtilities.AddAuthentication(request, spcredentialForAppOnly);
		}

		// Token: 0x060126AB RID: 75435 RVA: 0x00711B20 File Offset: 0x0070FD20
		private static string GetAuthenticationRealmFromServiceContext(SPServiceContext serviceContext)
		{
			string text = string.Empty;
			if (serviceContext == null)
			{
				throw new ArgumentNullException("ServiceContext");
			}
			if (!SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(serviceContext, out text))
			{
				text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(serviceContext);
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new NotSupportedException("Authentication realm cannot be empty");
			}
			ULS.SendTraceTag(20714658U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "GetAuthenticationRealmFromServiceContext: authentication realm = {0}", new object[] { text });
			return text;
		}

		// Token: 0x060126AC RID: 75436 RVA: 0x00711B98 File Offset: 0x0070FD98
		private static void AddAuthentication(WebRequest request, ICredentials credentials)
		{
			request.Credentials = credentials;
			request.PreAuthenticate = true;
			request.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
			ULS.SendTraceTag(19244503U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Getting OAuth token for url {0}", new object[] { request.RequestUri.ToString() });
		}

		// Token: 0x060126AD RID: 75437 RVA: 0x00711BF1 File Offset: 0x0070FDF1
		internal static WebRequest CreateWebRequestToMicroservice(string url, MicroServiceUtilities.RequestType requestType, byte[] requestContent, ICredentials credentials, int timeout = 10000, string contentType = "application/json;odata=verbose", bool isTimerJob = false)
		{
			if (credentials == null)
			{
				ULS.SendTraceTag(20714659U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Trying to create a request with credential being null.");
				throw new ArgumentNullException("credentials");
			}
			return MicroServiceUtilities.InternalCreateWebRequestToMicroservice(url, requestType, requestContent, credentials, timeout, contentType, isTimerJob);
		}

		// Token: 0x060126AE RID: 75438 RVA: 0x00711C26 File Offset: 0x0070FE26
		internal static WebRequest CreateAnonymousWebRequestToMicroservice(string url, MicroServiceUtilities.RequestType requestType, byte[] requestContent, int timeout = 10000, string contentType = "application/json;odata=verbose")
		{
			return MicroServiceUtilities.InternalCreateWebRequestToMicroservice(url, requestType, requestContent, null, timeout, contentType, false);
		}

		// Token: 0x060126AF RID: 75439 RVA: 0x00711C38 File Offset: 0x0070FE38
		private static WebRequest InternalCreateWebRequestToMicroservice(string url, MicroServiceUtilities.RequestType requestType, byte[] requestContent, ICredentials credentials, int timeout = 10000, string contentType = "application/json;odata=verbose", bool isTimerJob = false)
		{
			if (string.IsNullOrEmpty(url))
			{
				ULS.SendTraceTag(19138129U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Trying to create a request with url being null.");
				throw new ArgumentNullException("url");
			}
			WebRequest webRequest = null;
			if (SPContext.Current == null)
			{
				ULS.SendTraceTag(19138130U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SpContext is null, directly creating web request");
				webRequest = MicroServiceUtilities.CreateWebRequest(url);
			}
			else
			{
				webRequest = SPWebRequest.SafeCreateForMSFTHost(new Uri(url), SPContext.Current, null, "unknown");
			}
			if (webRequest == null)
			{
				return null;
			}
			if (credentials != null)
			{
				MicroServiceUtilities.AddAuthentication(webRequest, credentials);
			}
			webRequest.Method = requestType.ToString();
			webRequest.Timeout = timeout;
			webRequest.ContentType = contentType;
			Guid guid = ULS.CorrelationGetVisibleID();
			if (guid != Guid.Empty)
			{
				webRequest.Headers.Add("X-CorrelationId", guid.ToString());
			}
			if (SPMonitoredScope.Current != null)
			{
				MicroServiceUtilities.AddCorrelationVector(webRequest);
			}
			string callerStack = MicroServiceUtilities.GetCallerStack();
			webRequest.Headers["X-CallerStack"] = callerStack;
			webRequest.Headers["X-IsTimerJobRequest"] = isTimerJob.ToString();
			if (requestContent != null)
			{
				ULS.SendTraceTag(19138131U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Writing {0} bytes to stream.", new object[] { requestContent.Length });
				try
				{
					using (Stream requestStream = webRequest.GetRequestStream())
					{
						requestStream.Write(requestContent, 0, requestContent.Length);
						requestStream.Flush();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20714688U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Exception occurred when writing to request stream [url={0}]: {1}", new object[]
					{
						url,
						ex.ToString()
					});
					throw;
				}
			}
			return webRequest;
		}

		// Token: 0x060126B0 RID: 75440 RVA: 0x00711DF4 File Offset: 0x0070FFF4
		internal static void AddCorrelationVector(WebRequest request)
		{
			CorrelationVector correlationVector;
			try
			{
				correlationVector = SPMonitoredScope.Current.Vector.CreateChildVectorMayThrow();
			}
			catch (Exception ex)
			{
				ULSTraceLevel ulstraceLevel = ((ex is InvalidOperationException) ? ULSTraceLevel.High : ULSTraceLevel.Unexpected);
				correlationVector = new CorrelationVector();
				ULS.SendTraceTag(24928604U, ULSCat.msoulscat_WSS_MicroServices, ulstraceLevel, "Generated new vector '{0}' for request as creating child from vector '{1}' failed due to exception: {2}", new object[]
				{
					correlationVector,
					SPMonitoredScope.Current.Vector,
					ex
				});
			}
			request.Headers.Add("MS-CV", correlationVector.ToString());
		}

		// Token: 0x060126B1 RID: 75441 RVA: 0x00711E84 File Offset: 0x00710084
		internal static string GetCallerStack()
		{
			string text = ((SPAppRequestContext.Current != null) ? SPAppRequestContext.Current.ClientId : null);
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0}|{1}", new object[]
			{
				text ?? string.Empty,
				"SPO"
			});
			return SPHttpUtility.Base64UrlEncode(text2);
		}

		// Token: 0x060126B2 RID: 75442 RVA: 0x00711EDC File Offset: 0x007100DC
		internal static List<string> getMicroservicesRegions()
		{
			List<string> list = new List<string>();
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				ULS.SendTraceTag(19462153U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Unable to obtain the local farm.");
				return list;
			}
			SPPairedAzureRegion sppairedAzureRegion = (SPPairedAzureRegion)local.GetObject("PairedAzureRegions", local.Id, typeof(SPPairedAzureRegion));
			if (null == sppairedAzureRegion)
			{
				sppairedAzureRegion = new SPPairedAzureRegion();
			}
			if (string.IsNullOrEmpty(sppairedAzureRegion.Primary))
			{
				ULS.SendTraceTag(19462155U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "The farm does not have a primary region configured, checking the secondary.");
			}
			else
			{
				list.Add(sppairedAzureRegion.Primary);
			}
			if (string.IsNullOrEmpty(sppairedAzureRegion.Secondary))
			{
				ULS.SendTraceTag(19462156U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "The farm does not have a Secondary region configured.");
			}
			else
			{
				list.Add(sppairedAzureRegion.Secondary);
			}
			return list;
		}

		// Token: 0x060126B3 RID: 75443 RVA: 0x00711FAC File Offset: 0x007101AC
		internal static Guid addWorkItemToWorkItemQueue(DateTime deliveryDate, SPWeb web, byte[] payload, MicroServiceWorkItemProperties properties)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("addWorkItemToWorkItemQueue", TaggingUtilities.ReserveTag(21090432U), TaggingUtilities.ReserveTag(21090433U), TaggingUtilities.ReserveTag(21090434U), SPLogType.Engagement, null))
			{
				try
				{
					if (web == null)
					{
						throw new ArgumentNullException("web");
					}
					SPSite site = web.Site;
					if (site == null)
					{
						throw new ArgumentNullException("site");
					}
					if (properties == null)
					{
						throw new ArgumentNullException("properties");
					}
					properties.SiteUrl = site.Url;
					if (site.SiteSubscription != null)
					{
						properties.SiteSubscriptionId = site.SiteSubscription.Id;
					}
					Guid guid = Guid.NewGuid();
					Guid guid2 = Guid.Empty;
					ULS.SendTraceTag(21090435U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "Adding work item id: {0} to the queue url: {1}.", new object[] { guid, web.Url });
					string text = MicroServiceWorkItemPropertiesSerializer.Serialize(properties);
					guid2 = site.AddWorkItem(guid, deliveryDate, SPMicroserviceWorkItemJobDefinition.MicroserviceWIType, Guid.Empty, new Guid?(web.ID), web.Site.ID, 0, false, new Guid?(Guid.Empty), new Guid?(Guid.Empty), web.CurrentUser.ID, payload, text, new Guid?(Guid.Empty), false, true);
					if (guid2 != guid)
					{
						ULS.SendTraceTag(22365199U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Recorded work item id {0} is different from initial work item id {1} in queue url {2}.", new object[] { guid2, guid, web.Url });
					}
					spreliabilityMonitor.Success(null);
					return guid2;
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
				}
			}
			return Guid.Empty;
		}

		// Token: 0x060126B4 RID: 75444 RVA: 0x00712188 File Offset: 0x00710388
		internal static int getMicroservicesSlot(string serviceName)
		{
			bool flag;
			SPMicroserviceManifest manifest = SPMicroserviceManifest.GetManifest(serviceName, out flag, false);
			if (manifest == null)
			{
				return -1;
			}
			return manifest.Slot;
		}

		// Token: 0x060126B5 RID: 75445 RVA: 0x007121AC File Offset: 0x007103AC
		private static WebRequest CreateWebRequest(string url)
		{
			WebRequest webRequest2;
			try
			{
				if (SPContext.Current != null)
				{
					throw new InvalidOperationException("Please use SPWebRequest.SafeCreate to create web request inside SharePoint");
				}
				WebRequest webRequest = WebRequest.Create(new Uri(url));
				HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
				if (httpWebRequest == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The web request to {0} is not a HTTP request", new object[] { url }));
				}
				httpWebRequest.AllowAutoRedirect = false;
				webRequest2 = webRequest;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20714689U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "An exception has occurred while trying to create a WebRequest: requestUri='{0}'. The exception is {1}.", new object[] { url, ex });
				throw;
			}
			return webRequest2;
		}

		// Token: 0x060126B6 RID: 75446 RVA: 0x00712250 File Offset: 0x00710450
		internal static string GetFarmSettingsValue(string settingsKey)
		{
			if (SPFarm.Local != null && SPFarm.Local.InitializationSettings.ContainsKey(settingsKey))
			{
				string empty = string.Empty;
				SPFarm.Local.InitializationSettings.TryGetValue(settingsKey, out empty);
				if (!string.IsNullOrEmpty(empty))
				{
					return empty;
				}
			}
			return string.Empty;
		}

		// Token: 0x0400C253 RID: 49747
		private const string correlationVectorHeader = "X-CorrelationId";

		// Token: 0x0400C254 RID: 49748
		private const string correlationVector2Header = "MS-CV";

		// Token: 0x0400C255 RID: 49749
		private const string callerStackHeader = "X-CallerStack";

		// Token: 0x0400C256 RID: 49750
		private const string microserviceDebugHostUrlSettingsKey = "{0}ServiceHostUrl";

		// Token: 0x0400C257 RID: 49751
		private const string microserviceDebugTenantIdSettingsKey = "{0}ServiceTenantId";

		// Token: 0x0400C258 RID: 49752
		private const string spoServerId = "SPO";

		// Token: 0x0400C259 RID: 49753
		internal const string defaultContentType = "application/json;odata=verbose";

		// Token: 0x0400C25A RID: 49754
		internal const int defaultWebRequestTimeout = 10000;

		// Token: 0x0400C25B RID: 49755
		internal const string workItemQueueUrlHeader = "X-WorkItemQueueUrl";

		// Token: 0x0400C25C RID: 49756
		internal const string workItemIdHeader = "X-WorkItemId";

		// Token: 0x0400C25D RID: 49757
		internal const string workItemQueueSiteIdHeader = "X-WorkItemQueueSiteId";

		// Token: 0x0400C25E RID: 49758
		internal const string workItemQueueWebIdHeader = "X-WorkItemQueueWebId";

		// Token: 0x0400C25F RID: 49759
		internal const string workItemContentDbHeader = "X-WorkItemContentDb";

		// Token: 0x0400C260 RID: 49760
		internal const string workItemExecutionCount = "X-WorkItemExecutionCount";

		// Token: 0x0400C261 RID: 49761
		internal const string workItemCreationTime = "X-WorkItemCreationTime";

		// Token: 0x0400C262 RID: 49762
		internal const string isTimerJobRequestHeader = "X-IsTimerJobRequest";

		// Token: 0x0400C263 RID: 49763
		private static readonly Guid DisableFarmSettingForMicroServiceHostUrl = new Guid("C8A7D0B1-8813-409D-9FE5-604CA6056B75");

		// Token: 0x02001D17 RID: 7447
		[ClientCallableType(ServerTypeId = "{4927547B-C12A-4798-8DBF-D6A6BA5F60F4}")]
		internal enum RequestType
		{
			// Token: 0x0400C265 RID: 49765
			GET,
			// Token: 0x0400C266 RID: 49766
			POST,
			// Token: 0x0400C267 RID: 49767
			PUT,
			// Token: 0x0400C268 RID: 49768
			DELETE
		}
	}
}
