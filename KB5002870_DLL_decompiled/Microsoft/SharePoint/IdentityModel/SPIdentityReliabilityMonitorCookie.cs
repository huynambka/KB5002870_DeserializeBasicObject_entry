using System;
using System.Collections.Specialized;
using System.Text;
using System.Web;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.IdentityModel;

public class SPIdentityReliabilityMonitorCookie : SPIdentityReliabilityMonitorCookieBase
{
	private const string ADALCookieName = "SPOADAL";

	private const int DisableSecureCookieFix = 114;

	private char[] keyValueSeperator = new char[1] { '=' };

	private char[] keyValuePairSeperator = new char[1] { '&' };

	protected string m_CookieDomain;

	protected string m_CookiePath;

	protected NameValueCollection m_contents;

	public object this[string property]
	{
		get
		{
			if (m_contents == null)
			{
				return null;
			}
			object obj = m_contents[property];
			if (obj == null)
			{
				return Guid.Empty.ToString();
			}
			return obj;
		}
	}

	public SPIdentityReliabilityMonitorCookie(HttpContext context)
		: this(context, GetRootDomain(context))
	{
	}

	public SPIdentityReliabilityMonitorCookie(HttpContext context, string cookieDomain)
		: this(context, cookieDomain, "/")
	{
	}

	public SPIdentityReliabilityMonitorCookie(HttpContext context, string cookieDomain, string cookiePath)
		: base(context, "SPOADAL")
	{
		m_CookieDomain = cookieDomain;
		m_CookiePath = cookiePath;
		m_CookieHandler = (CookieHandler)(object)new SPChunkedCookieHandler();
	}

	private static string GetRootDomain(HttpContext context)
	{
		string result = string.Empty;
		if (context != null && context.Request != null && null != context.Request.Url)
		{
			result = $"{context.Request.Url.Host}";
		}
		return result;
	}

	public virtual void AddPropertyValue(string property, string value)
	{
		if (m_contents == null)
		{
			Read();
		}
		if (m_contents[property] != null)
		{
			m_contents.Remove(property);
		}
		m_contents.Add(property, value);
	}

	public virtual void Remove()
	{
		Empty();
		string value = string.Empty;
		if ("false" == m_Context.Request.Browser["supportsEmptyStringInCookieValue"])
		{
			value = "NoCookie";
		}
		HttpCookie httpCookie = m_Context.Request.Cookies["SPOADAL"];
		if (httpCookie == null)
		{
			return;
		}
		httpCookie.Value = value;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null || !local.ServerDebugFlags.Contains(114))
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				httpCookie.Secure = true;
			}
			httpCookie.HttpOnly = true;
		}
		m_Context.Response.Cookies.Remove("SPOADAL");
		m_Context.Response.Cookies.Add(httpCookie);
	}

	public virtual void Empty()
	{
		m_contents = new NameValueCollection();
	}

	public virtual void Read()
	{
		if (m_contents != null)
		{
			return;
		}
		m_contents = new NameValueCollection();
		byte[] array = base.ReadCore();
		if (array == null)
		{
			return;
		}
		string text = Encoding.UTF8.GetString(array, 0, array.Length);
		string[] array2 = null;
		string[] array3 = text.Split(keyValuePairSeperator);
		foreach (string text2 in array3)
		{
			array2 = text2.Split(keyValueSeperator, 2);
			if (array2.Length == 0)
			{
				continue;
			}
			if (1 == array2.Length)
			{
				if (m_contents[array2[0]] != null)
				{
					m_contents.Remove(array2[0]);
				}
				m_contents.Add(array2[0], null);
			}
			else
			{
				if (m_contents[array2[0]] != null)
				{
					m_contents.Remove(array2[0]);
				}
				m_contents.Add(array2[0], array2[1]);
			}
		}
	}

	public virtual void Write()
	{
		if (m_contents == null)
		{
			Read();
		}
		byte[] value = ToByteArray();
		base.WriteCore(value, m_CookiePath, m_CookieDomain, DateTime.MinValue, requiresSsl: false, hideFromClientScript: false);
	}

	protected virtual byte[] ToByteArray()
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (string key in m_contents.Keys)
		{
			if (!flag)
			{
				stringBuilder.Append(keyValuePairSeperator);
			}
			stringBuilder.Append(key);
			stringBuilder.Append(keyValueSeperator);
			stringBuilder.Append(m_contents[key]);
			flag = false;
		}
		return Encoding.UTF8.GetBytes(stringBuilder.ToString());
	}
}
