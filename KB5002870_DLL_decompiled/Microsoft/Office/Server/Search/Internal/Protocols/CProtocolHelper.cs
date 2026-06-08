using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Internal.Protocols;

[ComVisible(false)]
internal class CProtocolHelper
{
	internal delegate WebRequest BaseWebRequest(Uri uri);

	internal const uint AUTH_TYPE_NTLM = 1u;

	internal const uint AUTH_TYPE_BASIC = 2u;

	internal const uint AUTH_TYPE_CERTIFICATE = 3u;

	private uint m_iAuthenticationType;

	private string m_strUserName;

	private NetworkCredential m_ncBasic;

	private WebProxy m_proxyObject;

	private int m_iTimeout;

	private X509Certificate m_509Certificate;

	private string m_strLastError;

	private string m_strClaimsCookies;

	private string m_strUserAgent;

	private string m_strCrawlTarget;

	private bool m_fUseSsl;

	private bool m_fUseForIntranet;

	private Dictionary<string, string> m_headerCollection = new Dictionary<string, string>();

	private string m_CorrelationID;

	private uint m_SPIISLatency;

	private uint m_SPRequestDuration;

	private uint m_ContentLength;

	internal WebProxy Proxy => m_proxyObject;

	internal int Timeout => m_iTimeout;

	internal string ClaimsCookies
	{
		set
		{
			m_strClaimsCookies = value;
		}
	}

	internal string ResponseCookies { get; private set; }

	internal string UserAgent => m_strUserAgent;

	internal X509Certificate Certificate => m_509Certificate;

	internal string CorrelationID
	{
		get
		{
			return m_CorrelationID;
		}
		set
		{
			m_CorrelationID = value;
		}
	}

	internal uint SPRequestDuration
	{
		get
		{
			return m_SPRequestDuration;
		}
		set
		{
			m_SPRequestDuration = value;
		}
	}

	internal uint SPIISLatency
	{
		get
		{
			return m_SPIISLatency;
		}
		set
		{
			m_SPIISLatency = value;
		}
	}

	internal uint ContentLength
	{
		get
		{
			return m_ContentLength;
		}
		set
		{
			m_ContentLength = value;
		}
	}

	internal CProtocolHelper()
	{
		m_iAuthenticationType = 1u;
	}

	~CProtocolHelper()
	{
	}

	internal string GetUserName()
	{
		return m_strUserName;
	}

	internal string GetLastError()
	{
		return m_strLastError;
	}

	internal bool UseCertificate()
	{
		return m_iAuthenticationType == 3;
	}

	internal uint Init(uint iAuthenticationType, string strUser, string strPassword, string strProxyName, bool fBypassLocal, string strBypassList, string strProxyUserName, string strProxyPassword, string strUserAgent, int iTimeout, IntPtr CertData)
	{
		m_iAuthenticationType = iAuthenticationType;
		m_strUserName = strUser;
		m_strUserAgent = strUserAgent;
		if (iAuthenticationType == 2)
		{
			int num = strUser.IndexOf('\\');
			if (num != -1)
			{
				string userName = strUser.Substring(num + 1);
				string domain = strUser.Substring(0, num);
				m_ncBasic = new NetworkCredential(userName, strPassword, domain);
			}
			else
			{
				m_ncBasic = new NetworkCredential(strUser, strPassword);
			}
		}
		m_proxyObject = null;
		if (strProxyName != null && strProxyName.Trim().Length > 0)
		{
			string[] bypassList = new string[0];
			if (strBypassList != null && strBypassList.Trim().Length > 0)
			{
				string text = strBypassList.Trim(' ', ';');
				if (text.Length > 0)
				{
					bypassList = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
					bypassList = bypassList.Select((string pattern) => string.Join(".*", pattern.Split('*').Select(Regex.Escape))).ToArray();
				}
			}
			m_proxyObject = new WebProxy(strProxyName, fBypassLocal, bypassList);
			string strUrl = m_proxyObject.Address.ToString();
			if (!string.IsNullOrEmpty(strProxyUserName) && !string.IsNullOrEmpty(strProxyPassword))
			{
				int num2 = strProxyUserName.IndexOf('\\');
				if (num2 != -1)
				{
					string userName2 = strProxyUserName.Substring(num2 + 1);
					string domain2 = strProxyUserName.Substring(0, num2);
					m_proxyObject.Credentials = new NetworkCredential(userName2, strProxyPassword, domain2);
				}
				else
				{
					m_proxyObject.Credentials = new NetworkCredential(strProxyUserName, strProxyPassword);
				}
			}
			else
			{
				m_proxyObject.Credentials = GetCredentials(strUrl);
			}
		}
		m_iTimeout = 100000;
		if (iTimeout > 0)
		{
			m_iTimeout = iTimeout * 1000;
		}
		if (m_iAuthenticationType == 3)
		{
			m_509Certificate = new X509Certificate(CertData);
		}
		return 0u;
	}

