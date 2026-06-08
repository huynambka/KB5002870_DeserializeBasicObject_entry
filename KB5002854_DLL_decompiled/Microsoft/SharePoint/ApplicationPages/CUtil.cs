using System;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages;

public sealed class CUtil
{
	internal const string strGroup = "Group";

	internal const string strID = "ID";

	internal const string strRole = "role";

	internal const string strWeb = "web";

	internal const string strList = "list";

	internal const int iGuidLen = 40;

	internal const string strRolePage = "role.aspx";

	internal const string strUserPage = "user.aspx";

	internal const string strSettingsPage = "settings.aspx";

	internal const string strAclInvPage = "aclinv.aspx";

	internal const string strAclInvUsersParam = "users";

	internal const string strRecycleBinPage = "RecycleBin.aspx";

	internal const string strAdminRecycleBinPage = "AdminRecycleBin.aspx";

	internal const string strSecondStageRecycleBinPage = "AdminRecycleBin.aspx?View=2";

	internal const string strGroupRecycleBinPage = "GroupRecycleBin.aspx";

	internal const string strGroupOwnerRecycleBinPage = "GroupOwnerRecycleBin.aspx";

	internal const string strEditNavPage = "editnav.aspx";

	internal const string strListSettingsPage = "listedit.aspx";

	internal const string strStorageMetricsPage = "storman.aspx";

	internal const string strMyPermissionsPage = "MyPermissions.aspx";

	internal const string strVersionPage = "versions.aspx";

	internal const string strCatchAccessDeniedType = "CatchAccessDeniedType";

	internal const string strCatchAccessDeniedName = "CatchAccessDeniedName";

	internal const string PeoplePage = "people.aspx";

	internal const uint nMaxStrLen = 10000u;

	private const uint DefaultQueryStringMaxLength = 2048u;

	private CUtil()
	{
	}

	internal static string GetLayoutsRelativeGroupMembershipPage(SPMember member)
	{
		return "people.aspx?MembershipGroupId=" + member.ID.ToString(CultureInfo.InvariantCulture);
	}

	internal static bool FValidString(string strIn)
	{
		return FValidString(strIn, 2048u);
	}

	internal static bool FValidString(string strIn, uint nMaxLength)
	{
		if (!string.IsNullOrEmpty(strIn))
		{
			return strIn.Length <= nMaxLength;
		}
		return false;
	}

	internal static void GetRequiredQS(Page pgIn, string strName, out string strValue)
	{
		GetRequiredQS(pgIn, strName, 2048u, out strValue);
	}

	public static void GetRequiredQS(Page pgIn, string strName, uint nMaxLength, out string strValue)
	{
		string value = SPRequestParameterUtility.GetValue<string>(pgIn.Request, strName);
		if (!FValidString(value, nMaxLength))
		{
			throw new ArgumentException(SPResource.GetString("MissingRequiredQueryString", new object[1] { strName }));
		}
		strValue = value;
	}

	internal static string GetHtmlEncodedResourceString(string resourceFile, string resourceId)
	{
		return SPHttpUtility.HtmlEncode((string)HttpContext.GetGlobalResourceObject(resourceFile, resourceId, Thread.CurrentThread.CurrentUICulture));
	}

	public static string StrGetWebRelativePath(Page pgIn)
	{
		string originalServerRelativeRequestUrl = SPUtility.OriginalServerRelativeRequestUrl;
		originalServerRelativeRequestUrl = originalServerRelativeRequestUrl.TrimEnd('/');
		int num = originalServerRelativeRequestUrl.LastIndexOf("/");
		if (num > 0)
		{
			originalServerRelativeRequestUrl = SPHttpUtility.UrlPathEncode(SPHttpUtility.UrlPathDecode(originalServerRelativeRequestUrl, true), true);
			int num2 = originalServerRelativeRequestUrl.IndexOfAny(new char[2] { '?', '#' });
			if (num2 > 0)
			{
				originalServerRelativeRequestUrl = originalServerRelativeRequestUrl.Substring(0, num2);
			}
			num = originalServerRelativeRequestUrl.LastIndexOf("/");
			if (num > 0)
			{
				return originalServerRelativeRequestUrl.Substring(0, num + 1);
			}
			return string.Empty;
		}
		return string.Empty;
	}

