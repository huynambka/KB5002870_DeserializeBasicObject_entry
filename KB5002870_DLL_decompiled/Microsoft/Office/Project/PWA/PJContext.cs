using System;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.InProc;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.PSIAuth;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PJContext : IPJContext, IDisposable, ITextConvCultureProvider
{
	private sealed class SPSiteProvider : IDisposable
	{
		private bool _isFromContext;

		public SPSite Site { get; private set; }

		public static SPSiteProvider GetInstance(Guid siteId)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			SPSite val = CurrentContextSite();
			if (val != null && val.ID == siteId)
			{
				return new SPSiteProvider(val, isFromContext: true);
			}
			return new SPSiteProvider(new SPSite(siteId), isFromContext: false);
		}

		public static SPSiteProvider GetInstance(string siteUrl)
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			SPSite val = CurrentContextSite();
			if (val != null && val.Url.Equals(siteUrl, StringComparison.OrdinalIgnoreCase))
			{
				return new SPSiteProvider(val, isFromContext: true);
			}
			return new SPSiteProvider(new SPSite(siteUrl), isFromContext: false);
		}

		private static SPSite CurrentContextSite()
		{
			SPContext current = SPContext.Current;
			if (current != null)
			{
				return current.Site;
			}
			return null;
		}

		private SPSiteProvider(SPSite site, bool isFromContext)
		{
			Site = site;
			_isFromContext = isFromContext;
		}

		public void Dispose()
		{
			if (Site != null)
			{
				if (!_isFromContext)
				{
					Site.Dispose();
				}
				Site = null;
			}
		}
	}

	private sealed class SPWebProvider : IDisposable
	{
		private bool _isFromContext;

		public SPWeb Web { get; private set; }

		public static SPWebProvider GetInstance(SPSite site, string absoluteUrl)
		{
			SPContext current = SPContext.Current;
			if (current != null && current.Site != null && current.Web != null && current.Site.ID == site.ID)
			{
				Uri uri = new Uri(current.Web.Url);
				if (uri.AbsolutePath.Equals(absoluteUrl, StringComparison.OrdinalIgnoreCase))
				{
					return new SPWebProvider(current.Web, isFromContext: true);
				}
			}
			string text = Uri.UnescapeDataString(absoluteUrl);
			return new SPWebProvider(site.OpenWeb(text), isFromContext: false);
		}

		private SPWebProvider(SPWeb web, bool isFromContext)
		{
			Web = web;
			_isFromContext = isFromContext;
		}

		public void Dispose()
		{
			if (Web != null)
			{
				if (!_isFromContext)
				{
					Web.Dispose();
				}
				Web = null;
			}
		}
	}

	internal const string PerfQSName = "Perf";

	internal const string PerfCookieName = "PWA_Perf";

	private const string ProjectServerSystemAccount = "PROJECTSERVER\\system";

	private PSContextInfoInternal _contextInfo;

	private HttpContext _context;

	private SPSite _spSite;

	private SPWeb _spWeb;

	private bool _webAndSiteOwned;

	protected string _sitePath;

	protected bool _isInAutomationTest;

	protected bool _isWebServiceCall;

	protected bool _inCSOM;

	protected PSI _psi;

	private InProc _inproc;

	protected string _serverCurrency;

	private bool _isCentralAdmin;

	protected PJCustomFormat _customFormat;

	private PJLanguageDirection _languageDirection;

	private SPSiteProvider _siteProvider;

	private SPWebProvider _webProvider;

	private ReaderWriterLockSlim _initLock = new ReaderWriterLockSlim();

	private SPRegionalSettings _regionalSettings;

	private string _pwaWebSitePath;

	private bool _disposed;

	internal RibbonScriptManager RibbonScriptManager { get; private set; }

	internal ImpersonationHeader ImpersonationHeader { get; set; }

	public HttpContext HttpContext
	{
		[DebuggerStepThrough]
		get
		{
			return _context;
		}
	}

	public HttpRequest Request
	{
		[DebuggerStepThrough]
		get
		{
			return _context.Request;
		}
	}

	public HttpResponse Response
	{
		[DebuggerStepThrough]
		get
		{
			return _context.Response;
		}
	}

	public SPSite Site
	{
		[DebuggerStepThrough]
		get
		{
			if (_spSite != null)
			{
				return _spSite;
			}
			if (_siteProvider != null)
			{
				return _siteProvider.Site;
			}
			return null;
		}
		[DebuggerStepThrough]
		set
		{
			_spSite = value;
		}
	}

	public PSI PSI
	{
		[DebuggerStepThrough]
		get
		{
			return _psi;
		}
	}

	public bool InCSOM => _inCSOM;

	public InProc InProc
	{
		[DebuggerStepThrough]
		get
		{
			return _inproc;
		}
	}

	public bool IsCentralAdmin
	{
		[DebuggerStepThrough]
		get
		{
			return _isCentralAdmin;
		}
	}

	public SPWeb Web
	{
		get
		{
			if (_spWeb != null)
			{
				return _spWeb;
			}
			if (_webProvider != null)
			{
				return _webProvider.Web;
			}
			return null;
		}
		private set
		{
			_spWeb = value;
		}
	}

	public string SiteIdParameter => string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { "siteId", ContextInfo.SiteGuid });

	public CultureInfo LanguageCulture => CultureInfo.CurrentUICulture;

	public CultureInfo LocaleCulture
	{
		[DebuggerStepThrough]
		get
		{
			return CultureInfo.GetCultureInfo((int)RegionalSettings.LocaleId);
		}
	}

	public bool IsLanguageCultureRightToLeft
	{
		[DebuggerStepThrough]
		get
		{
			return LanguageCulture.TextInfo.IsRightToLeft;
		}
	}

	public bool IsLocaleCultureRightToLeft
	{
		[DebuggerStepThrough]
		get
		{
			return LocaleCulture.TextInfo.IsRightToLeft;
		}
	}

	internal SPRegionalSettings RegionalSettings
	{
		get
		{
			if (_regionalSettings == null)
			{
				using (new WriteLockWith(_initLock))
				{
					if (_regionalSettings == null)
					{
						_regionalSettings = GetRegionalSettings(Web);
					}
				}
			}
			return _regionalSettings;
		}
	}

	public Guid UserGuid
	{
		get
		{
			if (!ContextInfo.DelegateGuid.Equals(Guid.Empty))
			{
				return ContextInfo.DelegateGuid;
			}
			return ContextInfo.UserGuid;
		}
	}

	public string UserName
	{
		[DebuggerStepThrough]
		get
		{
			return ContextInfo.UserName;
		}
	}

	public Guid DelegateGuid
	{
		[DebuggerStepThrough]
		get
		{
			return ContextInfo.DelegateGuid;
		}
	}

	internal string DelegateName
	{
		[DebuggerStepThrough]
		get
		{
			return ContextInfo.DelegateName;
		}
	}

	public bool IsNTLogon => SPSecurity.AuthenticationMode == AuthenticationMode.Windows;

	public int PageLCID
	{
		[DebuggerStepThrough]
		get
		{
			return LanguageCulture.LCID;
		}
	}

	public bool IsOffline => false;

	public PJCustomFormat CustomFormat
	{
		get
		{
			if (_customFormat == null)
			{
				_customFormat = new PJCustomFormat(this);
			}
			return _customFormat;
		}
	}

	public PJLanguageDirection LanguageDirection
	{
		get
		{
			if (_languageDirection == null)
			{
				_languageDirection = new PJLanguageDirection(IsLanguageCultureRightToLeft);
			}
			return _languageDirection;
		}
	}

	public string Protocol
	{
		[DebuggerStepThrough]
		get
		{
			return Site.Protocol;
		}
	}

	public string ServerRelativeUrl
	{
		[DebuggerStepThrough]
		get
		{
			return Web.ServerRelativeUrl;
		}
	}

	public string ServerRelativeUrlForRedirect
	{
		get
		{
			if (_isCentralAdmin)
			{
				return string.Empty;
			}
			if (!(ServerRelativeUrl == "/"))
			{
				return ServerRelativeUrl;
			}
			return string.Empty;
		}
	}

	public string SitePath
	{
		get
		{
			if (string.IsNullOrEmpty(_sitePath))
			{
				if (_isCentralAdmin)
				{
					_sitePath = SPContext.Current.Web.Site.Url.ToString();
					return _sitePath;
				}
				if (SPAlternateUrl.ContextUri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
				{
					return SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority) + ServerRelativeUrlForRedirect;
				}
				_sitePath = CurrentPageOrSiteUrl.GetLeftPart(UriPartial.Authority) + ServerRelativeUrlForRedirect;
			}
			return _sitePath;
		}
		set
		{
			_sitePath = value;
			if (_sitePath != null && _sitePath.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				_sitePath = _sitePath.Substring(0, _sitePath.Length - 1);
			}
		}
	}

	public string PWAWebSitePath
	{
		get
		{
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Expected O, but got Unknown
			CodeToRunElevated val = null;
			if (_pwaWebSitePath == null)
			{
				string key = "PWASitePath_Site" + ContextInfo.SiteGuid.ToString(null, CultureInfo.InvariantCulture);
				if (HttpContext.Current != null)
				{
					_pwaWebSitePath = HttpContext.Current.Items[key] as string;
					ULS.SendTraceTag(1975368u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Using PWAWebSitePath cached value {0}", PIIUtility.FormatForPIIScrub(_pwaWebSitePath));
				}
				if (_pwaWebSitePath == null)
				{
					ULS.SendTraceTag(2131910u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "Rebuilding the cache for PWAWebSitePath for PWA WebID {0}", Web.ID);
					if (Web.WebTemplateId == 6221)
					{
						_pwaWebSitePath = ServerRelativeUrl;
					}
					else
					{
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								//IL_0013: Unknown result type (might be due to invalid IL or missing references)
								//IL_0018: Unknown result type (might be due to invalid IL or missing references)
								//IL_001e: Expected O, but got Unknown
								SPSite val2 = new SPSite(Site.ID, Site.Zone);
								try
								{
									SPSiteUtility.DoActionForPwaWeb(val2, delegate(SPWeb web)
									{
										_pwaWebSitePath = web.ServerRelativeUrl;
									});
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
					}
					if (_pwaWebSitePath == "/")
					{
						_pwaWebSitePath = string.Empty;
					}
					_pwaWebSitePath = CurrentPageOrSiteUrl.GetLeftPart(UriPartial.Authority) + _pwaWebSitePath;
					ULS.SendTraceTag(1975369u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "PWAWebSitePath not cached. Computing value", PIIUtility.FormatForPIIScrub(_pwaWebSitePath));
					if (HttpContext.Current != null)
					{
						HttpContext.Current.Items[key] = _pwaWebSitePath;
					}
				}
			}
			return _pwaWebSitePath;
		}
	}

	public string PWALayoutPath
	{
		[DebuggerStepThrough]
		get
		{
			return WSSLayoutPath + "pwa/";
		}
	}

	public string WSSLayoutPath
	{
		[DebuggerStepThrough]
		get
		{
			return SitePath + "/" + SPUtility.ContextLayoutsFolder + "/";
		}
	}

	public string ServerCurrency
	{
		get
		{
			if (_serverCurrency == null)
			{
				if (_isCentralAdmin)
				{
					_serverCurrency = InProc.Admin.ElevatedGetServerCurrency();
				}
				else
				{
					_serverCurrency = PSI.AdminWebService.GetServerCurrency();
				}
			}
			return _serverCurrency;
		}
	}

	internal bool IsInAutomationTest
	{
		[DebuggerStepThrough]
		get
		{
			return _isInAutomationTest;
		}
	}

	internal bool IsDelegate
	{
		[DebuggerStepThrough]
		get
		{
			return !ContextInfo.DelegateGuid.Equals(Guid.Empty);
		}
	}

	public Guid TrackingId
	{
		[DebuggerStepThrough]
		get
		{
			return ContextInfo.TrackingGuid;
		}
		[DebuggerStepThrough]
		set
		{
			ContextInfo.TrackingGuid = value;
		}
	}

	public bool IsReadOnly => GetReadOnlyMode();

	public Guid CorrelationId => ContextInfo.UlsCorrelationUid;

	public bool OmitDatasetSchema
	{
		[DebuggerStepThrough]
		get
		{
			return ContextInfo.OmitDatasetSchema;
		}
	}

	internal PSContextInfoInternal ContextInfo
	{
		get
		{
			_contextInfo.LanguageCulture = LanguageCulture;
			_contextInfo.LocaleCulture = LocaleCulture;
			return _contextInfo;
		}
	}

	internal SecurityAuthorization Security { get; private set; }

	internal static PJContext CachedContext
	{
		private get
		{
			return GetCachedContext();
		}
		set
		{
			PJContext cachedContext = GetCachedContext();
			SetCachedContext(value);
			bool flag = object.ReferenceEquals(cachedContext, value);
			if (cachedContext != null && !flag)
			{
				cachedContext.Dispose();
			}
		}
	}

	public static PJContext Current
	{
		[DebuggerStepThrough]
		get
		{
			return GetContext(isWebServiceCall: false, ignoreCachedContext: false);
		}
	}

	public Uri CurrentPageOrSiteUrl => SPAlternateUrl.ContextUri ?? new Uri(Site.Url);

	public AuthenticationMode AuthenticationMode
	{
		[DebuggerStepThrough]
		get
		{
			return SPSecurity.AuthenticationMode;
		}
	}

	internal bool IsDisposed => _disposed;

	public TResult TryPSITag<TResult>(uint ulsID, StackFrame frame, Func<PSI, TResult> body)
	{
		string scopeName = $"{frame.GetFileName()} {frame.GetMethod()}";
		return TryPSITag(ulsID, scopeName, body, null, null);
	}

	public TResult TryPSITag<TResult>(uint ulsID, StackFrame frame, Func<PSI, TResult> tryBlock, Action<PSI, PSClientError> catchBlock, Func<bool> rethrow)
	{
		string scopeName = $"{frame.GetFileName()} {frame.GetMethod()}";
		return TryPSITag(ulsID, scopeName, tryBlock, catchBlock, rethrow);
	}

	public TResult TryPSITag<TResult>(uint ulsID, string scopeName, Func<PSI, TResult> tryBlock, Action<PSI, PSClientError> catchBlock, Func<bool> rethrow)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		TResult result = default(TResult);
		SPMonitoredScope val = new SPMonitoredScope(scopeName);
		try
		{
			result = tryBlock(PSI);
			return result;
		}
		catch (SoapException se)
		{
			HandleTryPSIErrors(ulsID, se, scopeName, catchBlock, rethrow);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	public void TryPSITag(uint ulsID, string scopeName, Action<PSI> tryBlock, Action<PSI, PSClientError> catchBlock, Func<bool> rethrow)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope(scopeName);
		try
		{
			tryBlock(PSI);
		}
		catch (SoapException se)
		{
			HandleTryPSIErrors(ulsID, se, scopeName, catchBlock, rethrow);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void TryPSITag(uint ulsID, StackFrame frame, Action<PSI> body)
	{
		string scopeName = $"{frame.GetFileName()} {frame.GetMethod()}";
		TryPSITag(ulsID, scopeName, body, null, null);
	}

	public void TryPSITag(uint ulsID, StackFrame frame, Action<PSI> tryBlock, Action<PSI, PSClientError> catchBlock, Func<bool> rethrow)
	{
		string scopeName = $"{frame.GetFileName()} {frame.GetMethod()}";
		TryPSITag(ulsID, scopeName, tryBlock, catchBlock, rethrow);
	}

	private void HandleTryPSIErrors(uint ulsID, SoapException se, string scopeName, Action<PSI, PSClientError> onError, Func<bool> rethrow)
	{
		PSClientError pSClientError = new PSClientError(se);
		PSErrorInfo[] allErrors = pSClientError.GetAllErrors();
		for (int i = 0; i < allErrors.Length; i++)
		{
			ULS.SendTraceTag(ulsID, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, $"{scopeName} : {allErrors[i].ErrId.ToString()}");
		}
		onError?.Invoke(PSI, pSClientError);
		if (rethrow == null || rethrow())
		{
			throw se;
		}
	}

	private static SPRegionalSettings GetRegionalSettings(SPWeb web)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		SPUser currentUser = web.CurrentUser;
		if (currentUser != null && currentUser.RegionalSettings != null)
		{
			return currentUser.RegionalSettings;
		}
		try
		{
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				return web.RegionalSettings;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (UnauthorizedAccessException)
		{
			SPSite val2 = new SPSite(web.Site.ID, web.Site.Zone, SPUserToken.SystemAccount);
			try
			{
				SPWeb val3 = val2.OpenWeb(web.ID);
				try
				{
					return val3.RegionalSettings;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}

	internal void RemoveDelegation()
	{
		ContextInfo.DelegateGuid = Guid.Empty;
		ContextInfo.DelegateName = string.Empty;
	}

	internal bool GetReadOnlyMode()
	{
		bool? flag = GetCachedReadOnlyMode(ContextInfo.SiteGuid);
		if (!flag.HasValue)
		{
			flag = ProjectServerStorageState.GetReadOnlyMode(ContextInfo.SiteGuid, () => PSI.PWAWebService.AdminReadServerConfigSettings(), GetSiteReadOnlyMode);
			CacheReadOnlyMode(ContextInfo.SiteGuid, flag.Value);
		}
		return flag.Value;
	}

	private static string GetReadOnlyModeCacheKey(Guid siteId)
	{
		return "PWARO-" + siteId.ToString();
	}

	private static void CacheReadOnlyMode(Guid siteId, bool isReadOnly)
	{
		string readOnlyModeCacheKey = GetReadOnlyModeCacheKey(siteId);
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			current.Items[readOnlyModeCacheKey] = isReadOnly;
		}
	}

	private static bool? GetCachedReadOnlyMode(Guid siteId)
	{
		string readOnlyModeCacheKey = GetReadOnlyModeCacheKey(siteId);
		object obj = null;
		HttpContext current = HttpContext.Current;
		if (current != null && current.Items.Contains(readOnlyModeCacheKey))
		{
			obj = current.Items[readOnlyModeCacheKey];
		}
		if (obj != null)
		{
			return (bool)obj;
		}
		return null;
	}

	private bool GetSiteReadOnlyMode()
	{
		if (Site != null && (Site.MaintenanceMode || Site.ReadOnly))
		{
			return true;
		}
		return false;
	}

	internal static Guid EnsureUlsCorrelationIsSet()
	{
		Guid guid = ULS.CorrelationGetVisibleID();
		if (guid == Guid.Empty)
		{
			guid = PSUtility.NewSequentialUid();
			ULS.CorrelationStart(guid);
			ULS.SendTraceTag(655521u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PJContext set UlsCorrelationUid to {0}", guid);
		}
		return guid;
	}

	public static void Reset()
	{
		CachedContext = null;
	}

	private static PJContext GetCachedContext()
	{
		if (HttpContext.Current != null)
		{
			return HttpContext.Current.Items["PjContext"] as PJContext;
		}
		ULS.SendTraceTag(315408u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "GetCachedContext() method did not find a valid (non null) HttpContext");
		return null;
	}

	internal static void SetCachedContext(PJContext context)
	{
		if (HttpContext.Current != null)
		{
			HttpContext.Current.Items["PjContext"] = context;
		}
		else
		{
			ULS.SendTraceTag(315409u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Verbose, "SetCachedContext() method did not find a valid (non null) HttpContext");
		}
	}

	public static PJContext GetContext(bool isWebServiceCall, bool ignoreCachedContext)
	{
		if (HttpContext.Current == null)
		{
			throw new InvalidOperationException("HttpContext.Current is null, so we cannot determine the context web to use for the PJContext object.");
		}
		return GetContext(isWebServiceCall, ignoreCachedContext, SPControl.GetContextWeb(HttpContext.Current));
	}

	public static PJContext GetContext(bool isWebServiceCall, string pwaUrl)
	{
		if (CachedContext == null)
		{
			CachedContext = GetContextNonCached(isWebServiceCall, pwaUrl);
		}
		return CachedContext;
	}

	public static PJContext GetContextNonCached(bool isWebServiceCall, string pwaUrl)
	{
		PJContext pJContext = null;
		try
		{
			pJContext = new PJContext(isWebServiceCall, pwaUrl);
			EnsureProxyExistsForSite(pJContext.Site);
			pJContext.Authenticate(HttpContext.Current.User.Identity);
			return pJContext;
		}
		catch
		{
			pJContext?.Dispose();
			throw;
		}
	}

	public static PJContext GetContextForCentralAdmin(bool isWebServiceCall, Guid siteID)
	{
		if (CachedContext != null)
		{
			return CachedContext;
		}
		PJContext pJContext = null;
		try
		{
			using SPSiteProvider sPSiteProvider = SPSiteProvider.GetInstance(siteID);
			pJContext = new PJContext(isWebServiceCall, sPSiteProvider.Site.Url);
			pJContext.AuthenticateForSystemAccount();
			CachedContext = pJContext;
			return pJContext;
		}
		catch
		{
			pJContext?.Dispose();
			throw;
		}
	}

	private static PJContext GetContext(bool isWebServiceCall, bool ignoreCachedContext, SPWeb web)
	{
		if (CachedContext == null || ignoreCachedContext)
		{
			CachedContext = null;
			PJContext pJContext = null;
			try
			{
				pJContext = new PJContext(isWebServiceCall, web);
				EnsureProxyExistsForSite(pJContext.Site);
				pJContext.Authenticate(HttpContext.Current.User.Identity);
				CachedContext = pJContext;
				return pJContext;
			}
			catch
			{
				pJContext?.Dispose();
				throw;
			}
		}
		return CachedContext;
	}

	internal static PJContext GetContextWithSecurityBypass(SPWeb pjWeb, string inUrl, bool isProjectDetailPagesCall)
	{
		if (CachedContext != null)
		{
			return CachedContext;
		}
		PJContext pJContext = null;
		try
		{
			string empty = string.Empty;
			empty = (string.IsNullOrEmpty(inUrl) ? (pjWeb.AllProperties["PWAURL"] as string) : inUrl);
			pJContext = new PJContext(isWebServiceCall: true, empty);
			pJContext.AuthenticateForSystemAccount();
			CachedContext = pJContext;
			return pJContext;
		}
		catch (Exception ex)
		{
			pJContext?.Dispose();
			ULS.SendTraceTag(1698259553u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Monitorable, "{0}", ex);
			return null;
		}
	}

	internal static PJContext GetObjectModelContextWithHttpContext()
	{
		if (HttpContext.Current == null)
		{
			throw new InvalidOperationException("HttpContext.Current is null, so we cannot determine the context web to use for the PJContext object.");
		}
		if (CachedContext == null)
		{
			PJContext pJContext = null;
			try
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				pJContext = new PJContext(isWebServiceCall: true, contextWeb, inCSOM: true);
				EnsureProxyExistsForSite(pJContext.Site);
				pJContext.Authenticate(HttpContext.Current.User.Identity);
				CachedContext = pJContext;
				return pJContext;
			}
			catch
			{
				pJContext?.Dispose();
				throw;
			}
		}
		if (!CachedContext.InCSOM)
		{
			throw new InvalidOperationException("Cannot get a CSOM-compatible PJContext for an HTTP request that started outside of CSOM.");
		}
		return CachedContext;
	}

	internal static PJContext GetObjectModelContext(SPWeb pwaWeb)
	{
		if (HttpContext.Current != null)
		{
			throw new InvalidOperationException("This method should only be used when HttpContext.Current is null.");
		}
		if (pwaWeb == null)
		{
			throw new ArgumentNullException("pwaWeb");
		}
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		Thread.CurrentPrincipal = new WindowsPrincipal(current);
		PJContext pJContext = null;
		try
		{
			pJContext = new PJContext(isWebServiceCall: true, pwaWeb, inCSOM: true);
			pJContext.Authenticate(current);
			return pJContext;
		}
		catch
		{
			pJContext?.Dispose();
			throw;
		}
	}

	protected PJContext(bool isWebServiceCall, SPWeb spWeb, bool inCSOM = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJContext constructor");
		try
		{
			EnsureUlsCorrelationIsSet();
			Site = spWeb.Site;
			Web = spWeb;
			_inCSOM = inCSOM;
			Initialize(isWebServiceCall);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected PJContext(bool isWebServiceCall, string siteUrl)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PJContext constructor");
		try
		{
			EnsureUlsCorrelationIsSet();
			SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
			try
			{
				_siteProvider = SPSiteProvider.GetInstance(siteUrl);
				Uri uri = new Uri(siteUrl);
				_webProvider = SPWebProvider.GetInstance(_siteProvider.Site, uri.AbsolutePath);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			Initialize(isWebServiceCall);
			_webAndSiteOwned = true;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void Initialize(bool isWebServiceCall)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected I4, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		_isWebServiceCall = isWebServiceCall;
		_context = HttpContext.Current;
		Guid requestSiteId = Guid.Empty;
		Guid requestWebId = Guid.Empty;
		SPContext current = SPContext.Current;
		if (current != null && current.Site != null)
		{
			requestSiteId = current.Site.ID;
			if (!current.Site.WebApplication.IsAdministrationWebApplication && (SPPersistedObject)(object)PlatformContextUtility.GetSharedApplication(current.Site) == (SPPersistedObject)null)
			{
				throw new ProjectInstanceNotFoundException();
			}
		}
		if (current != null && current.Web != null)
		{
			requestWebId = current.Web.ID;
		}
		_contextInfo = new PSContextInfoInternal(isWindowsUser: true, string.Empty, Guid.Empty, GetTrackingGuid(), Site.ID, (int)Site.Zone, Guid.Empty, requestSiteId, requestWebId, LanguageCulture, LocaleCulture, Guid.Empty, string.Empty, GetOmitDatasetSchema());
		ContextInfo.UlsCorrelationUid = ULS.CorrelationGetVisibleID();
		RibbonScriptManager = new RibbonScriptManager();
		if (HttpContext != null)
		{
			_isInAutomationTest = GetInAutomationTestState();
			_isCentralAdmin = SPContext.Current.Site.WebApplication.IsAdministrationWebApplication;
		}
		_psi = new PSI(this);
		if (_isCentralAdmin)
		{
			SPSite val = new SPSite(ContextInfo.SiteGuid);
			try
			{
				_inproc = new InProc(val.Url);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		ServerWarmUp.EnsureWarmServerOnCircuitBreakerRequest(_context);
	}

	private bool GetInAutomationTestState()
	{
		if (1 == PJUtility.GetQSNumber(Request, "Perf"))
		{
			return true;
		}
		HttpCookie httpCookie = Request.Cookies["PWA_Perf"];
		if (httpCookie != null && httpCookie.Value == "1")
		{
			return true;
		}
		return false;
	}

	internal void SetExtraCookies()
	{
		if (IsInAutomationTest)
		{
			HttpCookie httpCookie = new HttpCookie("PWA_Perf");
			httpCookie.Value = (IsInAutomationTest ? "1" : "0");
			httpCookie.HttpOnly = true;
			Response.Cookies.Add(httpCookie);
		}
	}

	public string GetPWAPageUrl(string pwaPage)
	{
		return PWALayoutPath + pwaPage;
	}

	public string GetWSSPageUrl(string wssPage)
	{
		return WSSLayoutPath + wssPage;
	}

	public string GetWebPartPageUrl(string wpPage)
	{
		return PWAWebSitePath + "/" + wpPage;
	}

	public string GetCurrentPageUrl()
	{
		return CurrentPageOrSiteUrl.AbsoluteUri;
	}

	public void RedirectPWAPage(string pwaPage)
	{
		SPUtility.Redirect(GetPWAPageUrl(pwaPage), (SPRedirectFlags)0, _context);
	}

	public void RedirectWebPartPage(string pwaPage)
	{
		SPUtility.Redirect(GetWebPartPageUrl(pwaPage), (SPRedirectFlags)0, _context);
	}

	public void RedirectPWAHomePage()
	{
		RedirectWebPartPage("default.aspx");
	}

	protected void Authenticate(IIdentity identity)
	{
		Security = SecurityAuthorizationFactory.GetInstance(this, new PJContextIdentityAuthenticator(identity, Site));
		IPSAuthentication iPSAuthentication = Security.Authenticate();
		ContextInfo.UserGuid = iPSAuthentication.UserUid;
		ContextInfo.UserName = iPSAuthentication.UserAccount;
		ContextInfo.DelegateGuid = iPSAuthentication.DelegateUid;
		ContextInfo.DelegateName = iPSAuthentication.DelegateName;
	}

	internal void AuthenticateForSystemAccount()
	{
		Security = SecurityAuthorizationFactory.GetInstance(this, new PreAuthenticatedAuthenticator(Microsoft.Office.Project.Server.Library.Admin.ProjectServerSystemAccountResUid, "PROJECTSERVER\\system", Guid.Empty, string.Empty));
		IPSAuthentication iPSAuthentication = Security.Authenticate();
		ContextInfo.UserGuid = iPSAuthentication.UserUid;
		ContextInfo.UserName = iPSAuthentication.UserAccount;
		ContextInfo.DelegateGuid = iPSAuthentication.DelegateUid;
		ContextInfo.DelegateName = iPSAuthentication.DelegateName;
		ImpersonationHeader = new ImpersonationHeader(Microsoft.Office.Project.Server.Library.Admin.ProjectServerSystemAccountResUid);
	}

	private Guid GetTrackingGuid()
	{
		Guid result = Guid.Empty;
		if (_context != null && _context.Request.Headers.Get(PSIAuthUtil.PSTrackingGuidKey) != null && !Guid.TryParse(_context.Request.Headers.Get(PSIAuthUtil.PSTrackingGuidKey), out result))
		{
			ULS.SendTraceTag(1414362u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Monitorable, "Failed to extract a valid guid from the PSTrackingGuid header field");
		}
		if (result == Guid.Empty)
		{
			result = PSUtility.NewSequentialUid();
		}
		return result;
	}

	private bool GetOmitDatasetSchema()
	{
		bool result = false;
		if (_context != null && _context.Request.Headers.Get("OmitDatasetSchema") != null && !bool.TryParse(_context.Request.Headers.Get("OmitDatasetSchema"), out result))
		{
			ULS.SendTraceTag(2445708u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Unexpected, "Failed to extract a valid bool from the OmitDatasetSchema header field");
		}
		return result;
	}

	private static void EnsureProxyExistsForSite(SPSite site)
	{
		SPServiceContext context = SPServiceContext.GetContext(site);
		if ((SPPersistedObject)(object)(context.GetDefaultProxy(typeof(PsiServiceApplicationProxy)) as PsiServiceApplicationProxy) == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("Failed to retrieve a PJContext because a PsiServiceApplicationProxy is not associated with site " + site.Url);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		if (disposing)
		{
			PSUtility.SafeDispose(ref _siteProvider);
			PSUtility.SafeDispose(ref _webProvider);
			if (_webAndSiteOwned)
			{
				PSUtility.SafeDispose<SPSite>(ref _spSite);
				PSUtility.SafeDispose<SPWeb>(ref _spWeb);
			}
			PSUtility.SafeDispose(ref _psi);
			PSUtility.SafeDispose(ref _inproc);
			PSUtility.SafeDispose(ref _initLock);
		}
	}
}
