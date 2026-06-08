using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.Util;

public static class RoamingUtils
{
	public static bool AreRoamingAppsEnabled(HttpRequest request, BaseDocument baseDoc)
	{
		return false;
	}
}
