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

namespace Microsoft.SharePoint.MicroService;

[ClientCallableType(ServerTypeId = "{31B922BF-3792-4F68-B6B4-5BE0B64A0F08}")]
internal static class MicroServiceUtilities
{
	[ClientCallableType(ServerTypeId = "{4927547B-C12A-4798-8DBF-D6A6BA5F60F4}")]
	internal enum RequestType
	{
		GET,
		POST,
		PUT,
		DELETE
	}

	private const string correlationVectorHeader = "X-CorrelationId";

	private const string correlationVector2Header = "MS-CV";

	private const string callerStackHeader = "X-CallerStack";

	private const string microserviceDebugHostUrlSettingsKey = "{0}ServiceHostUrl";

	private const string microserviceDebugTenantIdSettingsKey = "{0}ServiceTenantId";

	private const string spoServerId = "SPO";

	internal const string defaultContentType = "application/json;odata=verbose";

	internal const int defaultWebRequestTimeout = 10000;

	internal const string workItemQueueUrlHeader = "X-WorkItemQueueUrl";

	internal const string workItemIdHeader = "X-WorkItemId";

	internal const string workItemQueueSiteIdHeader = "X-WorkItemQueueSiteId";

	internal const string workItemQueueWebIdHeader = "X-WorkItemQueueWebId";

	internal const string workItemContentDbHeader = "X-WorkItemContentDb";

	internal const string workItemExecutionCount = "X-WorkItemExecutionCount";

	internal const string workItemCreationTime = "X-WorkItemCreationTime";

	internal const string isTimerJobRequestHeader = "X-IsTimerJobRequest";

	private static readonly Guid DisableFarmSettingForMicroServiceHostUrl = new Guid("C8A7D0B1-8813-409D-9FE5-604CA6056B75");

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

