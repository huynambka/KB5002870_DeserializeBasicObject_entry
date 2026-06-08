using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public class SPChunkedCookieHandler : CookieHandler
{
	private ChunkedCookieHandler m_CookieHandler;

	private SPSameSiteMode m_SameSite = (SPSameSiteMode)(-1);

	public SPSameSiteMode SameSite
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Invalid comparison between Unknown and I4
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			SPSameSiteMode val = m_SameSite;
			if ((int)val == -1)
			{
				val = (SPSameSiteMode)0;
			}
			return val;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_SameSite = value;
		}
	}

	public SPChunkedCookieHandler()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		m_CookieHandler = new ChunkedCookieHandler();
		((CookieHandler)m_CookieHandler).Path = "/";
		ChunkedCookieHandler cookieHandler = m_CookieHandler;
		TimeSpan? persistentSessionLifetime = (((CookieHandler)this).PersistentSessionLifetime = SPSecurityTokenServiceManager.LocalOrThrow.CookieLifetime);
		((CookieHandler)cookieHandler).PersistentSessionLifetime = persistentSessionLifetime;
		m_SameSite = (SPSameSiteMode)0;
	}

	public SPChunkedCookieHandler(int chunkSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		m_CookieHandler = new ChunkedCookieHandler(chunkSize);
		((CookieHandler)m_CookieHandler).Path = "/";
		ChunkedCookieHandler cookieHandler = m_CookieHandler;
		TimeSpan? persistentSessionLifetime = (((CookieHandler)this).PersistentSessionLifetime = SPSecurityTokenServiceManager.LocalOrThrow.CookieLifetime);
		((CookieHandler)cookieHandler).PersistentSessionLifetime = persistentSessionLifetime;
		m_SameSite = (SPSameSiteMode)0;
	}

	private string GetNameForRequest(string inputName, HttpContext context)
	{
		if (string.IsNullOrWhiteSpace(inputName))
		{
			ULS.SendTraceTag(19178774u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "The inputName is null or empty.");
			throw new ArgumentNullException("The inputName is null or empty.");
		}
		if (context == null)
		{
			ULS.SendTraceTag(19178775u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "The context is null.");
			throw new ArgumentNullException("The context is null.");
		}
		string text = null;
		if (SPUtility.IsOfficeClientIDCRLRequest(context) && string.Equals(inputName, "FedAuth", StringComparison.OrdinalIgnoreCase) && !SPUtility.IsBearerSuppressedForOfficeClients())
		{
			ULS.SendTraceTag(19178776u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Using OAuth cookie name. CookieName: '{0}'.", new object[1] { "SPOIDCRL" });
			return "SPOIDCRL";
		}
		ULS.SendTraceTag(19178777u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)50, "Using input cookie name. CookieName: '{0}'.", new object[1] { inputName });
		return inputName;
	}

	private static string GetCookieName(string name, int index)
	{
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(51400977u), ULSCat.msoulscat_WSS_Cookies, "name", name);
		SPArgumentHelper.LogAndThrowOnNegative(TaggingUtilities.ReserveTag(51400978u), ULSCat.msoulscat_WSS_Cookies, "index", index);
		string result = name;
		if (index != 0)
		{
			result = name + index.ToString(CultureInfo.InvariantCulture);
		}
		return result;
	}

	[Obsolete("The HttpCookieCollection displays some inconsistent behaivour depending on if it's from the HttpRequest or the HttpResponse so please use the appropriate GetCookies method.")]
	private IEnumerable<HttpCookie> GetCookies(string name, HttpCookieCollection cookies)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (cookies == null)
		{
			throw new ArgumentNullException("cookies");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "name");
		}
		int i = 0;
		GetCookieName(name, i);
		while (true)
		{
			string cookieName = GetCookieName(name, i);
			HttpCookie cookie = cookies[cookieName];
			if (cookie != null)
			{
				yield return cookie;
				i++;
				continue;
			}
			break;
		}
	}

	public static IEnumerable<HttpCookie> GetCookies(string name, HttpRequest request)
	{
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(51400979u), ULSCat.msoulscat_WSS_Cookies, "name", name);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(51400980u), ULSCat.msoulscat_WSS_Cookies, "request", request);
		if (request.Cookies == null)
		{
			ULS.SendTraceTag(51400981u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cookies, (ULSTraceLevel)10, "The request cookies collection is null. Name: '{0}'.", new object[1] { name });
			yield break;
		}
		int i = 0;
		while (true)
		{
			string cookieName = GetCookieName(name, i);
			HttpCookie cookie = request.Cookies[cookieName];
			if (cookie != null)
			{
				ULS.SendTraceTag(51400982u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cookies, (ULSTraceLevel)200, "Got a request cookie. Name: '{0}'.", new object[1] { cookie.Name });
				yield return cookie;
				i++;
				continue;
			}
			break;
		}
	}

	public static IEnumerable<HttpCookie> GetCookies(string name, HttpResponse response)
	{
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(51400983u), ULSCat.msoulscat_WSS_Cookies, "name", name);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(51400984u), ULSCat.msoulscat_WSS_Cookies, "response", response);
		if (response.Cookies == null)
		{
			ULS.SendTraceTag(51400985u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cookies, (ULSTraceLevel)10, "The response cookies collection is null. Name: '{0}'.", new object[1] { name });
			yield break;
		}
		if (response.Cookies.AllKeys == null || response.Cookies.AllKeys.Length == 0)
		{
			ULS.SendTraceTag(51400986u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cookies, (ULSTraceLevel)100, "The response cookies collection has no cookies. Name: '{0}'.", new object[1] { name });
			yield break;
		}
		HashSet<string> allKeys = new HashSet<string>(response.Cookies.AllKeys);
		int i = 0;
		while (true)
		{
			string cookieName = GetCookieName(name, i);
			if (allKeys.Contains(cookieName))
			{
				HttpCookie cookie = response.Cookies[cookieName];
				if (cookie != null)
				{
					ULS.SendTraceTag(51400987u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cookies, (ULSTraceLevel)200, "Got a response cookie. Name: '{0}'.", new object[1] { cookie.Name });
					yield return cookie;
					i++;
					continue;
				}
				break;
			}
			break;
		}
	}

	protected override void DeleteCore(string name, string path, string domain, HttpContext context)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(51400988u), ULSCat.msoulscat_WSS_Cookies, "name", name);
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(51400989u), ULSCat.msoulscat_WSS_Cookies, "context", context);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOnPremOAuthCookieExchange))
		{
			name = GetNameForRequest(name, context);
		}
		SPMonitoredScope val = new SPMonitoredScope("SPChunkedCookieHandler.DeleteCore");
		try
		{
			int num = 0;
			foreach (HttpCookie cookie in GetCookies(name, context.Request))
			{
				cookie.Value = string.Empty;
				cookie.Expires = new DateTime(1970, 1, 1);
				cookie.Path = "/";
				if (!string.IsNullOrEmpty(domain))
				{
					cookie.Domain = domain;
					ULS.SendTraceTag(51400990u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cookies, (ULSTraceLevel)100, "Setting domain on cookie. Domain: '{0}', Name: '{1}'.", new object[2] { cookie.Domain, cookie.Name });
				}
				cookie.Secure = ((CookieHandler)this).RequireSsl;
				cookie.HttpOnly = ((CookieHandler)this).HideFromClientScript;
				SPCookieSameSiteLogic.SetSameSiteCookieValue(context, cookie, SameSite);
				context.Response.Cookies.Remove(cookie.Name);
				context.Response.Cookies.Add(cookie);
				ULS.SendTraceTag(51400991u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cookies, (ULSTraceLevel)200, "Deleting cookie. Name: '{0}'.");
				num++;
			}
			ULS.SendTraceTag(51400992u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cookies, (ULSTraceLevel)100, "Removed '{0}' cookie(s). NamePrefix: '{1}'.", new object[2] { num, name });
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override byte[] ReadCore(string name, HttpContext context)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		if (name == null)
		{
			string text = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160655u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPChunkedCookieHandler.DeleteCore: The name is null. Stack: '{0}'.", new object[1] { text });
			throw new ArgumentNullException("name");
		}
		if (context == null)
		{
			string text2 = SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10);
			ULS.SendTraceTag(2160656u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, "SPChunkedCookieHandler.DeleteCore: The context is null. Stack: '{0}'.", new object[1] { text2 });
			throw new ArgumentNullException("context");
		}
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOnPremOAuthCookieExchange) && !SPGlobal.IsSPO)
		{
			name = GetNameForRequest(name, context);
		}
		byte[] array = null;
		SPMonitoredScope val = new SPMonitoredScope("SPChunkedCookieHandler.ReadCore::WifCodeCall");
		try
		{
			array = ((CookieHandler)m_CookieHandler).Read(name, context);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPMonitoredScope val2 = new SPMonitoredScope("SPChunkedCookieHandler.ReadCore");
		try
		{
			if (!SPUtility.UseCookieForClaimsAuth(context))
			{
				if (array == null || !SPUtility.IsForceWindowsOnlyRequest(context.Request))
				{
					string tokenValue = context.Request.ServerVariables["AUTH_USER"];
					array = SPTokenCache.WriteTokenXml(tokenValue);
				}
			}
			else if (array != null)
			{
				ULS.SendTraceTag(1430993u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)200, "SPChunkedCookieHandler: Read cookie(s) with name '{0}' for request '{1}'.", new object[2]
				{
					name,
					SPAlternateUrl.ContextUri
				});
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return array;
	}

	protected override void WriteCore(byte[] value, string name, string path, string domain, DateTime expirationTime, bool secure, bool httpOnly, HttpContext context)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		SPArgumentHelper.LogAndThrowOnWhiteSpace(TaggingUtilities.ReserveTag(51400993u), ULSCat.msoulscat_WSS_Cookies, "name", name);
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(51400994u), ULSCat.msoulscat_WSS_Cookies, "context", context);
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenOnPremOAuthCookieExchange))
		{
			name = GetNameForRequest(name, context);
		}
		SPMonitoredScope val = new SPMonitoredScope("SPChunkedCookieHandler.WriteCore");
		try
		{
			if (!SPUtility.UseCookieForClaimsAuth(context) && !SPUtility.IsForceWindowsOnlyRequest(context.Request))
			{
				ULS.SendTraceTag(51400995u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cookies, (ULSTraceLevel)100, "Claims Windows Sign-In: Not writing a cookie for request.");
				return;
			}
			secure = (string.Equals(Uri.UriSchemeHttps, SPAlternateUrl.ContextUri.Scheme, StringComparison.OrdinalIgnoreCase) ? true : false);
			if (!string.Equals(path, "/", StringComparison.OrdinalIgnoreCase))
			{
				path = "/";
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_WSS_Cookies, (ULSTraceLevel)100))
			{
				bool flag = expirationTime.Equals(DateTime.MinValue);
				ULS.SendTraceTag(51401025u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Cookies, (ULSTraceLevel)100, "Writing cookie(s). Name: '{0}', Domain: '{1}', Path: '{2}', Secure: '{3}', HttpOnly: '{4}', Session: '{5}', Expiration: '{6}'.", new object[7]
				{
					name,
					domain,
					path,
					secure,
					httpOnly,
					flag,
					(!flag) ? LogExpiration(expirationTime) : string.Empty
				});
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPMonitoredScope val2 = new SPMonitoredScope("SPChunkedCookieHandler.WriteCore::WifCodeCall");
		try
		{
			((CookieHandler)m_CookieHandler).Write(value, name, path, domain, expirationTime, secure, httpOnly, context);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		SPMonitoredScope val3 = new SPMonitoredScope("SPChunkedCookieHandler.WriteCore::Fixup");
		try
		{
			foreach (HttpCookie cookie in GetCookies(name, context.Response))
			{
				if (cookie != null)
				{
					SPCookieSameSiteLogic.SetSameSiteCookieValue(context, cookie, SameSite);
				}
			}
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	private string LogExpiration(DateTime expirationTime)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.AppendFormat("ExpirationTime '{0}'", expirationTime.ToString());
		stringBuilder.AppendFormat(",PersistentSessionLifetime '{0}'", ((CookieHandler)this).PersistentSessionLifetime.ToString());
		stringBuilder.AppendFormat(",CookieHandler.PersistentSessionLifetime '{0}'", ((CookieHandler)m_CookieHandler).PersistentSessionLifetime.ToString());
		stringBuilder.AppendFormat(",CookieLieftime '{0}'", SPSecurityTokenServiceManager.LocalOrThrow.CookieLifetime.ToString());
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}
}
