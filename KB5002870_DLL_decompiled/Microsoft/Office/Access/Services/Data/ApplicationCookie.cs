using System;
using System.Threading;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.Proxy;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Data;

public class ApplicationCookie : HtmlContainerControl
{
	private const string UserCookieIdCorrelationKey = "AccSrv_ULS_UserCookieId";

	private const string CookieValueComponentDelimiter = ".";

	private static readonly byte[] UserCookieIdSignature = new byte[4] { 154, 178, 170, 85 };

	private static int s_cookieCount;

	private static int s_randomCookieNumber = new Random(Environment.TickCount).Next();

	private string m_absoluteApplicationUrl;

	private string m_relativeApplicationUrl;

	private ContextScope m_contextScope;

	private bool m_isSecureConnection;

	internal string RelativeWebUrl => m_relativeApplicationUrl;

	internal string RelativeWebUrlEncoded => StringUtilities.EncodeForHttpHeader(RelativeWebUrl, encodeUnicode: true);

	internal string AbsoluteWebUrl => m_absoluteApplicationUrl;

	public ApplicationCookie()
	{
	}

	public ApplicationCookie(string tagName)
		: base(tagName)
	{
	}

	public ApplicationCookie(HttpContext context)
	{
		Initialize(context);
	}

	public static Guid GetUserCookieId()
	{
		TryGetUserCookieId(GetCookie(), out var cookieId);
		return cookieId;
	}

	public static bool LogUserCookieId()
	{
		if (!TryGetUserCookieId(GetCookie(), out var cookieId))
		{
			return false;
		}
		ULS.SendTraceTag(1632355u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "*** User cookie ID is associated with the ULS correlation ID for this request. User Cookie ID: '{0}'.", cookieId);
		ULS.CorrelationAdd("AccSrv_ULS_UserCookieId", cookieId.ToString());
		return true;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Initialize(Context);
	}

	private static HttpCookie GetCookie()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			ULS.SendTraceTag(1632384u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "ApplicationCookie.GetCookie: No HTTP context available.");
			return null;
		}
		return current.Request.Cookies["AccSrv_ApplicationId_Cookie"];
	}

	private static string GetCookieValue(HttpCookie cookie)
	{
		return Encoding.UrlKeyValueDecode(cookie.Value);
	}

	private static bool TryGetCookieValueComponents(HttpCookie cookie, out int randomCookieNumber, out int cookieCount, out int urlHashCode, out int userHashCode)
	{
		randomCookieNumber = 0;
		cookieCount = 0;
		urlHashCode = 0;
		userHashCode = 0;
		if (cookie == null)
		{
			return false;
		}
		string cookieValue = GetCookieValue(cookie);
		string[] array = cookieValue.Split(new string[1] { "." }, StringSplitOptions.None);
		if (array.Length != 4)
		{
			return false;
		}
		if (!int.TryParse(array[0], out randomCookieNumber))
		{
			return false;
		}
		if (!int.TryParse(array[1], out cookieCount))
		{
			return false;
		}
		if (!int.TryParse(array[2], out urlHashCode))
		{
			return false;
		}
		if (!int.TryParse(array[3], out userHashCode))
		{
			return false;
		}
		return true;
	}

	private static int NextCookie()
	{
		return Interlocked.Increment(ref s_cookieCount);
	}

	private static bool TryGetUserCookieId(HttpCookie cookie, out Guid cookieId)
	{
		if (cookie == null)
		{
			ULS.SendTraceTag(1632385u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationCookie.TryGetUserCookieId: No cookie available.");
			cookieId = Guid.Empty;
			return false;
		}
		if (!TryGetCookieValueComponents(cookie, out var randomCookieNumber, out var cookieCount, out var _, out var _))
		{
			ULS.SendTraceTag(1632386u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "ApplicationCookie.TryGetUserSessionId: Failed to get cookie components.");
			cookieId = Guid.Empty;
			return false;
		}
		int hashCode = cookie.Value.GetHashCode();
		byte[] array = new byte[8]
		{
			(byte)(randomCookieNumber & 0xFF),
			(byte)((randomCookieNumber >> 8) & 0xFF),
			(byte)((randomCookieNumber >> 16) & 0xFF),
			(byte)((randomCookieNumber >> 24) & 0xFF),
			0,
			0,
			0,
			0
		};
		UserCookieIdSignature.CopyTo(array, 4);
		cookieId = new Guid(cookieCount, (short)(hashCode >> 16), (short)(hashCode & 0xFFFF), array);
		return true;
	}

	private void Initialize(HttpContext context)
	{
		Application application = ContextScope.Current.Application;
		m_relativeApplicationUrl = application.ServerRelativeUrl.ToString();
		if (m_relativeApplicationUrl.EndsWith("/", StringComparison.Ordinal))
		{
			m_relativeApplicationUrl = m_relativeApplicationUrl.Substring(0, m_relativeApplicationUrl.Length - 1);
		}
		m_absoluteApplicationUrl = application.Url.ToString();
		m_isSecureConnection = application.Url.Scheme == Uri.UriSchemeHttps;
		if (context != null)
		{
			EnsureApplicationCookie();
		}
	}

	private HttpCookie CreateCookie()
	{
		HttpCookie httpCookie = new HttpCookie("AccSrv_ApplicationId_Cookie");
		httpCookie.Path = m_relativeApplicationUrl;
		httpCookie.HttpOnly = true;
		httpCookie.Secure = m_isSecureConnection;
		return httpCookie;
	}

	private void SaveCookie()
	{
		HttpCookie httpCookie = CreateCookie();
		string staticUserName = ServerSession.StaticUserName;
		int num = NextCookie();
		string text = string.Join(".", s_randomCookieNumber, num, m_absoluteApplicationUrl.GetHashCode(), staticUserName.GetHashCode());
		httpCookie.Value = Encoding.UrlKeyValueEncode(text);
		HttpContext.Current.Response.Cookies.Add(httpCookie);
		if (IsCookieValid())
		{
			ULS.SendTraceTag(1632387u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationCookie.SaveCookie: Saved new cookie. Cookie Value: '{0}'.", text);
		}
		else
		{
			ULS.SendTraceTag(1632388u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ApplicationCookie.SaveCookie: Newly created cookie is invalid. Cookie Value: '{0}'.", text);
		}
	}

	private bool IsCookieValid()
	{
		HttpCookie cookie = GetCookie();
		if (!TryGetCookieValueComponents(cookie, out var _, out var _, out var urlHashCode, out var userHashCode))
		{
			return false;
		}
		if (urlHashCode != m_absoluteApplicationUrl.GetHashCode())
		{
			return false;
		}
		string staticUserName = ServerSession.StaticUserName;
		if (userHashCode != staticUserName.GetHashCode())
		{
			return false;
		}
		return true;
	}

	private void EnsureApplicationCookie()
	{
		if (!IsCookieValid())
		{
			SaveCookie();
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		m_contextScope = new ContextScope(ApplicationHost.GetRequestContext());
	}

	protected override void OnUnload(EventArgs e)
	{
		if (m_contextScope != null)
		{
			m_contextScope.Dispose();
		}
		base.OnUnload(e);
	}
}