	internal static string GetSharePointEnvironment()
	{
		string empty = string.Empty;
		if (SPFarm.Local == null)
		{
			ULS.SendTraceTag(18358424u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Farm is null.");
			return string.Empty;
		}
		if (SPUtility.TryGetGridInformation(SPFarm.Local, out var environmentType, out var environmentSubtype, out var _, out var _, out var dogfoodFarmConnectedToProdAAD))
		{
			if (string.IsNullOrEmpty(environmentType))
			{
				ULS.SendTraceTag(19462150u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Environment can't be retrieved.");
				return string.Empty;
			}
			if (dogfoodFarmConnectedToProdAAD)
			{
				return "spdf";
			}
			switch (environmentType.ToLower())
			{
			case "devbox":
				return "test";
			default:
				if (environmentSubtype == null)
				{
					ULS.SendTraceTag(19462151u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Environment can't be retrieved.");
					return string.Empty;
				}
				return environmentSubtype.ToLower();
			}
		}
		ULS.SendTraceTag(18358426u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can't retrieve environment information from farm.");
		return string.Empty;
	}

	public static List<string> GetServiceEndpointUrl(string serviceName)
	{
		return GetServiceEndpointUrl(serviceName, publicFacingUrl: true);
	}

	internal static List<string> GetServiceInternalEndpointUrl(string serviceName)
	{
		return GetServiceEndpointUrl(serviceName, publicFacingUrl: false);
	}

	internal static List<string> GetServiceEndpointUrl(string serviceName, bool publicFacingUrl)
	{
		List<string> microservicesRegions = getMicroservicesRegions();
		if (microservicesRegions == null || microservicesRegions.Count == 0)
		{
			ULS.SendTraceTag(18358428u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can't get list of microservice region locations.");
			return null;
		}
		string empty = string.Empty;
		string sharePointEnvironment = GetSharePointEnvironment();
		if (string.IsNullOrEmpty(sharePointEnvironment))
		{
			ULS.SendTraceTag(18358429u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can't retrieve correct environment subtype");
			return null;
		}
		switch (sharePointEnvironment)
		{
		case "test":
			empty = "d";
			break;
		case "prodbubble":
			empty = "b";
			break;
		case "prod":
		case "dprod":
			empty = "p";
			break;
		case "edog":
			empty = "d";
			break;
		case "spdf":
			empty = "s";
			break;
		default:
			empty = string.Empty;
			break;
		}
		if (string.IsNullOrEmpty(empty))
		{
			ULS.SendTraceTag(18358430u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can't retrieve correct environment subtype for the targetEnvironmentSubtype [{0}]", sharePointEnvironment);
			return null;
		}
		int num = -1;
		num = getMicroservicesSlot(serviceName);
		if (-1 == num)
		{
			ULS.SendTraceTag(19462152u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Unable to find the Slot manifest for [{0}]!", serviceName);
			return null;
		}
		List<string> list = new List<string>();
		foreach (string item in microservicesRegions)
		{
			if (publicFacingUrl && UseEdgeUrl)
			{
				list.Add(string.Format(CultureInfo.InvariantCulture, "https://{0}{1}{2}{3}{4}.svc.ms", item, num, "-", serviceName, empty));
			}
			else
			{
				list.Add(string.Format(CultureInfo.InvariantCulture, "https://{0}{1}{2}{3}{4}.svc.ms", item, num, ".", serviceName, empty));
			}
		}
		return list;
	}

	internal static List<string> GetServiceEndpointUrlWithCookie(string serviceName)
	{
		List<string> list = new List<string>();
		if (!SPKillSwitch.IsActivated(DisableFarmSettingForMicroServiceHostUrl, "6/9/2017", "ODWeb_FarmSettingForMicroServiceServiceHostUrl"))
		{
			string settingsKey = string.Format(CultureInfo.InvariantCulture, "{0}ServiceHostUrl", new object[1] { serviceName });
			string farmSettingsValue = GetFarmSettingsValue(settingsKey);
			if (!string.IsNullOrEmpty(farmSettingsValue))
			{
				list.Add(farmSettingsValue);
				return list;
			}
		}
		Uri uri = RedirectCookieUri(serviceName);
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NotificationMicroserviceDebug) && uri != null)
		{
			list.Add(uri.ToString());
		}
		else
		{
			list = GetServiceEndpointUrl(serviceName);
		}
		return list;
	}

	internal static Uri RedirectCookieUri(string serviceName)
	{
		Uri result = null;
		if (SPContext.Current != null)
		{
			HttpRequest request = SPContext.Current.HttpRequestContext.Request;
			HttpCookie httpCookie = request.Cookies[serviceName];
			if (httpCookie != null)
			{
				string uriString = (httpCookie.Value.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? httpCookie.Value : (SPAlternateUrl.ContextUri.Scheme + "://" + httpCookie.Value));
				if (Uri.TryCreate(uriString, UriKind.Absolute, out result))
				{
					result = SPAlternateUrl.FixupScheme(result, request);
				}
			}
		}
		return result;
	}

	internal static string GetMicroserviceSharePointTenantId(string serviceName, SPServiceContext serviceContext = null)
	{
		if (!SPKillSwitch.IsActivated(DisableFarmSettingForMicroServiceHostUrl, "6/9/2017", "ODWeb_FarmSettingForMicroServiceServiceHostUrl"))
		{
			string settingsKey = string.Format(CultureInfo.InvariantCulture, "{0}ServiceTenantId", new object[1] { serviceName });
			string farmSettingsValue = GetFarmSettingsValue(settingsKey);
			if (!string.IsNullOrEmpty(farmSettingsValue))
			{
				return farmSettingsValue;
			}
		}
		if (serviceContext == null)
		{
			serviceContext = GetServiceContext();
		}
		return SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
	}

	internal static SPServiceContext GetServiceContext()
	{
		SPServiceContext sPServiceContext = SPServiceContext.Current;
		if (sPServiceContext == null)
		{
			sPServiceContext = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
		}
		return sPServiceContext;
	}

	internal static ICredentials GetSPCredentialForAppOnly()
	{
		return GetSPCredentialForAppOnly(SPServiceContext.Current);
	}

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
		return GetSPCredentialForAppOnly(context);
	}

	internal static ICredentials GetSPCredentialForAppOnly(SPServiceContext serviceContext)
	{
		if (serviceContext == null)
		{
			throw new InvalidOperationException("Cannot find service context");
		}
		try
		{
			string authenticationRealm = GetAuthenticationRealmFromServiceContext(serviceContext);
			ICredentials credentials = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (new SPServiceContextScope(serviceContext))
				{
					credentials = SPOAuth2BearerCredentials.CreateESTSCredential(SPIdentityContext.Current, null, authenticationRealm);
				}
			});
			return credentials;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20714656u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Unexpected, "GetSPCredentialForAppOnly: creating SPOAuth2Bearer credential failed: {0}", ex.ToString());
			throw;
		}
	}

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
		try
		{
			string authenticationRealmFromServiceContext = GetAuthenticationRealmFromServiceContext(context);
			SPIdentityContext sPIdentityContext = SPIdentityContext.Create(userToken);
			if (sPIdentityContext != null)
			{
				ULS.SendTraceTag(21599437u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "GetSPCredentialForAppAndUser: created SPIdentityContext credential: isAppOnly={0}, isElevated={1}. [{2}]", sPIdentityContext.IsAppOnly, sPIdentityContext.IsElevated, sPIdentityContext.ToString());
			}
			else
			{
				ULS.SendTraceTag(21599438u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "GetSPCredentialForAppAndUser: current identity context is NULL");
			}
			using (new SPServiceContextScope(context))
			{
				return SPOAuth2BearerCredentials.CreateESTSCredential(sPIdentityContext, null, authenticationRealmFromServiceContext);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20714657u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Unexpected, "GetSPCredentialForAppAndUser: creating SPOAuth2Bearer credential failed: {0}", ex.ToString());
			throw;
		}
	}

	internal static void AddAuthentication(WebRequest request)
	{
		ICredentials sPCredentialForAppOnly = GetSPCredentialForAppOnly();
		AddAuthentication(request, sPCredentialForAppOnly);
	}

	private static string GetAuthenticationRealmFromServiceContext(SPServiceContext serviceContext)
	{
		string authenticationRealm = string.Empty;
		if (serviceContext == null)
		{
			throw new ArgumentNullException("ServiceContext");
		}
		if (!SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(serviceContext, out authenticationRealm))
		{
			authenticationRealm = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(serviceContext);
		}
		if (string.IsNullOrEmpty(authenticationRealm))
		{
			throw new NotSupportedException("Authentication realm cannot be empty");
		}
		ULS.SendTraceTag(20714658u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "GetAuthenticationRealmFromServiceContext: authentication realm = {0}", authenticationRealm);
		return authenticationRealm;
	}

	private static void AddAuthentication(WebRequest request, ICredentials credentials)
	{
		request.Credentials = credentials;
		request.PreAuthenticate = true;
		request.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		ULS.SendTraceTag(19244503u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Getting OAuth token for url {0}", request.RequestUri.ToString());
	}

	internal static WebRequest CreateWebRequestToMicroservice(string url, RequestType requestType, byte[] requestContent, ICredentials credentials, int timeout = 10000, string contentType = "application/json;odata=verbose", bool isTimerJob = false)
	{
		if (credentials == null)
		{
			ULS.SendTraceTag(20714659u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Trying to create a request with credential being null.");
			throw new ArgumentNullException("credentials");
		}
		return InternalCreateWebRequestToMicroservice(url, requestType, requestContent, credentials, timeout, contentType, isTimerJob);
	}

	internal static WebRequest CreateAnonymousWebRequestToMicroservice(string url, RequestType requestType, byte[] requestContent, int timeout = 10000, string contentType = "application/json;odata=verbose")
	{
		return InternalCreateWebRequestToMicroservice(url, requestType, requestContent, null, timeout, contentType);
	}

	private static WebRequest InternalCreateWebRequestToMicroservice(string url, RequestType requestType, byte[] requestContent, ICredentials credentials, int timeout = 10000, string contentType = "application/json;odata=verbose", bool isTimerJob = false)
	{
		if (string.IsNullOrEmpty(url))
		{
			ULS.SendTraceTag(19138129u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Trying to create a request with url being null.");
			throw new ArgumentNullException("url");
		}
		WebRequest webRequest = null;
		if (SPContext.Current == null)
		{
			ULS.SendTraceTag(19138130u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SpContext is null, directly creating web request");
			webRequest = CreateWebRequest(url);
		}
		else
		{
			webRequest = SPWebRequest.SafeCreateForMSFTHost(new Uri(url), SPContext.Current);
		}
		if (webRequest == null)
		{
			return null;
		}
		if (credentials != null)
		{
			AddAuthentication(webRequest, credentials);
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
			AddCorrelationVector(webRequest);
		}
		string callerStack = GetCallerStack();
		webRequest.Headers["X-CallerStack"] = callerStack;
		webRequest.Headers["X-IsTimerJobRequest"] = isTimerJob.ToString();
		if (requestContent != null)
		{
			ULS.SendTraceTag(19138131u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "Writing {0} bytes to stream.", requestContent.Length);
			try
			{
				using Stream stream = webRequest.GetRequestStream();
				stream.Write(requestContent, 0, requestContent.Length);
				stream.Flush();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20714688u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Exception occurred when writing to request stream [url={0}]: {1}", url, ex.ToString());
				throw;
			}
		}
		return webRequest;
	}

	internal static void AddCorrelationVector(WebRequest request)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		CorrelationVector val;
		try
		{
			val = SPMonitoredScope.Current.Vector.CreateChildVectorMayThrow();
		}
		catch (Exception ex)
		{
			ULSTraceLevel level = ((ex is InvalidOperationException) ? ULSTraceLevel.High : ULSTraceLevel.Unexpected);
			val = new CorrelationVector();
			ULS.SendTraceTag(24928604u, ULSCat.msoulscat_WSS_MicroServices, level, "Generated new vector '{0}' for request as creating child from vector '{1}' failed due to exception: {2}", val, SPMonitoredScope.Current.Vector, ex);
		}
		request.Headers.Add("MS-CV", ((object)val).ToString());
	}

	internal static string GetCallerStack()
	{
		string text = ((SPAppRequestContext.Current != null) ? SPAppRequestContext.Current.ClientId : null);
		string value = string.Format(CultureInfo.InvariantCulture, "{0}|{1}", new object[2]
		{
			text ?? string.Empty,
			"SPO"
		});
		return SPHttpUtility.Base64UrlEncode(value);
	}

	internal static List<string> getMicroservicesRegions()
	{
		List<string> list = new List<string>();
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			ULS.SendTraceTag(19462153u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Unable to obtain the local farm.");
			return list;
		}
		SPPairedAzureRegion sPPairedAzureRegion = (SPPairedAzureRegion)local.GetObject("PairedAzureRegions", local.Id, typeof(SPPairedAzureRegion));
		if (null == sPPairedAzureRegion)
		{
			sPPairedAzureRegion = new SPPairedAzureRegion();
		}
		if (string.IsNullOrEmpty(sPPairedAzureRegion.Primary))
		{
			ULS.SendTraceTag(19462155u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "The farm does not have a primary region configured, checking the secondary.");
		}
		else
		{
			list.Add(sPPairedAzureRegion.Primary);
		}
		if (string.IsNullOrEmpty(sPPairedAzureRegion.Secondary))
		{
			ULS.SendTraceTag(19462156u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "The farm does not have a Secondary region configured.");
		}
		else
		{
			list.Add(sPPairedAzureRegion.Secondary);
		}
		return list;
	}

	internal static Guid addWorkItemToWorkItemQueue(DateTime deliveryDate, SPWeb web, byte[] payload, MicroServiceWorkItemProperties properties)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("addWorkItemToWorkItemQueue", TaggingUtilities.ReserveTag(21090432u), TaggingUtilities.ReserveTag(21090433u), TaggingUtilities.ReserveTag(21090434u)))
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
				Guid empty = Guid.Empty;
				ULS.SendTraceTag(21090435u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "Adding work item id: {0} to the queue url: {1}.", guid, web.Url);
				string strTextPayload = MicroServiceWorkItemPropertiesSerializer.Serialize(properties);
				empty = site.AddWorkItem(guid, deliveryDate, SPMicroserviceWorkItemJobDefinition.MicroserviceWIType, Guid.Empty, web.ID, web.Site.ID, 0, fSetWebId: false, Guid.Empty, Guid.Empty, web.CurrentUser.ID, payload, strTextPayload, Guid.Empty, useExponentialRetryBackOff: false, noAdminCheck: true);
				if (empty != guid)
				{
					ULS.SendTraceTag(22365199u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Recorded work item id {0} is different from initial work item id {1} in queue url {2}.", empty, guid, web.Url);
				}
				sPReliabilityMonitor.Success();
				return empty;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
			}
		}
		return Guid.Empty;
	}

	internal static int getMicroservicesSlot(string serviceName)
	{
		bool isLocalManifest;
		return SPMicroserviceManifest.GetManifest(serviceName, out isLocalManifest)?.Slot ?? (-1);
	}

	private static WebRequest CreateWebRequest(string url)
	{
		try
		{
			if (SPContext.Current != null)
			{
				throw new InvalidOperationException("Please use SPWebRequest.SafeCreate to create web request inside SharePoint");
			}
			WebRequest webRequest = WebRequest.Create(new Uri(url));
			if (!(webRequest is HttpWebRequest httpWebRequest))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The web request to {0} is not a HTTP request", new object[1] { url }));
			}
			httpWebRequest.AllowAutoRedirect = false;
			return webRequest;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20714689u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "An exception has occurred while trying to create a WebRequest: requestUri='{0}'. The exception is {1}.", url, ex);
			throw;
		}
	}

	internal static string GetFarmSettingsValue(string settingsKey)
	{
		if (SPFarm.Local != null && SPFarm.Local.InitializationSettings.ContainsKey(settingsKey))
		{
			string value = string.Empty;
			SPFarm.Local.InitializationSettings.TryGetValue(settingsKey, out value);
			if (!string.IsNullOrEmpty(value))
			{
				return value;
			}
		}
		return string.Empty;
	}
}
