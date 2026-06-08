using System.Text.RegularExpressions;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Administration;

internal static class XamHeartbeatUserHelper
{
	private static Regex heartBeatUserRegex = new Regex(".*(?:admin@a830edad9050849xamhb)[A-Za-z0-9]{7}\\.(onmicrosoft|ccsctp)\\.(com|net)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	internal static bool IsCurrentUserXamHeartbeatUser()
	{
		string username = string.Empty;
		if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
		{
			username = ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName;
		}
		return IsXamHeartbeatUser(username);
	}

	internal static bool IsXamHeartbeatUser(string username)
	{
		if (string.IsNullOrEmpty(username))
		{
			return false;
		}
		return heartBeatUserRegex.IsMatch(username);
	}
}
