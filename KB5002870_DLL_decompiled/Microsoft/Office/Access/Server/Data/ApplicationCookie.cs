using System;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Access.Server.Application;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Server.Data;

public class ApplicationCookie : HtmlContainerControl
{
	private const string ThreadDataSlotCounter = "AccSrvApplicationCorrelationIdCounter";

	private const string ApplicationSessionId = "UserSessionId";

	private static readonly byte[] CorrelationApplicationIdSignature = new byte[4] { 154, 178, 170, 85 };

	[ThreadStatic]
	private static int s_threadCookieCounter;

	private static int s_cookieCounter;

	private static int s_randomCookieNumber = new Random(Environment.TickCount).Next();

	private string m_absoluteWebUrl;

	private string m_relativeWebUrl;

	internal string RelativeWebUrl => m_relativeWebUrl;

	internal string AbsoluteWebUrl => m_absoluteWebUrl;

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

	public static Guid GenerateCorrelationId()
	{
		GenerateCorrelationId(GetApplicationCookie(), out var correlationId);
		return correlationId;
	}

	public static bool StartApplicationCorrelationId()
	{
		if (s_threadCookieCounter != 0)
		{
			s_threadCookieCounter++;
			return true;
		}
		HttpCookie applicationCookie = GetApplicationCookie();
		if (!GenerateCorrelationId(applicationCookie, out var correlationId))
		{
			return false;
		}
		ULS.CorrelationStart(correlationId);
		ULSUtilities.LogCurrentUserName();
		ULS.CorrelationAdd("UserSessionId", GetCookieValue(applicationCookie));
		ULSUtilities.LogApplicationUrl();
		s_threadCookieCounter = 1;
		return true;
	}

	public static void EndApplicationCorrelationId()
	{
		if (s_threadCookieCounter == 0)
		{
			ULS.SendTraceTag(1634612842u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.High, "ApplicationCookie.EndApplicationCorrelationId: Application cookie counter has value 0.");
			return;
		}
		s_threadCookieCounter--;
		if (s_threadCookieCounter == 0)
		{
			ULS.CorrelationEnd();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Initialize(Context);
	}

	private static HttpCookie GetApplicationCookie()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			ULS.SendTraceTag(1634612836u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.High, "ApplicationCookie.GetApplicationCookie: No HttpContext available.");
			return null;
		}
		return current.Request.Cookies["AccSrv_ApplicationId_Cookie"];
	}

	private static string GetCookieValue(HttpCookie cookie)
	{
		return SPHttpUtility.UrlKeyValueDecode(cookie.Value);
	}

	private static bool ApplicationCookieParts(HttpCookie cookie, out int randomCookieNumber, out int cookieCounter, out int urlHashCode, out int userHashCode)
	{
		randomCookieNumber = 0;
		cookieCounter = 0;
		urlHashCode = 0;
		userHashCode = 0;
		if (cookie == null)
		{
			return false;
		}
		string cookieValue = GetCookieValue(cookie);
		string[] array = cookieValue.Split('.');
		if (array.Length != 4)
		{
			return false;
		}
		if (!int.TryParse(array[0], out randomCookieNumber))
		{
			return false;
		}
		if (!int.TryParse(array[1], out cookieCounter))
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
		return Interlocked.Increment(ref s_cookieCounter);
	}

	private static bool GenerateCorrelationId(HttpCookie cookie, out Guid correlationId)
	{
		if (cookie == null)
		{
			ULS.SendTraceTag(1634612838u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.High, "ApplicationCookie.GenerateCorrelationId: No application cookie available.");
			correlationId = Guid.Empty;
			return false;
		}
		if (!ApplicationCookieParts(cookie, out var randomCookieNumber, out var cookieCounter, out var _, out var _))
		{
			ULS.SendTraceTag(1634612840u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.High, "ApplicationCookie.GenerateCorrelationId: Failed to get application cookie parts.");
			correlationId = Guid.Empty;
			return false;
		}
		int hashCode = cookie.GetHashCode();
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
		CorrelationApplicationIdSignature.CopyTo(array, 4);
		correlationId = new Guid(cookieCounter, (short)(hashCode >> 16), (short)(hashCode & 0xFFFF), array);
		return true;
	}

	private void Initialize(HttpContext context)
	{
		SPWeb contextWeb = SPControl.GetContextWeb(context);
		m_relativeWebUrl = contextWeb.ServerRelativeUrl;
		if (m_relativeWebUrl.EndsWith("/", StringComparison.Ordinal))
		{
			m_relativeWebUrl = m_relativeWebUrl.Substring(0, m_relativeWebUrl.Length - 1);
		}
		m_absoluteWebUrl = contextWeb.Url;
		if (context != null)
		{
			EnsureApplicationCookie();
		}
	}

	private HttpCookie CreateApplicationCookie()
	{
		string name = "AccSrv_ApplicationId_Cookie";
		HttpCookie httpCookie = new HttpCookie(name);
		httpCookie.Path = m_relativeWebUrl;
		httpCookie.HttpOnly = true;
		return httpCookie;
	}

	private void SaveApplicationCookie()
	{
		HttpCookie httpCookie = CreateApplicationCookie();
		string staticUserName = AccessServerSession.StaticUserName;
		int num = NextCookie();
		string text = s_randomCookieNumber.ToString(CultureInfo.InvariantCulture) + "." + num.ToString(CultureInfo.InvariantCulture) + "." + m_absoluteWebUrl.GetHashCode().ToString(CultureInfo.InvariantCulture) + "." + staticUserName.GetHashCode().ToString(CultureInfo.InvariantCulture);
		httpCookie.Value = SPHttpUtility.UrlKeyValueEncode(text);
		HttpContext.Current.Response.Cookies.Add(httpCookie);
		if (StartApplicationCorrelationId())
		{
			ULS.SendTraceTag(1634612844u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "ApplicationCookie.SaveApplicationCookie: Created new application cookie: {0}.", text);
			EndApplicationCorrelationId();
		}
		else
		{
			ULS.SendTraceTag(1634612845u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "ApplicationCookie.SaveApplicationCookie: Failed to created correlatation id for new application cookie: {0}.", text);
		}
	}

	private bool IsApplicationCookieValid()
	{
		HttpCookie cookie = HttpContext.Current.Request.Cookies["AccSrv_ApplicationId_Cookie"];
		if (!ApplicationCookieParts(cookie, out var _, out var _, out var urlHashCode, out var userHashCode))
		{
			return false;
		}
		if (urlHashCode != m_absoluteWebUrl.GetHashCode())
		{
			return false;
		}
		string staticUserName = AccessServerSession.StaticUserName;
		if (userHashCode != staticUserName.GetHashCode())
		{
			return false;
		}
		return true;
	}

	private void EnsureApplicationCookie()
	{
		if (!IsApplicationCookieValid())
		{
			SaveApplicationCookie();
		}
	}
}