	internal void SetCrawlTarget(string strCrawlTarget, bool fUseSsl, bool fUseForIntranet)
	{
		m_strCrawlTarget = strCrawlTarget;
		m_fUseSsl = fUseSsl;
		m_fUseForIntranet = fUseForIntranet;
	}

	internal void AddHTTPHeader(string header, string value)
	{
		m_headerCollection.Add(header, value);
	}

	internal HttpWebRequest CreateWebRequest(Uri webUri)
	{
		return CreateWebRequest(webUri, WebRequest.Create);
	}

	internal HttpWebRequest CreateWebRequest(Uri webUri, BaseWebRequest baseWebRequest)
	{
		bool flag = webUri.Scheme == Uri.UriSchemeHttps;
		bool flag2 = false;
		string authority = webUri.Authority;
		if (!string.IsNullOrEmpty(SearchRegistryConfig.Instance.DefaultCrawlTarget))
		{
			SetCrawlTarget(SearchRegistryConfig.Instance.DefaultCrawlTarget, SearchRegistryConfig.Instance.UseSslWithDct, SearchRegistryConfig.Instance.UseDctForIntranet);
		}
		if (!string.IsNullOrEmpty(m_strCrawlTarget) && (m_fUseForIntranet || authority.IndexOf('.') != -1))
		{
			if (m_fUseSsl)
			{
				int port = webUri.Port;
				port = ((port != 80) ? ((SearchRegistryConfig.Instance.PortForSSL == 0) ? port : SearchRegistryConfig.Instance.PortForSSL) : ((SearchRegistryConfig.Instance.PortForHTTP == 0) ? port : SearchRegistryConfig.Instance.PortForHTTP));
				string uriString = string.Format(CultureInfo.InvariantCulture, "{0}://{1}:{2}", new object[3] { webUri.Scheme, m_strCrawlTarget, port });
				Uri baseUri = new Uri(uriString);
				webUri = new Uri(baseUri, webUri.AbsolutePath);
				flag = false;
			}
			else
			{
				string uriString2 = string.Format(CultureInfo.InvariantCulture, "http://{0}", new object[1] { m_strCrawlTarget });
				Uri baseUri2 = new Uri(uriString2);
				webUri = new Uri(baseUri2, webUri.AbsolutePath);
			}
			flag2 = true;
		}
		HttpWebRequest httpWebRequest = (HttpWebRequest)baseWebRequest(webUri);
		if (flag2)
		{
			httpWebRequest.Host = authority;
			if (flag)
			{
				httpWebRequest.Headers.Add("FRONT-END-HTTPS", "on");
			}
		}
		if (SearchRegistryConfig.Instance.ReuseHttpConnection)
		{
			httpWebRequest.UnsafeAuthenticatedConnectionSharing = true;
			if (SearchRegistryConfig.Instance.HTTPConnectionGroupCount > 0)
			{
				httpWebRequest.ConnectionGroupName = GetUserName() + Thread.CurrentThread.ManagedThreadId % SearchRegistryConfig.Instance.HTTPConnectionGroupCount;
			}
			else
			{
				httpWebRequest.ConnectionGroupName = GetUserName();
			}
		}
		if (Proxy != null)
		{
			httpWebRequest.Proxy = Proxy;
		}
		if (!string.IsNullOrEmpty(UserAgent))
		{
			httpWebRequest.UserAgent = UserAgent;
		}
		foreach (KeyValuePair<string, string> item in m_headerCollection)
		{
			if (item.Key == "If-Modified-Since")
			{
				httpWebRequest.IfModifiedSince = DateTime.Parse(item.Value);
			}
			else
			{
				httpWebRequest.Headers.Add(item.Key, item.Value);
			}
		}
		if (1 == m_iAuthenticationType && SearchRegistryConfig.Instance.UseClaimsCookies)
		{
			if (!string.IsNullOrEmpty(m_strClaimsCookies))
			{
				ULS.SendTraceTag(4072518u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Setting claims cookie");
				try
				{
					if (m_strClaimsCookies.StartsWith("Cookie: "))
					{
						httpWebRequest.Headers.Add(m_strClaimsCookies);
					}
					else
					{
						httpWebRequest.Headers.Add("Cookie", m_strClaimsCookies);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4072519u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Unexpected, "Failed to set cookie: {0}", ex);
					throw;
				}
			}
			else
			{
				httpWebRequest.CookieContainer = new CookieContainer();
			}
		}
		return httpWebRequest;
	}

	internal ICredentials GetCredentials(string strUrl)
	{
		if (m_iAuthenticationType == 2)
		{
			CredentialCache credentialCache = new CredentialCache();
			credentialCache.Add(new Uri(strUrl), "NTLM", m_ncBasic);
			credentialCache.Add(new Uri(strUrl), "Basic", m_ncBasic);
			return credentialCache;
		}
		if (m_iAuthenticationType == 3)
		{
			return null;
		}
		return CredentialCache.DefaultCredentials.GetCredential(new Uri(strUrl), "NTLM");
	}

	private uint CheckCookieExpired(WebHeaderCollection responseHeaders)
	{
		if (!string.IsNullOrEmpty(m_strClaimsCookies))
		{
			string text = responseHeaders["SPSessionAuthentication"];
			ULS.SendTraceTag(4072520u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "Access denied response received, the auth header value is {0}", text);
			return 2147750448u;
		}
		return 0u;
	}

	internal void ProcessResponse(WebResponse webResponse)
	{
		CorrelationID = webResponse.Headers["SPRequestGuid"];
		string text = webResponse.Headers["SPRequestDuration"];
		string text2 = webResponse.Headers["SPIisLatency"];
		int result = 0;
		if (!string.IsNullOrEmpty(text) && int.TryParse(text, out result) && result > 0)
		{
			SPRequestDuration = (uint)result;
		}
		if (!string.IsNullOrEmpty(text2) && int.TryParse(text2, out result) && result > 0)
		{
			SPIISLatency = (uint)result;
		}
		if (webResponse.ContentLength != -1)
		{
			ContentLength = (uint)webResponse.ContentLength;
		}
		string text3 = webResponse.Headers["Set-Cookie"];
		ResponseCookies = (string.IsNullOrEmpty(text3) ? null : text3.Substring(0, text3.IndexOf(';')));
	}

	internal void ProcessResponse(WebResponse webResponse, out string[] vHeaders)
	{
		vHeaders = null;
		ProcessResponse(webResponse);
		if (webResponse.Headers.Count > 0)
		{
			vHeaders = new string[2 * webResponse.Headers.Count];
			for (int i = 0; i < webResponse.Headers.Count; i++)
			{
				vHeaders[2 * i] = webResponse.Headers.Keys[i];
				vHeaders[2 * i + 1] = webResponse.Headers[i];
			}
		}
	}

	internal uint HandleException(Exception ex, uint lDefaultException)
	{
		string text = "";
		if (m_CorrelationID != null)
		{
			text = ", CorrelationID: " + m_CorrelationID.ToString();
		}
		if (ex != null)
		{
			ULS.SendTraceTag(4072521u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "Exception: *** {0} ***", ex.ToString());
		}
		if (ex is CrawlException)
		{
			CrawlException ex2 = (CrawlException)ex;
			if (ex2.ExceptionCode != 0)
			{
				m_strLastError = "CrawlException " + ex.Message + text;
				return ex2.ExceptionCode;
			}
		}
		if (ex is SoapException)
		{
			SoapException ex3 = (SoapException)ex;
			XmlNode detail = ex3.Detail;
			uint num = lDefaultException;
			bool flag = false;
			for (int i = 0; i < detail.ChildNodes.Count; i++)
			{
				XmlNode xmlNode = detail.ChildNodes.Item(i);
				if (xmlNode.Name == "errorstring")
				{
					m_strLastError = "SharePoint SOAP Exception " + xmlNode.InnerText;
				}
				if (xmlNode.Name == "errorcode")
				{
					num = Convert.ToUInt32(xmlNode.InnerText, 16);
					flag = true;
					if (num == 2147942414u)
					{
						num = 2147749316u;
					}
				}
			}
			m_strLastError += text;
			switch (num)
			{
			case 2147500037u:
			case 2148734464u:
				return 2147810591u;
			case 2164720900u:
			case 2181038086u:
			{
				string text2 = ((detail.OuterXml == null) ? string.Empty : detail.OuterXml.ToString());
				ULS.SendTraceTag(4072522u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "Soap Exception {0} Converted to HTTP 404", text2);
				return 2147750401u;
			}
			default:
				if (!flag && ex.HResult == -2146233087)
				{
					return 2147750408u;
				}
				return num;
			}
		}
		if (ex is COMException)
		{
			COMException ex4 = (COMException)ex;
			m_strLastError = "SharePoint COM exception " + ex4.Message + text;
			return (uint)ex4.ErrorCode;
		}
		if (ex is WebException)
		{
			WebException ex5 = (WebException)ex;
			m_strLastError = "WebException " + ex5.Status.ToString() + " " + ex5.Message + text;
			uint num2 = 0u;
			switch (ex5.Status)
			{
			case WebExceptionStatus.ProtocolError:
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)ex5.Response;
				m_strLastError = "WebException HttpStatusCode " + httpWebResponse.StatusCode.ToString() + " " + ex5.Message + text;
				switch (httpWebResponse.StatusCode)
				{
				case HttpStatusCode.Forbidden:
					return 2147750405u;
				case HttpStatusCode.Unauthorized:
					num2 = CheckCookieExpired(httpWebResponse.Headers);
					if (num2 != 0)
					{
						return num2;
					}
					return 2147750405u;
				case HttpStatusCode.BadRequest:
					return 2147750408u;
				case HttpStatusCode.Conflict:
					return 2147750402u;
				case HttpStatusCode.InternalServerError:
					return 2147750406u;
				case HttpStatusCode.NotFound:
					return 2147750401u;
				case HttpStatusCode.RequestTimeout:
					return 2147749243u;
				case HttpStatusCode.Found:
					num2 = CheckCookieExpired(httpWebResponse.Headers);
					if (num2 != 0)
					{
						return num2;
					}
					return 2147810578u;
				case HttpStatusCode.MovedPermanently:
					return 2147810578u;
				case HttpStatusCode.ServiceUnavailable:
					if (httpWebResponse.Headers != null)
					{
						string[] values = httpWebResponse.Headers.GetValues("SharePointError");
						if (values != null && values.Length == 1 && values[0] == "2")
						{
							return 2147810576u;
						}
					}
					return 2147750400u;
				default:
					return 2147750404u;
				}
			}
			case WebExceptionStatus.Timeout:
				return 2147749243u;
			case WebExceptionStatus.NameResolutionFailure:
				return 2147750433u;
			case WebExceptionStatus.ConnectFailure:
				return 2147750400u;
			case WebExceptionStatus.RequestCanceled:
				return 2147750400u;
			default:
				return 2147750404u;
			}
		}
		m_strLastError = "Unknown exception " + ex.Message + text;
		return lDefaultException;
	}

	internal void ResetLastError()
	{
		m_strLastError = "";
	}
}
