using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Web;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Xml;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.Office.Audit;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.AzureTelemetry;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Service;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Client;

internal sealed class SPClientServiceHost : ClientServiceHost
{
	private class SPClientServiceActionMonitoredScope : SPMonitoredScope, IClientServiceMonitoredScope, IDisposable
	{
		private MonitoredScopeType m_monitoredScopeType;

		private string m_name;

		private string m_description;

		private SPClientServiceActionUsageEntry m_usageEntry;

		private SPClientServiceHost m_clientServiceHost;

		public SPClientServiceActionMonitoredScope(MonitoredScopeType monitoredScopeType, string name, uint maximumExecutionTime, SPClientServiceHost clientServiceHost, string description, params ISPScopedPerformanceMonitor[] monitors)
			: base(name, maximumExecutionTime, monitors)
		{
			m_monitoredScopeType = monitoredScopeType;
			m_name = name;
			m_description = description;
			if (clientServiceHost == null)
			{
				throw new ArgumentNullException("clientServiceHost");
			}
			m_clientServiceHost = clientServiceHost;
			m_usageEntry = new SPClientServiceActionUsageEntry();
			int num = ((m_clientServiceHost.m_actions != null) ? m_clientServiceHost.m_actions.Count : 0);
			m_usageEntry.ActionOrder = num + 1;
			if (monitoredScopeType == MonitoredScopeType.Api)
			{
				ULS.SendTraceTag(1664732u, ULSCat.msoulscat_WSS_CsomApi, ULSTraceLevel.Verbose, "Entering " + name);
			}
			else
			{
				ULS.SendTraceTag(2185099u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Entering " + name);
			}
		}

		public void LogException(Exception ex)
		{
			ULS.SendTraceTag(1872923u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Exception occured in scope {0}. Exception={1}", m_name, ex.ToString());
			if (m_clientServiceHost.UsageMonitorEnabled)
			{
				m_usageEntry.ExceptionDetails = ex.ToString();
				ErrorInformation errorInformation = ClientMethodsProcessor.GetErrorInformation(ex, m_clientServiceHost);
				if (errorInformation != null)
				{
					m_usageEntry.ErrorCode = errorInformation.ErrorCode;
				}
			}
		}

		protected override void OnDisposing()
		{
			base.OnDisposing();
			if (m_monitoredScopeType == MonitoredScopeType.Api)
			{
				ULS.SendTraceTag(1664733u, ULSCat.msoulscat_WSS_CsomApi, ULSTraceLevel.Verbose, "Leaving " + m_name);
			}
			else
			{
				ULS.SendTraceTag(2185100u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Leaving " + m_name);
			}
			if (m_clientServiceHost.UsageMonitorEnabled && m_monitoredScopeType == MonitoredScopeType.Api)
			{
				m_usageEntry.RequestId = m_clientServiceHost.RequestId;
				m_usageEntry.ActionName = m_name.ToLowerInvariant();
				ISPScopedPerformanceMonitor iSPScopedPerformanceMonitor = null;
				iSPScopedPerformanceMonitor = GetMonitor<SPExecutionTimeCounter>();
				m_usageEntry.Duration = Convert.ToInt64(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				m_usageEntry.StartTime = ((SPExecutionTimeCounter)iSPScopedPerformanceMonitor).StartTime;
				iSPScopedPerformanceMonitor = GetMonitor<SPSqlQueryCounter>();
				m_usageEntry.QueryCount = Convert.ToInt32(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
				m_usageEntry.QueryDurationSum = Convert.ToInt64((iSPScopedPerformanceMonitor as SPSqlQueryCounter).TotalDuration);
				iSPScopedPerformanceMonitor = GetMonitor<SPCPUCycleCounter>();
				m_usageEntry.CPUDuration = Convert.ToInt64((iSPScopedPerformanceMonitor as SPCPUCycleCounter).ValueInMS);
				iSPScopedPerformanceMonitor = GetMonitor<SPMemoryCounter>();
				if (iSPScopedPerformanceMonitor != null)
				{
					m_usageEntry.ManagedMemoryBytes = (iSPScopedPerformanceMonitor as SPMemoryCounter).ManagedBytes;
					m_usageEntry.ManagedMemoryBytesLOH = (iSPScopedPerformanceMonitor as SPMemoryCounter).ManagedBytesLOH;
				}
				if (!string.IsNullOrEmpty(m_description))
				{
					m_usageEntry.Description = m_description;
				}
				m_clientServiceHost.AddActionUsageEntry(m_usageEntry);
			}
		}
	}

	private class ServerStubAssemblyInfo
	{
		public string Name;

		public bool SupportAppAuth;

		public bool IsFlightalbe;
	}

	private const string XNameSupportAppAuth = "SupportAppAuth";

	private const string XNameIsFlightable = "IsFlightalbe";

	private const string ServerStubName = "ServerStub";

	private const string ClientTagHeaderName = "X-ClientService-ClientTag";

	private const string ServerStateHeaderName = "X-SP-SERVERSTATE";

	private const int HttpStatusCodeLocked = 423;

	private const int HttpStatusCodeTooManyRequests = 429;

	private const string HttpStatusTooManyRequests = "Too Many Requests";

	private const string ADDITIONALCLIENTCALLABLEPROXYLIBRARIES = "AdditionalClientcallableProxyLibraries";

	private const int MinExecutionDurationMillisecond = 1;

	private const int MaximumFileSizeLimitInMB = 250;

	private const string ODataCompliantHeaderName = "ODataCompliant";

	private static readonly string[] BypassOpenWebPermissionCheckUriWhiteList = new string[5] { "sp.oauth.nativeclient/authenticate", "GroupSiteManager/Create", "GroupSiteManager/GetSiteStatus", "GroupSiteManager/Notebook", "SPHomeService/Context" };

	private static readonly string[] BypassOpenWebPermissionCheckPrefixWhiteList = new string[1] { "v2.0/" };

	private static readonly string[] BypassOpenWebPermissionCheckPrefixWhiteList_KillSwitchOnly = new string[9] { "v2.0/drives/", "v2.0/drives(", "v2.0/sites/", "v2.0/sites(", "v2.0/sharePoint:", "v2.0/sharePoint/sites/", "v2.0/sharePoint/sites(", "v2.0/shares/", "v2.0/shares(" };

	private static readonly Regex RenderListDataRegex = new Regex(".*/RenderListDataAsStream");

	private ClientServiceHost m_previous;

	private SPObjectModelTypeCollection m_restrictedTypes;

	private bool m_needsCheckBlockedGetProperty;

	private bool m_needsCheckBlockedSetProperty;

	private bool m_needsCheckBlockedMethod;

	private SPObjectModelTypeCollection m_anonymousRestrictedTypes;

	private bool m_anonymousNeedsCheckBlockedGetProperty;

	private bool m_anonymousNeedsCheckBlockedSetProperty;

	private bool m_anonymousNeedsCheckBlockedMethod;

	private ClientCallableSettings m_settings;

	private ClientRequestServiceSettings m_serviceSettings;

	private bool? m_catchAccessDeniedExceptionOrignalValue;

	private SPMaxSPRequestResourcesScope m_sprequestResourcesScope;

	private string m_restPath;

	private SPWeb m_web;

	private static HashSet<Assembly> s_appAuthAssemblies;

	private static bool s_shouldChargeResource;

	private Stopwatch m_stopwatch;

	private List<SPClientServiceActionUsageEntry> m_actions;

	private Guid m_requestId;

	private bool m_usageMonitorEnabled;

	private int m_executionTimeThreshold;

	private string m_exceptionDetails = "";

	private int m_errorCode;

	private bool m_isRestRequest;

	private bool m_logActionsIfHasRequestException;

	private DateTime m_startTime;

	private string m_applicationName = "";

	private SPClientServiceRequestUsageEntry m_usageEntry;

	private bool m_hasUseRemoteAPIs;

	private bool m_isSignInAnonymousUser;

	private bool m_shouldAdditionallyCheckUseRemoteAPIs;

	internal static readonly Guid ClearWwwAuthenticateHeaderNtlm = new Guid("c811fd89-f309-43f2-9cf6-1ca762c73ae3");

	internal static readonly Guid VroomXGeoKillSwitch_WebPermissionCheck = new Guid("9ABA1BB7-02DC-45C5-942C-49D72836174F");

	private static readonly Guid LogMissedCorsProcessingKillSwitch = Guid.Parse("85bc6a9c-4a94-4536-93f7-d3f6dcf3b362");

	private static char[] s_commaSeparator = new char[1] { ',' };

	private static char[] s_equalsSeparator = new char[1] { '=' };

	private Dictionary<Type, ServerStub> m_typeToServerProxyMap = new Dictionary<Type, ServerStub>();

	private Dictionary<Assembly, Dictionary<Type, ServerStub>> m_assemblyToTypeMap = new Dictionary<Assembly, Dictionary<Type, ServerStub>>();

	private static HashSet<string> s_flightalbeTypeHashSet = new HashSet<string>();

	private static readonly Guid s_CheckBaseClassRestfulKillSwitch = new Guid("824dee49-4c00-4ab4-8453-75c52b543b01");

	private static readonly Guid s_ExpandoFieldQueryKillSwitch = new Guid("c0dd8130-b38a-4fba-bafe-fe1912d7eca0");

	private static readonly Guid s_ClientExpectMultiValueNullToEmptyArrayKillSwitch = new Guid("9475a37f-9d99-4986-8c27-19b0ff0e1bfd");

	private static string[] s_clientUserAgentsExpectingEmptyArray = new string[1] { "Microsoft.Data.Mashup" };

	internal Guid RequestId => m_requestId;

	internal bool UsageMonitorEnabled => m_usageMonitorEnabled;

	public override TimeSpan ExecutionTimeout
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			SPWebApplication context = SPWebApplication.Context;
			if (context != null)
			{
				return context.ClientCallableSettings.ExecutionTimeout;
			}
			return SPClientCallableSettings.DefaultExecutionTimeout;
		}
	}

	public override Uri ServiceBaseUri
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (m_web == null)
			{
				string text = SPAlternateUrl.ContextUri.ToString();
				int num = text.IndexOf("/_vti_bin/", StringComparison.OrdinalIgnoreCase);
				if (num < 0)
				{
					num = text.IndexOf("/_api", StringComparison.OrdinalIgnoreCase);
				}
				if (num < 0)
				{
					return new Uri(SPAlternateUrl.ContextUri, "/_api/");
				}
				text = text.Substring(0, num);
				text += "/_api/";
				return new Uri(text, UriKind.Absolute);
			}
			string uriString = m_web.Url + "/_api/";
			return new Uri(uriString, UriKind.Absolute);
		}
	}