	public static string StrGetRelativeUrl(Page pgIn, string strPage, string strGrpName)
	{
		string text = StrGetWebRelativePath(pgIn) + strPage;
		if (FValidString(strGrpName))
		{
			string text2 = text;
			text = text2 + "?" + SPHttpUtility.UrlKeyValueEncode("Group") + "=" + SPHttpUtility.UrlKeyValueEncode(strGrpName);
		}
		return text;
	}

	public static string StrGetRelativeUrl(Page pgIn, string strPage, string strQSName, string strQSValue)
	{
		string text = StrGetWebRelativePath(pgIn) + strPage;
		if (FValidString(strPage) && FValidString(strQSName) && FValidString(strQSValue) && pgIn != null)
		{
			if (strPage.IndexOf('?') != -1)
			{
				return text + "&" + SPHttpUtility.UrlKeyValueEncode(strQSName) + "=" + SPHttpUtility.UrlKeyValueEncode(strQSValue);
			}
			return text + "?" + SPHttpUtility.UrlKeyValueEncode(strQSName) + "=" + SPHttpUtility.UrlKeyValueEncode(strQSValue);
		}
		return text;
	}

	internal static string[] RgStrGetValues(string strIn, char[] rgchDelim)
	{
		if (!FValidString(strIn))
		{
			return null;
		}
		if (rgchDelim.GetLength(0) < 1)
		{
			return null;
		}
		return strIn.Split(rgchDelim);
	}

	internal static bool FIsValidPrincipal(SPPrincipal spprcpIn)
	{
		try
		{
			return spprcpIn != null && FValidString(spprcpIn.Name);
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal static bool FIsValidUser(SPUser spusrIn)
	{
		try
		{
			return spusrIn != null && FValidString(((SPPrincipal)spusrIn).LoginName);
		}
		catch (SPException)
		{
			return false;
		}
	}

	internal static bool FIsSameUser(SPUser spusr1, SPUser spusr2)
	{
		if (FIsValidUser(spusr1) && FIsValidUser(spusr2))
		{
			return string.Compare(((SPPrincipal)spusr1).LoginName, ((SPPrincipal)spusr2).LoginName, ignoreCase: true) == 0;
		}
		return false;
	}

	internal static string GetString(string value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		return value;
	}

	internal static SPUser GetCurrentUser(Page pgIn, SPWeb spweb)
	{
		SPUser currentUser = spweb.CurrentUser;
		if (currentUser != null && FValidString(((SPPrincipal)currentUser).LoginName))
		{
			return currentUser;
		}
		return null;
	}

	internal static void CleanListIDFromContext()
	{
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			current.Items["CatchAccessDeniedType"] = (object)(SPObjectType)0;
			current.Items["CatchAccessDeniedName"] = null;
		}
	}

	internal static void RedirectToDLQuasiErrorPage(HttpResponse resp, SPWeb web, string nextUrl, Exception e)
	{
		string serverRelativeUrl = web.ServerRelativeUrl;
		int num = serverRelativeUrl.Length;
		if (serverRelativeUrl.EndsWith("/"))
		{
			num--;
		}
		string text = nextUrl.Substring(num);
		SPUtility.TransferToSuccessPage(SPResource.GetString("GroupSucceededButDLFailed", new object[1] { e.Message }), text, (string)null, (string)null);
	}

	internal static bool IsGuid(string strGuid)
	{
		if (string.IsNullOrEmpty(strGuid.Trim()) || strGuid.Length > 40)
		{
			return false;
		}
		try
		{
			new Guid(strGuid);
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}
}
