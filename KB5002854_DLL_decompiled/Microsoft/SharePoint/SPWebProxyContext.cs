using System;
using System.Collections.Generic;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPWebProxyContext : IDisposable
{
	private static readonly object s_concurrentAccess = new object();

	private static SPWebProxyConfig s_config;

	private static int s_totalActiveRequestCount;

	private static Dictionary<string, int> s_appActiveRequestDictionary;

	private bool m_isTotalActiveRequestCountIncremented;

	private bool m_isAppActiveRequestCountIncremented;

	private readonly SPWebRequestInfo m_requestInfo;

	private readonly SPWebResponseInfo m_responseInfo;

	private HttpWebRequest m_endpointRequest;

	private HttpWebResponse m_endpointResponse;

	private string m_originalForwardedFor;

	private string m_originalXFdClientIp;

	private readonly SPContext m_context;

	private readonly SPServiceContext m_serviceContext;

	private readonly SPAppRequestContext m_appRequestContext;

	private readonly string m_appId;

	private bool m_canBeUsed;

	private bool m_isDisposed;

	internal SPWebRequestInfo RequestInfo => m_requestInfo;

	internal SPWebResponseInfo ResponseInfo => m_responseInfo;

	internal HttpWebRequest EndpointRequest
	{
		get
		{
			return m_endpointRequest;
		}
		set
		{
			m_endpointRequest = value;
		}
	}

	internal HttpWebResponse EndpointResponse
	{
		get
		{
			return m_endpointResponse;
		}
		set
		{
			m_endpointResponse = value;
		}
	}

	internal string OriginalForwardedFor
	{
		get
		{
			return m_originalForwardedFor;
		}
		set
		{
			m_originalForwardedFor = value;
		}
	}

	internal string OriginalXFdClientIp
	{
		get
		{
			return m_originalXFdClientIp;
		}
		set
		{
			m_originalXFdClientIp = value;
		}
	}

	internal SPContext Context => m_context;

	internal SPServiceContext ServiceContext => m_serviceContext;

	internal SPAppRequestContext AppRequestContext => m_appRequestContext;

	internal string AppId => m_appId;

	internal bool CanBeUsed => m_canBeUsed;

	internal SPWebProxyConfig Config => s_config;

	private bool AreStaticObjectsInitialized => s_config != null;

	internal SPWebProxyContext(SPWebRequestInfo requestInfo)
	{
		if (requestInfo == null)
		{
			throw new ArgumentNullException("requestInfo");
		}
		EnsureStaticObjects();
		m_requestInfo = requestInfo;
		m_responseInfo = new SPWebResponseInfo();
		m_context = SPContext.Current;
		m_serviceContext = SPServiceContext.Current;
		m_appRequestContext = SPAppRequestContext.Current;
		if (m_appRequestContext != null)
		{
			m_appId = AppRequestContext.AppIdentifier;
		}
		m_canBeUsed = CheckRestrictions();
	}

	private void EnsureStaticObjects()
	{
		if (AreStaticObjectsInitialized)
		{
			return;
		}
		lock (s_concurrentAccess)
		{
			if (!AreStaticObjectsInitialized)
			{
				s_config = SPWebProxyConfig.Current;
				s_appActiveRequestDictionary = new Dictionary<string, int>();
			}
		}
	}

	private bool CheckRestrictions()
	{
		if (CheckSchemePortRestrictions() && CheckSessionRestrictions() && CheckAppContextRestrictions() && CheckEndpointRestrictions())
		{
			return CheckThrottlingRestrictions();
		}
		return false;
	}

	private bool CheckSchemePortRestrictions()
	{
		Uri uri = new Uri(m_requestInfo.Url);
		string text = uri.Scheme.ToUpperInvariant();
		if (uri.Port == 80 && text.Equals("HTTP"))
		{
			return true;
		}
		if (uri.Port == 443 && text.Equals("HTTPS"))
		{
			return true;
		}
		if (7000 <= uri.Port && uri.Port <= 10000 && (text.Equals("HTTP") || text.Equals("HTTPS")))
		{
			return true;
		}
		m_responseInfo.StatusCode = 403;
		m_responseInfo.Body = SPResource.GetString("WebProxySchemePortCombinationNotSupported");
		ULS.SendTraceTag(1978634u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Scheme-port combination ({0}-{1}) not supported. Returning status {2}.", text, uri.Port, m_responseInfo.StatusCode);
		return false;
	}

	private bool CheckSessionRestrictions()
	{
		if (SPUtilityInternal.IsUserAuthenticated)
		{
			return true;
		}
		m_responseInfo.StatusCode = 401;
		m_responseInfo.Body = SPResource.GetString("WebProxyAnonymousAccessNotAllowed");
		ULS.SendTraceTag(1978635u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Anonymous access not allowed. Returning status {0}.", m_responseInfo.StatusCode);
		return false;
	}

	private bool CheckAppContextRestrictions()
	{
		if (!string.IsNullOrEmpty(m_appId))
		{
			return true;
		}
		m_responseInfo.StatusCode = 403;
		m_responseInfo.Body = SPResource.GetString("WebProxyCallsWithoutAppContextNotAllowed");
		ULS.SendTraceTag(1978636u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Calls without an app context are not allowed. Returning status {0}.", m_responseInfo.StatusCode);
		return false;
	}

	private bool CheckEndpointRestrictions()
	{
		SPWeb web = m_context.Web;
		SPAppInstance appInstanceForAppWeb = SPAppCatalog.GetAppInstanceForAppWeb(web);
		SPAppManifest appManifest = appInstanceForAppWeb.App.GetAppManifest(web);
		List<Uri> list = appManifest.RemoteEndpoints;
		if (appInstanceForAppWeb.RemoteAppUrl != null)
		{
			if (list == null)
			{
				list = new List<Uri>();
			}
			list.Add(appInstanceForAppWeb.RemoteAppUrl);
		}
		if (list != null && !string.IsNullOrWhiteSpace(m_requestInfo.Url))
		{
			Uri uri = new Uri(m_requestInfo.Url);
			foreach (Uri item in list)
			{
				string scheme = item.Scheme;
				string scheme2 = uri.Scheme;
				bool flag = !string.IsNullOrWhiteSpace(scheme) && !string.IsNullOrWhiteSpace(scheme2) && scheme.Equals(scheme2, StringComparison.OrdinalIgnoreCase);
				string host = item.Host;
				string host2 = uri.Host;
				bool flag2 = !string.IsNullOrWhiteSpace(host) && !string.IsNullOrWhiteSpace(host2) && host.Equals(host2, StringComparison.OrdinalIgnoreCase);
				if (flag && flag2 && item.Port == uri.Port)
				{
					return true;
				}
			}
		}
		m_responseInfo.StatusCode = 403;
		m_responseInfo.Body = SPResource.GetString("WebProxyUrlNotDeclared");
		ULS.SendTraceTag(1978638u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] The requested URL is not declared in the app manifest. Returning status {0}.", m_responseInfo.StatusCode);
		return false;
	}

	private bool CheckThrottlingRestrictions()
	{
		int num = -1;
		int value = -1;
		lock (s_concurrentAccess)
		{
			if (s_totalActiveRequestCount < s_config.MaxActiveRequestCountPerFrontEnd)
			{
				num = ++s_totalActiveRequestCount;
				m_isTotalActiveRequestCountIncremented = true;
			}
			if (s_appActiveRequestDictionary.TryGetValue(m_appId, out value))
			{
				if (value < s_config.MaxActiveRequestCountPerAppPerFrontEnd)
				{
					value = (s_appActiveRequestDictionary[m_appId] = value + 1);
					m_isAppActiveRequestCountIncremented = true;
				}
			}
			else
			{
				value = 1;
				s_appActiveRequestDictionary.Add(m_appId, value);
				m_isAppActiveRequestCountIncremented = true;
			}
		}
		if (!m_isTotalActiveRequestCountIncremented)
		{
			m_responseInfo.StatusCode = 403;
			m_responseInfo.Body = SPResource.GetString("WebProxyExceedsTotalActiveRequestCount");
			ULS.SendTraceTag(1978639u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Exceeds the total active requests per WFE ({0}). Returning status {1}.", s_config.MaxActiveRequestCountPerFrontEnd, m_responseInfo.StatusCode);
			return false;
		}
		if (!m_isAppActiveRequestCountIncremented)
		{
			m_responseInfo.StatusCode = 403;
			m_responseInfo.Body = SPResource.GetString("WebProxyExceedsAppActiveRequestCount");
			ULS.SendTraceTag(1978640u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Exceeds the active requests per APP ({0}). Returning status {1}.", s_config.MaxActiveRequestCountPerAppPerFrontEnd, m_responseInfo.StatusCode);
			return false;
		}
		ULS.SendTraceTag(1978642u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Passed throttling - newTotalActiveRequestCount={0}, newAppActiveRequestCount={1}", num, value);
		return true;
	}

	public void Dispose()
	{
		if (!m_isDisposed)
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		m_canBeUsed = false;
		m_isDisposed = true;
		int num = -1;
		int num2 = -1;
		lock (s_concurrentAccess)
		{
			if (m_isTotalActiveRequestCountIncremented)
			{
				num = --s_totalActiveRequestCount;
				m_isTotalActiveRequestCountIncremented = false;
			}
			if (m_isAppActiveRequestCountIncremented)
			{
				num2 = s_appActiveRequestDictionary[m_appId] - 1;
				if (num2 > 0)
				{
					s_appActiveRequestDictionary[AppId] = num2;
				}
				else
				{
					s_appActiveRequestDictionary.Remove(m_appId);
				}
				m_isAppActiveRequestCountIncremented = false;
			}
		}
		ULS.SendTraceTag(1978646u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Context 0x{0:x} is disposed of - newTotalActiveRequestCount={1}, newAppActiveRequestCount={2}", GetHashCode(), num, num2);
	}
}