	protected override bool IsAnonymousRequest
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			HttpContext current = HttpContext.Current;
			bool flag2;
			if (current != null)
			{
				bool flag = current.User != null && current.User.Identity != null && current.User.Identity.IsAuthenticated;
				flag2 = !flag;
			}
			else
			{
				flag2 = false;
			}
			if (!flag2 && SPSecurity.ApplicationPrincipal != null && SPSecurity.ApplicationPrincipal.DelegatedUserToken != null && SPSecurity.ApplicationPrincipal.DelegatedUserToken.BinaryToken == null)
			{
				flag2 = true;
			}
			return flag2;
		}
	}

	protected override bool ShouldCheckRequiredResourceRight
	{
		protected internal get
		{
			return m_shouldAdditionallyCheckUseRemoteAPIs;
		}
	}

	public override IEnumerable<string> ProxyAssemblyNames
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			List<string> list = new List<string>();
			if (m_previous != null)
			{
				IEnumerable<string> proxyAssemblyNames = m_previous.ProxyAssemblyNames;
				if (proxyAssemblyNames != null)
				{
					list.AddRange(proxyAssemblyNames);
				}
			}
			SPWebApplication currentWebApplication = GetCurrentWebApplication();
			foreach (SPClientCallableProxyLibrary proxyLibrary in currentWebApplication.ClientCallableSettings.ProxyLibraries)
			{
				string assemblyName = proxyLibrary.AssemblyName;
				if (!string.IsNullOrEmpty(assemblyName))
				{
					list.Add(assemblyName);
				}
			}
			GetRegisteredClientCallableProxyLibrariesFromSetupDirectory(list, null);
			return list;
		}
	}

	public override ClientCallableSettings ClientCallableSettings
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_settings;
		}
	}

	public override ClientRequestServiceSettings ClientRequestServiceSettings
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (m_serviceSettings == null)
			{
				m_serviceSettings = new ClientRequestServiceSettings();
				int num = SPWebService.ContentService.ClientRequestServiceSettings.MaxReceivedMessageSize;
				if (SPWebApplication.Context != null)
				{
					int num2 = Math.Min(SPWebApplication.Context.MaximumFileSize, 250);
					int num3 = num2 * 1024 * 1024;
					if (num <= 0 || num > num3)
					{
						num = num3;
					}
				}
				m_serviceSettings.MaxReceivedMessageSize = num;
				m_serviceSettings.MaxParseMessageSize = SPWebService.ContentService.ClientRequestServiceSettings.MaxParseMessageSize;
			}
			return m_serviceSettings;
		}
	}

	protected override string TraceCorrelationId
	{
		protected internal get
		{
			return ULS.CorrelationGetVisibleID().ToString();
		}
	}

	public SPClientServiceHost()
	{
		m_settings = new ClientCallableSettings();
		m_actions = new List<SPClientServiceActionUsageEntry>();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetUserID()
	{
		if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.CurrentUser == null)
		{
			return null;
		}
		return SPContext.Current.Web.CurrentUser.LoginName;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetInstallPath()
	{
		return SPUtility.GetCurrentGenericSetupPath("CompMgr");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetCookie()
	{
		if (SPContext.Current == null || SPContext.Current.HttpRequestContext == null || SPContext.Current.HttpRequestContext.Request == null)
		{
			return null;
		}
		HttpRequest request = SPContext.Current.HttpRequestContext.Request;
		HttpCookie httpCookie = request.Cookies["srr"];
		if (httpCookie != null)
		{
			return httpCookie.Value;
		}
		return "unknown";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetTenant()
	{
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			return null;
		}
		return SPContext.Current.Web.Url;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetThumbprint()
	{
		return SPFarm.Local.InitializationSettings.GetValueOrDefault<string>("Security_CloudVaultCertThumbprint", null);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string GetRing()
	{
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override IDisposable CMRevertToSelf()
	{
		return SecurityContext.RevertToSelf();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Initialize(ClientServiceHost previous)
	{
		m_previous = previous;
	}

	protected internal override void InitRESTfulRequestPath(string path)
	{
		m_restPath = path;
		m_isRestRequest = true;
	}

	protected internal override void SendAccessDeniedHeader()
	{
		WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.Unauthorized;
		if (HttpContext.Current != null)
		{
			HttpContext.Current.Response.StatusCode = 401;
			HttpContext.Current.Items["Send401ForceAuthenticationContextItemKey"] = true;
			ULS.SendTraceTag(36964493u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Sending 401 response.");
		}
	}

	private void UpdateContextUriWithoutVtiBin()
	{
		HttpContext current = HttpContext.Current;
		if (current != null && current.Items["DefaultSPContext"] is SPContext)
		{
			ULS.SendTraceTag(5863310u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "There is an existing SPContext.Current");
		}
		if (SPControl.FreeContextObjects(current))
		{
			ULS.SendTraceTag(1075009u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "There are existing context object.");
		}
		Uri contextUri = SPAlternateUrl.ContextUri;
		string text = contextUri.PathAndQuery;
		int num = text.IndexOf("/_vti_bin", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			num = text.IndexOf("/_api", StringComparison.OrdinalIgnoreCase);
		}
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		if (!text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text = "/" + text;
		}
		Uri uri = new Uri(contextUri, text);
		ULS.SendTraceTag(1075010u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Resetting contextUri from {0} to {1}", contextUri, uri);
		SPAlternateUrl.SetContextUri(uri);
		if (current != null)
		{
			contextUri = SPAlternateUrl.GetContextUri(current);
			if (!uri.Equals(contextUri))
			{
				ULS.SendTraceTag(5863311u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "ExpectedContextUri={0}, ActualContextUri={1}", uri, contextUri);
			}
		}
	}

	private bool ShouldCheckWebOpenPermissions()
	{
		if (!string.IsNullOrEmpty(m_restPath))
		{
			string[] bypassOpenWebPermissionCheckUriWhiteList = BypassOpenWebPermissionCheckUriWhiteList;
			foreach (string a in bypassOpenWebPermissionCheckUriWhiteList)
			{
				if (string.Equals(a, m_restPath, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
			if (!SPKillSwitch.IsActivated(VroomXGeoKillSwitch_WebPermissionCheck, "10/20/2017", "VroomXGeoKillSwitch_WebPermissionCheck"))
			{
				string[] bypassOpenWebPermissionCheckPrefixWhiteList = BypassOpenWebPermissionCheckPrefixWhiteList;
				foreach (string value in bypassOpenWebPermissionCheckPrefixWhiteList)
				{
					if (m_restPath.StartsWith(value, StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
				}
			}
			else
			{
				string[] bypassOpenWebPermissionCheckPrefixWhiteList_KillSwitchOnly = BypassOpenWebPermissionCheckPrefixWhiteList_KillSwitchOnly;
				foreach (string value2 in bypassOpenWebPermissionCheckPrefixWhiteList_KillSwitchOnly)
				{
					if (m_restPath.StartsWith(value2, StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	private bool OnBeginRequestInternal()
	{
		ULS.SendTraceTag(5595652u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "SPClientServiceHost.OnBeginRequest Begin");
		ULS.SendTraceTag(1664730u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Begin CSOM Request ManagedThreadId={0}, NativeThreadId={1}", Thread.CurrentThread.ManagedThreadId, UnsafeNativeMethods.GetCurrentThreadId());
		m_stopwatch = new Stopwatch();
		m_stopwatch.Start();
		HttpContext current = HttpContext.Current;
		try
		{
			SPAggregateResourceTally.CheckCurrent(SPResourceKind.ClientServiceRequestDuration, 1);
		}
		catch (SPResourceBudgetExceededException ex)
		{
			string appId = null;
			string userId = null;
			Guid tenantId = Guid.Empty;
			GetInfoForLogging(current, out appId, out userId, out tenantId);
			ULS.SendTraceTag(2213454u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "ResourceBudgetExceeded, sending throttled status code. AppId={0}, User={1}, Tenant={2}, Exception={3}", appId, userId, tenantId, ex.ToString());
			WebOperationContext.Current.OutgoingResponse.StatusCode = (HttpStatusCode)429;
			WebOperationContext.Current.OutgoingResponse.StatusDescription = "Too Many Requests";
			if (SPRequestUsageMonitoredScope.Local != null)
			{
				if (SPGlobal.IsSPO)
				{
					SPRequestUsageMonitoredScope.Local.UsageLimitData = $"Type=\"{ex.TallyType.ToString()}\", Kind=\"{ex.Kind.ToString()}\", Threshold=\"{ex.Limit}\", IsFarmWide=\"{ex.IsFarmWide}\"";
				}
				else
				{
					SPRequestUsageMonitoredScope.Local.UsageLimitData = $"Type=\"{ex.TallyType.ToString()}\", Kind=\"{ex.Kind.ToString()}\", Threshold=\"{ex.Limit}\"";
				}
			}
			return false;
		}
		try
		{
			if (m_previous != null)
			{
				m_previous.OnBeginRequest();
			}
			bool flag = false;
			if (!SPKillSwitch.IsActivated(LogMissedCorsProcessingKillSwitch, "20180220", "LogMissedCorsProcessingKillSwitch"))
			{
				HttpContextWrapper httpContextWrapper = new HttpContextWrapper(current);
				bool flag2 = CrossOriginResourceSharingUtil.IsCrossOriginResponse(httpContextWrapper.Response);
				flag = CrossOriginResourceSharingUtil.ProcessCrossOriginRequest(httpContextWrapper);
				bool flag3 = CrossOriginResourceSharingUtil.IsCrossOriginResponse(httpContextWrapper.Response);
				if (!flag2 && flag3)
				{
					ULS.SendTraceTag(36282715u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "CORS was not processed as expected by SPRequestModule");
				}
				else if (flag)
				{
					ULS.SendTraceTag(36282716u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "CORS request was completed in SPClientServiceHost but not in SPRequestModule");
				}
			}
			else
			{
				flag = CrossOriginResourceSharingUtil.ProcessCrossOriginRequest(new HttpContextWrapper(current));
			}
			if (flag)
			{
				WebOperationContext.Current.OutgoingResponse.StatusCode = (HttpStatusCode)current.Response.StatusCode;
				WebOperationContext.Current.OutgoingResponse.StatusDescription = current.Response.StatusDescription;
				return false;
			}
			m_catchAccessDeniedExceptionOrignalValue = SPSecurity.CatchAccessDeniedException;
			SPSecurity.CatchAccessDeniedException = false;
			if (current != null)
			{
				current.Items["no-additional-http-header-at-end-request"] = true;
			}
			bool flag4 = false;
			bool flag5 = false;
			if (string.Equals(m_restPath, "contextinfo", StringComparison.OrdinalIgnoreCase))
			{
				flag4 = true;
				ULS.SendTraceTag(1075011u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Request to get context info");
				UpdateContextUriWithoutVtiBin();
				SPPageViewedAuditEntryTracker.SuppressPageViewed();
			}
			else if (!string.IsNullOrEmpty(m_restPath) && RenderListDataRegex.IsMatch(m_restPath))
			{
				flag5 = true;
			}
			SPSecurity.InitApplicationPrincipalAndUserPrincipal(current);
			SPWeb contextWeb = SPControl.GetContextWeb(current);
			if (contextWeb != null)
			{
				if (flag4)
				{
					ULS.SendTraceTag(5863312u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "ContextWeb.DefaultUrl={0}", contextWeb.DefaultUrl);
				}
				SetupMondoProcHint(contextWeb);
			}
			if (contextWeb == null || SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Web == null)
			{
				ULS.SendTraceTag(1869091u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "There is no SPContext or context web for the request.");
				SPSecurity.ClearApplicationPrincipal();
				WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.NotFound;
				WebOperationContext.Current.OutgoingResponse.SuppressEntityBody = true;
				return false;
			}
			m_web = SPContext.Current.Web;
			if (m_web != contextWeb)
			{
				ULS.SendTraceTag(5863313u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "SPContext.Current.Web is not same as SPControl.GetContextWeb.");
			}
			bool flag6 = false;
			if (WebOperationContext.Current != null && WebOperationContext.Current.IncomingRequest.Method == "GET" && ClientServiceOperationContext.Current != null && !ClientServiceOperationContext.Current.RequireFormDigestValidationOnHttpGet)
			{
				flag6 = true;
			}
			else if (current != null && (SPFarm.CheckFlag((ServerDebugFlags)53015) ? SPApplicationRequestHelper.IsOAuthRequest(current) : SPApplicationRequestHelper.ShouldBypassFormDigestValidationForOAuth(current)))
			{
				flag6 = true;
			}
			else if (flag4 || flag5)
			{
				flag6 = true;
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.UseRemoteAPIs))
			{
				if (!flag6)
				{
					ValidateFormDigest(current);
				}
				if (ShouldCheckWebOpenPermissions())
				{
					ULS.SendTraceTag(2131650u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Checking SPBasePermissions.Open permission");
					SPContext.Current.Web.CheckPermissions(SPBasePermissions.Open);
				}
				else
				{
					ULS.SendTraceTag(4478222u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Bypassed SPBasePermissions.Open permission check.");
				}
			}
			m_hasUseRemoteAPIs = SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.UseRemoteAPIs);
			if (SPContext.Current.Site.ClientObjectModelRequiresUseRemoteAPIsPermission && SPContext.Current.Site.IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission)
			{
				if (m_hasUseRemoteAPIs)
				{
					ULS.SendTraceTag(2450440u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Request has SPBasePermissions.UseRemoteAPIs permission");
					if (SPGlobal.IsSPO)
					{
						m_isSignInAnonymousUser = SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsShareByLinkGuestUser;
						if (m_isSignInAnonymousUser)
						{
							m_shouldAdditionallyCheckUseRemoteAPIs = true;
							ULS.SendTraceTag(19412675u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "It is sign-in Anonymous user. Need to check it when each API is accessed.");
						}
					}
				}
				else
				{
					m_shouldAdditionallyCheckUseRemoteAPIs = true;
					ULS.SendTraceTag(2450441u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Request does not have SPBasePermissions.UseRemoteAPIs permission. Need to check it when each API is accessed");
				}
			}
			else
			{
				ULS.SendTraceTag(2216090u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Do not Check SPBasePermissions.UseRemoteAPIs permission. Site.ClientObjectModelRequiresUseRemoteAPIsPermission={0}, IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission={1}", SPContext.Current.Site.ClientObjectModelRequiresUseRemoteAPIsPermission, SPContext.Current.Site.IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission);
			}
			SPSecurity.ValidateApplicationPrincipalAgainstContextSite(SPContext.Current.Site);
			SetServerStateResponseHeader(SPContext.Current.Site);
			InitSettings();
			InitUsageSettings();
		}
		catch (SPException ex2)
		{
			if (ex2.ErrorCode == -2130575150)
			{
				ULS.SendTraceTag(2376603u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "The app principal {0} does not exist, sending 403", (SPAppRequestContext.Current == null) ? string.Empty : SPAppRequestContext.Current.OriginalAppIdentifier);
				WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.Forbidden;
				WebOperationContext.Current.OutgoingResponse.Headers.Add("x-ms-diagnostics", "3002002; reason=App principal does not exist");
				WebOperationContext.Current.OutgoingResponse.SuppressEntityBody = true;
				return false;
			}
			throw;
		}
		finally
		{
			SPAggregateResourceTally.ChargeCurrent(SPResourceKind.ClientServiceRequestDuration, 1);
		}
		m_startTime = DateTime.UtcNow;
		ULS.SendTraceTag(5595653u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "SPClientServiceHost.OnBeginRequest End");
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool OnBeginRequest()
	{
		using (ComponentTracer.Create(ComponentId.ClientSvcHostBeginRequest, "OnBeginRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\SPClientServiceHost.cs", 812))
		{
			return OnBeginRequestInternal();
		}
	}

	private void GetInfoForLogging(HttpContext context, out string appId, out string userId, out Guid tenantId)
	{
		appId = null;
		SPAppRequestContext sPAppRequestContext = SPAppRequestContext.PeekCurrent();
		if (sPAppRequestContext != null)
		{
			if (sPAppRequestContext.HasResolvedHostHeaderAppIdentifier)
			{
				appId = sPAppRequestContext.AppIdentifier;
			}
			else
			{
				appId = sPAppRequestContext.OriginalAppIdentifier;
			}
		}
		userId = null;
		if (context != null && context.User != null && context.User.Identity != null && context.User.Identity.IsAuthenticated)
		{
			userId = context.User.Identity.Name;
		}
		tenantId = Guid.Empty;
		SPServiceContext current = SPServiceContext.Current;
		if (current != null)
		{
			tenantId = current.SiteSubscriptionId;
		}
	}

	private void SetServerStateResponseHeader(SPSite site)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReadOnly=");
		stringBuilder.Append(site.ReadOnly ? "1" : "0");
		WebOperationContext.Current.OutgoingResponse.Headers["X-SP-SERVERSTATE"] = stringBuilder.ToString();
	}

	private void SetupMondoProcHint(SPWeb web)
	{
		if (ParseMondoProcHintFromHeader(out var mondoProcHint, out var listId, out var viewId, out var listUrl, out var webId, out var siteId))
		{
			if (mondoProcHint != 0)
			{
				ULS.SendTraceTag(3541080u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Setting mondo proc hint {0}", mondoProcHint);
				web.SetMondoProcHint(mondoProcHint);
			}
			if (listId != Guid.Empty || !string.IsNullOrEmpty(listUrl))
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					try
					{
						if (viewId != Guid.Empty)
						{
							web.Request.SetRequesdtViewGuid(viewId);
						}
						if (listId != Guid.Empty)
						{
							web.Lists.GetList(listId, fetchMetadata: true);
						}
						else
						{
							SPList list = web.GetList(listUrl);
							if (HttpContext.Current != null)
							{
								HttpContext.Current.Items["CSOMMondoSprocList"] = list;
							}
						}
					}
					catch (Exception ex)
					{
						if (SPUtility.FIsFatalException(ex))
						{
							throw;
						}
						ULS.SendTraceTag(3541081u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Exception when setup mondo proc hint: {0}", ex);
					}
				}
			}
			if (webId != Guid.Empty && HttpContext.Current != null)
			{
				HttpContext.Current.Items["RemoteWebId"] = webId;
			}
			if (!SPKillSwitch.IsActivated(SPRemoteWeb.UseSiteIdHintKillSwitch, "11/26/2017", "STS_AddSiteIdHintToRESTCalls") && siteId != Guid.Empty && HttpContext.Current != null)
			{
				HttpContext.Current.Items["RemoteSiteId"] = siteId;
			}
		}
		else
		{
			ULS.SendTraceTag(3541082u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.VerboseEx, "No mondo proc hint");
		}
	}

	private bool ParseMondoProcHintFromHeader(out int mondoProcHint, out Guid listId, out Guid viewId, out string listUrl, out Guid webId, out Guid siteId)
	{
		mondoProcHint = 0;
		listId = Guid.Empty;
		viewId = Guid.Empty;
		listUrl = string.Empty;
		webId = Guid.Empty;
		siteId = Guid.Empty;
		string text = WebOperationContext.Current.IncomingRequest.Headers["X-SP-REQUESTRESOURCES"];
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string[] array = text.Split(s_commaSeparator, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string[] array3 = text2.Split(s_equalsSeparator);
			for (int j = 0; j < array3.Length; j++)
			{
				array3[j] = array3[j].Trim();
			}
			switch (array3[0].ToUpperInvariant())
			{
			case "USERINFOLIST":
				mondoProcHint |= 64;
				mondoProcHint |= 128;
				break;
			case "WEBPROPERTIES":
				mondoProcHint |= 272;
				break;
			case "FEATURES":
				mondoProcHint |= 528;
				break;
			case "NAVIGATIONSTRUCTURE":
				mondoProcHint |= 1040;
				break;
			case "LIST":
				if (array3.Length != 2 || !Guid.TryParse(array3[1], out listId) || listId.Equals(Guid.Empty))
				{
					ULS.SendTraceTag(3541083u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Invalid request resource {0}", text2);
					throw CreateInvalidRequestResourceHeaderException();
				}
				break;
			case "VIEW":
				if (array3.Length != 2 || !Guid.TryParse(array3[1], out viewId) || viewId.Equals(Guid.Empty))
				{
					ULS.SendTraceTag(3541084u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Invalid request resource {0}", text2);
					throw CreateInvalidRequestResourceHeaderException();
				}
				break;
			case "LISTURL":
				if (array3.Length == 2)
				{
					listUrl = array3[1];
					break;
				}
				ULS.SendTraceTag(4585411u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Invalid request resource {0}", text2);
				throw CreateInvalidRequestResourceHeaderException();
			case "WEBID":
				if (array3.Length != 2 || !Guid.TryParse(array3[1], out webId) || webId.Equals(Guid.Empty))
				{
					ULS.SendTraceTag(24958281u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Invalid request resource for WebId {0}", text2);
					throw CreateInvalidRequestResourceHeaderException();
				}
				break;
			case "SITEID":
				if (!SPKillSwitch.IsActivated(SPRemoteWeb.UseSiteIdHintKillSwitch, "09/26/2017", "STS_AddWebIdHintToRESTCalls") && (array3.Length != 2 || !Guid.TryParse(array3[1], out siteId) || siteId.Equals(Guid.Empty)))
				{
					ULS.SendTraceTag(25798298u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Invalid request resource for SiteId {0}", text2);
					throw CreateInvalidRequestResourceHeaderException();
				}
				break;
			default:
				ULS.SendTraceTag(3541085u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Unknown request resource {0}", text2);
				break;
			}
		}
		return true;
	}

	private static Exception CreateInvalidRequestResourceHeaderException()
	{
		string text = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidArgumentText", "X-SP-REQUESTRESOURCES");
		ClientServiceException ex = new ClientServiceException(text);
		ex.ErrorInformation = new ErrorInformation();
		ex.ErrorInformation.HttpStatusCode = HttpStatusCode.BadRequest;
		return new SPException(text, ex);
	}

	private void InitUsageSettings()
	{
		SPClientCallableSettings clientCallableSettings = SPContext.Current.Site.WebApplication.ClientCallableSettings;
		m_usageMonitorEnabled = clientCallableSettings.EnableRequestUsage;
		if (UsageMonitorEnabled)
		{
			m_executionTimeThreshold = clientCallableSettings.RequestUsageExecutionTimeThreshold;
			if (HttpContext.Current.Items.Contains("Microsoft.SharePoint.Client.RequestId"))
			{
				m_requestId = (Guid)HttpContext.Current.Items["Microsoft.SharePoint.Client.RequestId"];
			}
			else
			{
				ULS.SendTraceTag(5830798u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "No RequestId came in from SPRequestModule, generating new id");
				m_requestId = Guid.NewGuid();
			}
			m_logActionsIfHasRequestException = clientCallableSettings.LogActionsIfHasRequestException;
			m_actions = new List<SPClientServiceActionUsageEntry>();
		}
	}

	private void ValidateFormDigest(HttpContext context)
	{
		int? num = null;
		if (SPContext.Current.Site.WebApplication.FormDigestSettings.Enabled && string.IsNullOrEmpty(context.Request.Headers["X-RequestDigest"]))
		{
			num = -2130575251;
		}
		else
		{
			try
			{
				if (!SPUtility.ValidateFormDigest())
				{
					num = -2130575251;
				}
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode != -2130575251 && ex.ErrorCode != -2130575252)
				{
					throw;
				}
				num = ex.ErrorCode;
			}
		}
		if (num.HasValue)
		{
			WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.Forbidden;
			WebOperationContext.Current.OutgoingResponse.StatusDescription = "FORBIDDEN";
			SPStringCallback sPStringCallback = new SPStringCallback();
			SPContext.Current.Web.Request.RenderFormDigest(SPContext.Current.Web.Url, (ISPDataCallback)(object)sPStringCallback);
			context.Response.Headers["X-RequestDigest"] = sPStringCallback.StringResult;
			ClientServiceException ex2 = new ClientServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed"));
			ex2.ErrorInformation = new ErrorInformation();
			ex2.ErrorInformation.HttpStatusCode = HttpStatusCode.Forbidden;
			ex2.ErrorInformation.ErrorCode = num.Value;
			SPException ex3 = new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed"), ex2);
			throw ex3;
		}
	}

	private void InitSettings()
	{
		SPWebService contentService = SPWebService.ContentService;
		if (contentService != null)
		{
			m_restrictedTypes = contentService.RestrictedObjectModel.RestrictedTypes;
			m_needsCheckBlockedGetProperty = m_restrictedTypes.HasGetProperties;
			m_needsCheckBlockedSetProperty = m_restrictedTypes.HasSetProperties;
			m_needsCheckBlockedMethod = m_restrictedTypes.HasMethods;
		}
		SPClientCallableSettings clientCallableSettings = SPContext.Current.Site.WebApplication.ClientCallableSettings;
		m_anonymousRestrictedTypes = clientCallableSettings.AnonymousRestrictedTypes;
		if (m_anonymousRestrictedTypes != null)
		{
			m_anonymousNeedsCheckBlockedGetProperty = m_anonymousRestrictedTypes.HasGetProperties;
			m_anonymousNeedsCheckBlockedSetProperty = m_anonymousRestrictedTypes.HasSetProperties;
			m_anonymousNeedsCheckBlockedMethod = m_anonymousRestrictedTypes.HasMethods;
		}
		bool webPartCallStack = false;
		try
		{
			webPartCallStack = SafeModeSettings.SafeModeDefaults.CallStack;
		}
		catch (Exception e)
		{
			if (SPUtility.FIsFatalException(e))
			{
				throw;
			}
		}
		m_settings.MaxObjectPaths = clientCallableSettings.MaxObjectPaths;
		m_settings.EnableStackTrace = IsStackTraceEnabledForCurrentUser(clientCallableSettings, webPartCallStack);
		m_settings.EnableXsdValidation = clientCallableSettings.EnableXsdValidation;
		m_settings.RequestXmlMaxDepth = clientCallableSettings.RequestXmlMaxDepth;
		m_sprequestResourcesScope = new SPMaxSPRequestResourcesScope(clientCallableSettings.MaxResourcesPerRequest);
	}

	private bool IsStackTraceEnabledForCurrentUser(SPClientCallableSettings settings, bool webPartCallStack)
	{
		if (settings.EnableStackTrace || webPartCallStack)
		{
			ULS.SendTraceTag(3991700u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Enable stack trace. Settings.EnableStackTrace={0}, WebPartCallStack={1}", settings.EnableStackTrace, webPartCallStack);
			return true;
		}
		string text = null;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			IPrincipal user = current.User;
			if (user != null)
			{
				IIdentity identity = user.Identity;
				if (identity != null && identity.IsAuthenticated)
				{
					text = identity.Name;
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(3991701u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "No stack trace for anonymous user");
			return false;
		}
		if (settings.StackTraceEnabledUserLoginSet.Contains(text))
		{
			ULS.SendTraceTag(3991702u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Enable stack trace for user '{0}'", text);
			return true;
		}
		ULS.SendTraceTag(3991703u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "The current user '{0}' is not in the StackTraceEnabledUsers", text);
		return false;
	}

	private void OnEndRequestInternal()
	{
		ULS.SendTraceTag(5595654u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "SPClientServiceHost.OnEndRequest Begin");
		if (HttpContext.Current != null && ClientServiceOperationContext.Current != null)
		{
			IList<IDisposable> list = ClientServiceOperationContext.Current.ReleasePendingDisposableObjectsOwnership();
			foreach (IDisposable item in list)
			{
				SPRequestPendingDisposableObjectManager.AddPendingDisposableObject(item);
			}
		}
		if (m_stopwatch != null)
		{
			m_stopwatch.Stop();
			if (s_shouldChargeResource)
			{
				int num = (int)m_stopwatch.ElapsedMilliseconds;
				LogCustomCorrelationMarkers(num);
				if ((base.AggregatedResourceUsageHints & ResourceUsageHints.LongOperation) != ResourceUsageHints.None)
				{
					ULS.SendTraceTag(2359318u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "The request contains long operation, only charge half of the duration {0}", num);
					num /= 2;
				}
				num /= Environment.ProcessorCount;
				if (num > 0)
				{
					SPAggregateResourceTally.ChargeCurrent(SPResourceKind.ClientServiceRequestDuration, num);
				}
			}
			else
			{
				s_shouldChargeResource = true;
			}
		}
		if (m_previous != null)
		{
			m_previous.OnEndRequest();
		}
		SPSecurity.ClearApplicationPrincipal();
		if (m_catchAccessDeniedExceptionOrignalValue.HasValue)
		{
			SPSecurity.CatchAccessDeniedException = m_catchAccessDeniedExceptionOrignalValue.Value;
		}
		if (m_sprequestResourcesScope != null)
		{
			m_sprequestResourcesScope.Dispose();
			m_sprequestResourcesScope = null;
		}
		if (m_stopwatch != null && WebOperationContext.Current != null)
		{
			WebOperationContext.Current.OutgoingResponse.Headers["SPClientServiceRequestDuration"] = m_stopwatch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture);
			try
			{
				HttpContext current2 = HttpContext.Current;
				if (current2 != null && current2.Items["no-additional-http-header-at-end-request"] != null && SPMonitoredScope.Current is SPRequestUsageMonitoredScope sPRequestUsageMonitoredScope)
				{
					SPExecutionTimeCounter monitor = sPRequestUsageMonitoredScope.GetMonitor<SPExecutionTimeCounter>();
					if (monitor != null)
					{
						long num2 = Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture);
						WebOperationContext.Current.OutgoingResponse.Headers["SPRequestDuration"] = num2.ToString(CultureInfo.InvariantCulture);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20043867u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Adding SPRequestDuration header failed with exception type {0}", ex.GetType());
			}
		}
		ULS.SendTraceTag(1664731u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "End CSOM Request. Duration={0} milliseconds.", (m_stopwatch == null) ? "N/A" : m_stopwatch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
		if (m_usageMonitorEnabled)
		{
			LogUsageData();
		}
		ULS.SendTraceTag(5595655u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "SPClientServiceHost.OnEndRequest End");
		using (new SPMonitoredScope("SPClientService.ULS.TraceCacheFlush", 10u))
		{
			ULS.TraceCacheFlush();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void OnEndRequest()
	{
		using (ComponentTracer.Create(ComponentId.ClientSvcHostEndRequest, "OnEndRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\SPClientServiceHost.cs", 1444))
		{
			OnEndRequestInternal();
		}
	}

	private void LogCustomCorrelationMarkers(int durationMillis)
	{
		if (!SPGlobal.IsSPO || !IsFeatureEnabled(ClientServiceExpFeatureId.GraphSlaExceededMarker))
		{
			return;
		}
		HttpContext current = HttpContext.Current;
		if (current != null && durationMillis > 150)
		{
			string text = current.Request.Headers["X-MS-Gateway-Host"];
			if (!string.IsNullOrEmpty(text) && ("graph.microsoft.com".Equals(text, StringComparison.OrdinalIgnoreCase) || "graph.microsoft-ppe.com".Equals(text, StringComparison.OrdinalIgnoreCase)))
			{
				ULS.SendTraceTag(8721283u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Graph SLA exceeded: Duration={0}, Gateway='{1}'.", durationMillis, text);
			}
		}
	}

	private void LogUsageData()
	{
		if (m_usageEntry == null)
		{
			m_usageEntry = new SPClientServiceRequestUsageEntry();
		}
		HttpContext current = HttpContext.Current;
		m_usageEntry.RequestId = m_requestId;
		m_usageEntry.CorrelationId = ULS.CorrelationGetVisibleID();
		if (current != null && current.Request != null)
		{
			m_usageEntry.ClientTag = SPUtility.GetUsageEntryClientTag(current);
			m_usageEntry.UserAgent = current.Request.UserAgent;
			m_usageEntry.RequestUrl = SPAlternateUrl.ContextUri.AbsoluteUri;
			if (SPAppRequestContext.Current != null)
			{
				m_usageEntry.AppId = SPAppRequestContext.Current.AppIdentifier;
				m_usageEntry.AppTitle = SPAppRequestContext.Current.GetAppPrincipalInfo(SPServiceContext.Current).Title;
				SPAppPrincipalInstallationMetadata appPrincipalInstallationMetadata = SPAppRequestContext.Current.GetAppPrincipalInstallationMetadata(SPServiceContext.Current);
				if (appPrincipalInstallationMetadata != null)
				{
					m_usageEntry.ProductId = appPrincipalInstallationMetadata.ProductId;
					m_usageEntry.AssetId = appPrincipalInstallationMetadata.AssetId;
					m_usageEntry.ContentMarket = appPrincipalInstallationMetadata.ContentMarket;
					m_usageEntry.AppSource = Convert.ToByte(appPrincipalInstallationMetadata.AppSource, CultureInfo.InvariantCulture);
				}
			}
			SPSite sPSite = null;
			if (SPContext.Current != null)
			{
				sPSite = SPContext.Current.Site;
			}
			if (sPSite != null && sPSite.SiteSubscription != null)
			{
				m_usageEntry.SiteSubscriptionId = sPSite.SiteSubscription.Id;
			}
			else
			{
				m_usageEntry.SiteSubscriptionId = Guid.Empty;
			}
		}
		m_usageEntry.IsRestRequest = m_isRestRequest;
		if (m_usageEntry.IsRestRequest)
		{
			m_usageEntry.HttpMethod = WebOperationContext.Current.IncomingRequest.Method;
			m_usageEntry.ContentTypeHeader = WebOperationContext.Current.IncomingRequest.Headers[HttpRequestHeader.ContentType];
			m_usageEntry.AcceptHeader = WebOperationContext.Current.IncomingRequest.Headers[HttpRequestHeader.Accept];
			m_usageEntry.IfMatchHeader = WebOperationContext.Current.IncomingRequest.Headers[HttpRequestHeader.IfMatch];
		}
		m_usageEntry.StartTime = m_startTime;
		m_usageEntry.Duration = m_stopwatch.ElapsedMilliseconds;
		m_usageEntry.ActionCount = m_actions.Count;
		m_usageEntry.ExceptionDetails = m_exceptionDetails;
		m_usageEntry.ErrorCode = m_errorCode;
		m_usageEntry.ApplicationName = m_applicationName;
		SPUsageManager local = SPUsageManager.Local;
		if (!(local != null))
		{
			return;
		}
		local.LogUsage(m_usageEntry);
		m_usageEntry = null;
		if (m_stopwatch.ElapsedMilliseconds >= m_executionTimeThreshold || (m_logActionsIfHasRequestException && !string.IsNullOrEmpty(m_exceptionDetails)))
		{
			for (int i = 0; i < m_actions.Count; i++)
			{
				local.LogUsage(m_actions[i]);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ErrorInformation GetErrorInformation(Exception ex)
	{
		if (ex is SPFieldValueException ex2)
		{
			ErrorInformation errorInformation = new ErrorInformation();
			errorInformation.ErrorCode = -2130575155;
			errorInformation.ErrorValue = ex2.ItemId.ToString(CultureInfo.InvariantCulture) + "," + ex2.FieldInternalName;
			errorInformation.HttpStatusCode = HttpStatusCode.BadRequest;
			return errorInformation;
		}
		if (ex is SPResourceBudgetExceededException)
		{
			ErrorInformation errorInformation2 = new ErrorInformation();
			errorInformation2.ErrorCode = -2130575144;
			errorInformation2.HttpStatusCode = (HttpStatusCode)429;
			return errorInformation2;
		}
		if (ex is UnauthorizedAccessException unauthEx)
		{
			return SPUtility.GetErrorInformationForUnauthorizedAccessException(unauthEx);
		}
		if (ex is SPException { ErrorCode: not 0 } ex4)
		{
			ErrorInformation errorInformation3 = new ErrorInformation();
			errorInformation3.ErrorCode = ex4.ErrorCode;
			bool flag = false;
			switch (errorInformation3.ErrorCode)
			{
			case -2147352567:
				errorInformation3.ErrorCode = -2146232832;
				errorInformation3.Message = SPResource.GetString("UnknownError");
				break;
			case -2130575338:
			case -2130575322:
			case -2130575320:
			case -2130575276:
			case -2130575246:
				errorInformation3.HttpStatusCode = HttpStatusCode.NotFound;
				flag = true;
				break;
			case -2130575339:
			case -2130575305:
			case -2130246326:
				errorInformation3.HttpStatusCode = HttpStatusCode.Conflict;
				flag = true;
				break;
			case -2147018894:
			case -2147018887:
				errorInformation3.HttpStatusCode = (HttpStatusCode)423;
				flag = true;
				break;
			case -2130575257:
			case -2130575155:
				errorInformation3.HttpStatusCode = HttpStatusCode.BadRequest;
				flag = true;
				break;
			}
			if (!flag && ex4 is SPFileLockException)
			{
				errorInformation3.HttpStatusCode = (HttpStatusCode)423;
				flag = true;
			}
			if (!flag && ex4 is SPFileCheckOutException)
			{
				errorInformation3.HttpStatusCode = (HttpStatusCode)423;
				flag = true;
			}
			return errorInformation3;
		}
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnCreatingBinding(Uri endpointAddress, Binding binding)
	{
		if (endpointAddress == null)
		{
			throw new ArgumentNullException("endpointAddress");
		}
		if (binding == null)
		{
			throw new ArgumentNullException("binding");
		}
		try
		{
			string text = null;
			string components = endpointAddress.GetComponents(UriComponents.Path, UriFormat.Unescaped);
			components = components.ToLower(CultureInfo.InvariantCulture);
			int num = components.IndexOf(".svc", StringComparison.Ordinal);
			if (num >= 0)
			{
				components = components.Substring(0, num + ".svc".Length);
				num = components.LastIndexOf('/');
				text = ((num < 0) ? components : components.Substring(num + 1));
			}
			ULS.SendTraceTag(1802057569u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Creating binding for service {0} and endpoint at {1}.", text, endpointAddress.ToString());
			SPWcfServiceSettings value = null;
			if (!string.IsNullOrEmpty(text) && SPWebService.ContentService.WcfServiceSettings.TryGetValue(text, out value) && value != null)
			{
				ULS.SendTraceTag(1802057570u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Find configuration for service {0}, ReceiveTimeout={1}, OpenTimeout={2}, CloseTimeout={3}, MaxReceivedMessageSize={4}, MaxArrayLength={5}, MaxBytesPerRead={6}, MaxDepth={7}, MaxNameTableCharCount={8}, MaxStringContentLength={9}, TransferMode={10}, MessageEncoding={11}, MaxBufferSize={12}", text, value.ReceiveTimeout.ToString(), value.OpenTimeout.ToString(), value.CloseTimeout.ToString(), value.MaxReceivedMessageSize, value.ReaderQuotasMaxArrayLength, value.ReaderQuotasMaxBytesPerRead, value.ReaderQuotasMaxDepth, value.ReaderQuotasMaxNameTableCharCount, value.ReaderQuotasMaxStringContentLength, value.TransferMode, value.MessageEncoding, value.MaxBufferSize);
				if (value.ReceiveTimeout != TimeSpan.MinValue)
				{
					binding.ReceiveTimeout = value.ReceiveTimeout;
				}
				if (value.OpenTimeout != TimeSpan.MinValue)
				{
					binding.OpenTimeout = value.OpenTimeout;
				}
				if (value.CloseTimeout != TimeSpan.MinValue)
				{
					binding.CloseTimeout = value.CloseTimeout;
				}
				XmlDictionaryReaderQuotas xmlDictionaryReaderQuotas = new XmlDictionaryReaderQuotas();
				if (value.ReaderQuotasMaxArrayLength > 0)
				{
					xmlDictionaryReaderQuotas.MaxArrayLength = value.ReaderQuotasMaxArrayLength;
				}
				if (value.ReaderQuotasMaxBytesPerRead > 0)
				{
					xmlDictionaryReaderQuotas.MaxBytesPerRead = value.ReaderQuotasMaxBytesPerRead;
				}
				if (value.ReaderQuotasMaxDepth > 0)
				{
					xmlDictionaryReaderQuotas.MaxDepth = value.ReaderQuotasMaxDepth;
				}
				if (value.ReaderQuotasMaxNameTableCharCount > 0)
				{
					xmlDictionaryReaderQuotas.MaxNameTableCharCount = value.ReaderQuotasMaxNameTableCharCount;
				}
				if (value.ReaderQuotasMaxStringContentLength > 0)
				{
					xmlDictionaryReaderQuotas.MaxStringContentLength = value.ReaderQuotasMaxStringContentLength;
				}
				BasicHttpBinding basicHttpBinding = binding as BasicHttpBinding;
				WebHttpBinding webHttpBinding = binding as WebHttpBinding;
				if (basicHttpBinding != null)
				{
					ULS.SendTraceTag(1802057571u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Update settings for BasicHttpBinding");
					if (value.TransferMode.HasValue)
					{
						basicHttpBinding.TransferMode = value.TransferMode.Value;
					}
					if (value.MaxReceivedMessageSize > 0)
					{
						basicHttpBinding.MaxReceivedMessageSize = value.MaxReceivedMessageSize;
					}
					if (basicHttpBinding.TransferMode != TransferMode.Buffered)
					{
						if (value.MaxBufferSize > 0)
						{
							basicHttpBinding.MaxBufferSize = value.MaxBufferSize;
						}
						if (basicHttpBinding.MaxBufferSize > basicHttpBinding.MaxReceivedMessageSize)
						{
							ULS.SendTraceTag(1802057572u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Reset MaxBufferSize for service {0} as {1}.", text, basicHttpBinding.MaxReceivedMessageSize);
							basicHttpBinding.MaxBufferSize = (int)basicHttpBinding.MaxReceivedMessageSize;
						}
					}
					basicHttpBinding.ReaderQuotas = xmlDictionaryReaderQuotas;
					if (value.MessageEncoding.HasValue)
					{
						basicHttpBinding.MessageEncoding = value.MessageEncoding.Value;
					}
				}
				else if (webHttpBinding != null)
				{
					ULS.SendTraceTag(1802057573u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Update settings for WebHttpBinding");
					if (value.TransferMode.HasValue)
					{
						webHttpBinding.TransferMode = value.TransferMode.Value;
					}
					if (value.MaxReceivedMessageSize > 0)
					{
						webHttpBinding.MaxReceivedMessageSize = value.MaxReceivedMessageSize;
					}
					if (webHttpBinding.TransferMode != TransferMode.Buffered)
					{
						if (value.MaxBufferSize > 0)
						{
							webHttpBinding.MaxBufferSize = value.MaxBufferSize;
						}
						if (webHttpBinding.MaxBufferSize > webHttpBinding.MaxReceivedMessageSize)
						{
							ULS.SendTraceTag(1802057574u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Reset MaxBufferSize for service {0} as {1}.", text, webHttpBinding.MaxReceivedMessageSize);
							webHttpBinding.MaxBufferSize = (int)webHttpBinding.MaxReceivedMessageSize;
						}
					}
					webHttpBinding.ReaderQuotas = xmlDictionaryReaderQuotas;
					if (value.MessageEncoding.HasValue)
					{
						ULS.SendTraceTag(1802057575u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "MessageEncoding is ignored for WebHttpBinding.");
					}
				}
				else
				{
					ULS.SendTraceTag(1802057576u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Unknown binding whose type is {0}.", binding.GetType().AssemblyQualifiedName);
				}
			}
			else
			{
				ULS.SendTraceTag(1802057577u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Cannot find configuration for service {0}", text);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1802057578u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Error when creating binding for endpoint {0}, Error is: {1}", endpointAddress, ex.ToString());
			throw;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnServiceHostOpening(ServiceHost serviceHost)
	{
		if (serviceHost == null)
		{
			return;
		}
		SPUtility.ConfigServiceHostIfClaimsAuth(serviceHost);
		foreach (ServiceEndpoint endpoint in serviceHost.Description.Endpoints)
		{
			if (!endpoint.Behaviors.Contains(typeof(SPServiceDiagnosticsContextBehavior)))
			{
				endpoint.Behaviors.Add(SPServiceDiagnosticsContextBehavior.Instance);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool IsGetPropertyBlocked(Guid typeId, string propName, bool currentUserIsAnonymous)
	{
		if (m_previous != null && m_previous.IsGetPropertyBlocked(typeId, propName, currentUserIsAnonymous))
		{
			return true;
		}
		if (currentUserIsAnonymous && m_anonymousNeedsCheckBlockedGetProperty)
		{
			SPObjectModelType sPObjectModelType = m_anonymousRestrictedTypes[typeId];
			if (sPObjectModelType != null && sPObjectModelType.GetPropertyNames.Contains(propName))
			{
				return true;
			}
		}
		if (m_needsCheckBlockedGetProperty)
		{
			SPObjectModelType sPObjectModelType2 = m_restrictedTypes[typeId];
			if (sPObjectModelType2 != null && sPObjectModelType2.GetPropertyNames.Contains(propName))
			{
				return true;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool IsMethodBlocked(Guid typeId, string methodName, bool currentUserIsAnonymous)
	{
		if (m_previous != null && m_previous.IsMethodBlocked(typeId, methodName, currentUserIsAnonymous))
		{
			return true;
		}
		if (currentUserIsAnonymous && m_anonymousNeedsCheckBlockedMethod)
		{
			SPObjectModelType sPObjectModelType = m_anonymousRestrictedTypes[typeId];
			if (sPObjectModelType != null && sPObjectModelType.MethodNames.Contains(methodName))
			{
				return true;
			}
		}
		if (m_needsCheckBlockedMethod)
		{
			SPObjectModelType sPObjectModelType2 = m_restrictedTypes[typeId];
			if (sPObjectModelType2 != null && sPObjectModelType2.MethodNames.Contains(methodName))
			{
				return true;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool IsSetPropertyBlocked(Guid typeId, string propName, bool currentUserIsAnonymous)
	{
		if (m_previous != null && m_previous.IsSetPropertyBlocked(typeId, propName, currentUserIsAnonymous))
		{
			return true;
		}
		if (currentUserIsAnonymous && m_anonymousNeedsCheckBlockedSetProperty)
		{
			SPObjectModelType sPObjectModelType = m_anonymousRestrictedTypes[typeId];
			if (sPObjectModelType != null && sPObjectModelType.SetPropertyNames.Contains(propName))
			{
				return true;
			}
		}
		if (m_needsCheckBlockedSetProperty)
		{
			SPObjectModelType sPObjectModelType2 = m_restrictedTypes[typeId];
			if (sPObjectModelType2 != null && sPObjectModelType2.SetPropertyNames.Contains(propName))
			{
				return true;
			}
		}
		return false;
	}

	protected internal override void CheckBlockedServerStubAssembly(Assembly serverStubAssembly)
	{
		if (serverStubAssembly == null)
		{
			throw new ArgumentNullException("serverStubAssembly");
		}
		if (SPAppRequestContext.Current != null)
		{
			HashSet<Assembly> hashSet = s_appAuthAssemblies;
			if (hashSet == null)
			{
				List<Assembly> list = new List<Assembly>();
				GetRegisteredClientCallableProxyLibrariesFromConfigDB(list);
				GetRegisteredClientCallableProxyLibrariesFromSetupDirectory(null, list);
				hashSet = (s_appAuthAssemblies = new HashSet<Assembly>(list));
			}
			if (!hashSet.Contains(serverStubAssembly))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerStubNotSupportAppAuth", serverStubAssembly.FullName));
			}
		}
	}

	protected internal override ServerStub GetLocalServerStubForEdmTypeName(string edmTypeName)
	{
		if (s_flightalbeTypeHashSet.Contains(edmTypeName))
		{
			if (!(CompMgrRoot.CreateInstance(edmTypeName + "ServerStub") is ServerStub serverStub))
			{
				return null;
			}
			Assembly assembly = serverStub.GetType().Assembly;
			if (m_assemblyToTypeMap.ContainsKey(assembly))
			{
				m_typeToServerProxyMap = m_assemblyToTypeMap[assembly];
			}
			else
			{
				Type[] types = assembly.GetTypes();
				foreach (Type type in types)
				{
					object obj = null;
					object[] customAttributes = type.GetCustomAttributes(typeof(ServerStubAttribute), inherit: false);
					if (customAttributes.Length <= 0)
					{
						continue;
					}
					ServerStubAttribute serverStubAttribute = (ServerStubAttribute)customAttributes[0];
					if (serverStubAttribute.TargetType != null && typeof(ServerStub).IsAssignableFrom(type) && !string.IsNullOrEmpty(serverStubAttribute.TargetTypeId))
					{
						if (obj == null)
						{
							obj = Activator.CreateInstance(type);
						}
						ServerStub value = (ServerStub)obj;
						m_typeToServerProxyMap[serverStubAttribute.TargetType] = value;
					}
				}
				m_assemblyToTypeMap[assembly] = m_typeToServerProxyMap;
			}
			return serverStub;
		}
		return null;
	}

	protected internal override ServerStub GetLocalStubFromType(Type type)
	{
		ServerStub value = null;
		if (m_typeToServerProxyMap.TryGetValue(type, out value))
		{
			return value;
		}
		return null;
	}

	protected internal override bool DoesRequestHaveRequiredResourceRight(ResourceRight right)
	{
		ULS.SendTraceTag(20992591u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Required ResourceRight = {0}", right.ToString());
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CheckApiForCrossTenantAllowed, null, null) && SPClaimsUtility.IsCrossTenantCall() && (right & ResourceRight.AllowCrossTenantCall) == 0)
		{
			ULS.SendTraceTag(20992592u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Cross tenant call. This API does not allow cross tenant access.");
			return false;
		}
		if ((right & ResourceRight.None) == ResourceRight.None)
		{
			return true;
		}
		if ((right & ResourceRight.DefaultExceptAnonymous) == ResourceRight.DefaultExceptAnonymous)
		{
			if (m_shouldAdditionallyCheckUseRemoteAPIs)
			{
				if (!m_isSignInAnonymousUser)
				{
					return m_hasUseRemoteAPIs;
				}
				return false;
			}
			return true;
		}
		if (m_shouldAdditionallyCheckUseRemoteAPIs)
		{
			return m_hasUseRemoteAPIs;
		}
		return true;
	}

	private void GetRegisteredClientCallableProxyLibrariesFromConfigDB(List<Assembly> appAuthAssemblies)
	{
		SPWebApplication currentWebApplication = GetCurrentWebApplication();
		foreach (SPClientCallableProxyLibrary proxyLibrary in currentWebApplication.ClientCallableSettings.ProxyLibraries)
		{
			string assemblyName = proxyLibrary.AssemblyName;
			if (!string.IsNullOrEmpty(assemblyName) && proxyLibrary.SupportAppAuthentication)
			{
				LoadAssembly(assemblyName, out var canLoad, out var azzembly);
				if (canLoad && azzembly != null)
				{
					appAuthAssemblies.Add(azzembly);
				}
			}
		}
	}

	private SPWebApplication GetCurrentWebApplication()
	{
		SPAlternateUrl alternateUrl;
		ISPSiteLookupInfo hostHeaderSiteInfo;
		bool lookupRequiredContext;
		return SPWebApplication.Lookup(SPFarm.Local, SPAlternateUrl.ContextUri, fallbackToHttpContext: true, out alternateUrl, out hostHeaderSiteInfo, out lookupRequiredContext);
	}

	private static void GetRegisteredClientCallableProxyLibrariesFromSetupDirectory(List<string> libraryNames, List<Assembly> appAuthAssemblies)
	{
		List<ServerStubAssemblyInfo> libraryNamesFromSetup = new List<ServerStubAssemblyInfo>();
		SecurityContext.RunAsProcess(delegate
		{
			libraryNamesFromSetup = GetRegisteredClientCallableProxyLibrariesFromSetupDirectory();
		});
		foreach (ServerStubAssemblyInfo item in libraryNamesFromSetup)
		{
			if (item.IsFlightalbe)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					s_flightalbeTypeHashSet.Add(item.Name);
				}
				continue;
			}
			string name = item.Name;
			LoadAssembly(name, out var canLoad, out var azzembly);
			if (canLoad && azzembly != null)
			{
				libraryNames?.Add(name);
				if (appAuthAssemblies != null && item.SupportAppAuth)
				{
					appAuthAssemblies.Add(azzembly);
				}
			}
		}
	}

	private static void LoadAssembly(string libraryName, out bool canLoad, out Assembly azzembly)
	{
		canLoad = false;
		azzembly = null;
		try
		{
			azzembly = SPUtility.LoadAssembly(libraryName);
			canLoad = true;
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1819948345u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot load assembly {0}, exception: {1}.", libraryName, ex.ToString());
		}
		catch (FileLoadException ex2)
		{
			ULS.SendTraceTag(1819948385u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot load assembly {0}, exception: {1}.", libraryName, ex2.ToString());
		}
		catch (BadImageFormatException ex3)
		{
			ULS.SendTraceTag(1819948386u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot load assembly {0}, exception: {1}.", libraryName, ex3.ToString());
		}
		catch (ArgumentException ex4)
		{
			ULS.SendTraceTag(1819948387u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot load assembly {0}, exception: {1}.", libraryName, ex4.ToString());
		}
	}

	public static IEnumerable<string> GetAdditionalPathsFromRegistryKey()
	{
		string additionalFoldersList = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer, "AdditionalClientcallableProxyLibraries");
		if (string.IsNullOrWhiteSpace(additionalFoldersList))
		{
			yield break;
		}
		try
		{
			string[] array = additionalFoldersList.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string subFolder in array)
			{
				string resultPath = SPUtility.GetCurrentGenericSetupPath("config\\ClientCallable\\" + subFolder.TrimStart('\\'));
				ULS.SendTraceTag(2757402u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Additional client callable proxy library path found: {0}", resultPath);
				yield return resultPath;
			}
		}
		finally
		{
		}
	}

	private static List<ServerStubAssemblyInfo> GetRegisteredClientCallableProxyLibrariesFromSetupDirectory()
	{
		List<ServerStubAssemblyInfo> list = new List<ServerStubAssemblyInfo>();
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config\\clientcallable");
		list.AddRange(GetRegisteredClientCallableProxyLibrariesFromFolder(currentGenericSetupPath));
		foreach (string item in GetAdditionalPathsFromRegistryKey())
		{
			list.AddRange(GetRegisteredClientCallableProxyLibrariesFromFolder(item));
		}
		return list;
	}

	private static IEnumerable<ServerStubAssemblyInfo> GetRegisteredClientCallableProxyLibrariesFromFolder(string folder)
	{
		if (Directory.Exists(folder))
		{
			DirectoryInfo dir = new DirectoryInfo(folder);
			try
			{
				FileInfo[] files = dir.GetFiles("proxylibrary.*.xml");
				foreach (FileInfo fi in files)
				{
					if (TryGetServerStubAssemblyInfo(fi.FullName, out var stubInfo))
					{
						yield return stubInfo;
					}
				}
				yield break;
			}
			finally
			{
			}
		}
		ULS.SendTraceTag(1819948391u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Directory {0} does not exist.", folder);
	}

	private static bool TryGetServerStubAssemblyInfo(string fileName, out ServerStubAssemblyInfo stubInfo)
	{
		ULS.SendTraceTag(1819948388u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Reading client callable proxy library name from {0}.", fileName);
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			using XmlReader reader = XmlReader.Create(fileName);
			xmlDocument.Load(reader);
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(2757403u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Failed to parse the XML file {0}: {1}.", fileName, ex.ToString());
			stubInfo = null;
			return false;
		}
		XmlNode xmlNode = xmlDocument.DocumentElement.SelectSingleNode("AssemblyName");
		if (xmlNode != null)
		{
			ULS.SendTraceTag(1819948389u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Get the client callable proxy library name {0} from file {1}.", xmlNode.InnerText, fileName);
			stubInfo = new ServerStubAssemblyInfo();
			stubInfo.Name = xmlNode.InnerText.Trim();
			if (xmlNode.Attributes["SupportAppAuth"] != null)
			{
				string value = xmlNode.Attributes["SupportAppAuth"].Value;
				if (bool.TryParse(value, out var result))
				{
					stubInfo.SupportAppAuth = result;
				}
				else
				{
					ULS.SendTraceTag(1073686u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot parse SupportAppAuth attribute value {0} in file {1}.", value, fileName);
				}
			}
			if (xmlNode.Attributes["IsFlightalbe"] != null)
			{
				string value2 = xmlNode.Attributes["IsFlightalbe"].Value;
				if (bool.TryParse(value2, out var result2))
				{
					stubInfo.IsFlightalbe = result2;
				}
				else
				{
					ULS.SendTraceTag(19202708u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot parse IsFlightable attribute value {0} in file {1}.", value2, fileName);
				}
			}
			return true;
		}
		ULS.SendTraceTag(1819948390u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot find AssemblyName element in file {0}.", fileName);
		stubInfo = null;
		return false;
	}

	internal override bool IsFeatureEnabled(ClientServiceExpFeatureId featureId)
	{
		switch (featureId)
		{
		case ClientServiceExpFeatureId.GraphSlaExceededMarker:
			return DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CsomGraphSlaExceededMarker, null, null);
		case ClientServiceExpFeatureId.CheckBaseClassRestful:
			return !SPKillSwitch.IsActivated(s_CheckBaseClassRestfulKillSwitch, "4/6/2016", "OEP_CsomRest_CheckBaseClassRestful");
		case ClientServiceExpFeatureId.ExpandoFieldQuery:
			return !SPKillSwitch.IsActivated(s_ExpandoFieldQueryKillSwitch, "4/19/2016", "OEP_CsomRest_ExpandoFieldQuery");
		case ClientServiceExpFeatureId.MultiValueNullToEmptyArray:
			if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CsomRestMultiValueNullToEmptyArray, null, null))
			{
				return ClientExpectsMultiValueNullToEmptyArray();
			}
			return true;
		case ClientServiceExpFeatureId.MicroService:
			return true;
		default:
			return base.IsFeatureEnabled(featureId);
		}
	}

	internal static bool ClientExpectsMultiValueNullToEmptyArray()
	{
		if (!SPKillSwitch.IsActivated(s_ClientExpectMultiValueNullToEmptyArrayKillSwitch, "11/15/2016", "OEP_CsomRest_ClientExpectEmptyArray"))
		{
			HttpContext current = HttpContext.Current;
			if (current != null && current.Request != null)
			{
				if (current.Request.Headers != null && string.Equals(current.Request.Headers["ODataCompliant"], "1", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				string userAgent = current.Request.UserAgent;
				if (userAgent != null)
				{
					string[] array = s_clientUserAgentsExpectingEmptyArray;
					foreach (string value in array)
					{
						if (userAgent.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void SendTraceTag(uint tagId, TraceLevel traceLevel, string message)
	{
		if (traceLevel != TraceLevel.Off)
		{
			ULSTraceLevel uLSTraceLevel = GetULSTraceLevel(traceLevel);
			ULS.SendTraceTag(tagId, ULSCat.msoulscat_WSS_Csom, uLSTraceLevel, message);
		}
	}

	public override void SendQosMessage(string message, bool failed, bool cumulative)
	{
		ULS.SendTraceTag(24174741u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Message={0},Failed={1},Cumulative={2}", message, failed, cumulative);
		ExperimentDownloadLog experimentDownloadLog = new ExperimentDownloadLog(message, !failed, cumulative);
		experimentDownloadLog.WriteLog();
	}

	private ULSTraceLevel GetULSTraceLevel(TraceLevel traceLevel)
	{
		ULSTraceLevel result = ULSTraceLevel.Verbose;
		switch (traceLevel)
		{
		case TraceLevel.Error:
			result = ULSTraceLevel.High;
			break;
		case TraceLevel.Warning:
			result = ULSTraceLevel.Medium;
			break;
		case TraceLevel.Info:
			result = ULSTraceLevel.Medium;
			break;
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool ShouldTrace(TraceLevel traceLevel)
	{
		ULSTraceLevel uLSTraceLevel = GetULSTraceLevel(traceLevel);
		return ULS.ShouldTrace(ULSCat.msoulscat_WSS_Csom, uLSTraceLevel);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override IClientServiceMonitoredScope CreateMonitoredScope(string name, MonitoredScopeType monitoredScopeType)
	{
		return CreateMonitoredScope(name, monitoredScopeType, null);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected internal override IClientServiceMonitoredScope CreateMonitoredScope(string name, MonitoredScopeType monitoredScopeType, string description)
	{
		using (new SPMonitoredScope("Initializing IO Completion Scope"))
		{
		}
		if (monitoredScopeType == MonitoredScopeType.AzureTelemetry)
		{
			if (SPGlobal.IsSPO)
			{
				ULS.SendTraceTag(7376931u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "[Azure Telemetry] SPO - ENABLED.");
				return new SPAzureTelemetryMonitoredScope("Microsoft_FileServices", "SPO-SPClientServiceHost", name);
			}
			ULS.SendTraceTag(7376960u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "[Azure Telemetry] On-prem - NOT enabled.");
			return base.CreateMonitoredScope(name, MonitoredScopeType.Default);
		}
		int num = SPWebService.ContentService.ClientRequestServiceSettings.ExecutionTimeVerboseLoggingThreshold;
		if (num <= 0)
		{
			num = 50;
		}
		int num2 = SPWebService.ContentService.ClientRequestServiceSettings.SqlQueryVerboseLoggingThreshold;
		if (num2 <= 0)
		{
			num2 = 10;
		}
		return new SPClientServiceActionMonitoredScope(monitoredScopeType, name, (uint)num, this, description, new SPSqlQueryCounter(num2), new SPExecutionTimeCounter((uint)num));
	}

	internal void AddActionUsageEntry(SPClientServiceActionUsageEntry usageEntry)
	{
		if (usageEntry != null)
		{
			m_actions.Add(usageEntry);
		}
	}

	protected internal override void LogRequestScopeException(Exception ex)
	{
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ULSRunTimeTraceCacheCsomRest, null, null) && SPUtility.CheckTraceCacheFilter())
		{
			ULS.MarkNeedFlushTraceCacheOnError();
		}
		if (UsageMonitorEnabled)
		{
			m_exceptionDetails = ex.ToString();
			ErrorInformation errorInformation = ClientMethodsProcessor.GetErrorInformation(ex, this);
			if (errorInformation != null)
			{
				m_errorCode = errorInformation.ErrorCode;
			}
		}
	}

	internal override void SetServiceRequestApplicationName(string applicationName)
	{
		m_applicationName = applicationName;
	}
}
