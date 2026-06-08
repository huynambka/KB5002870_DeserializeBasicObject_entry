using System;
using System.Web;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities;

public static class SharePointDesktopUtilities
{
	private static readonly Guid SharePointDesktopKillSwitch = new Guid("1cb27dd1-4dab-4e74-9a57-a0bae04b197a");

	public static bool IsSharePointDesktop(HttpRequest request)
	{
		if (!SPKillSwitch.IsActivated(SharePointDesktopKillSwitch, "4/22/2018", "SharePointDesktopKillSwitch"))
		{
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPDesktopInternalPreviewGlobal);
			string userAgent = request.UserAgent;
			if (flag)
			{
				return userAgent.IndexOf("SharePointDesktop", StringComparison.Ordinal) != -1;
			}
			return false;
		}
		return false;
	}
}
