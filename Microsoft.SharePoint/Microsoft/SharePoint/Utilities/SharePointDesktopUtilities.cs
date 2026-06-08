using System;
using System.Web;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FFE RID: 8190
	public static class SharePointDesktopUtilities
	{
		// Token: 0x0601433C RID: 82748 RVA: 0x007D0948 File Offset: 0x007CEB48
		public static bool IsSharePointDesktop(HttpRequest request)
		{
			if (!SPKillSwitch.IsActivated(SharePointDesktopUtilities.SharePointDesktopKillSwitch, "4/22/2018", "SharePointDesktopKillSwitch"))
			{
				bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPDesktopInternalPreviewGlobal);
				string userAgent = request.UserAgent;
				return flag && userAgent.IndexOf("SharePointDesktop", StringComparison.Ordinal) != -1;
			}
			return false;
		}

		// Token: 0x0400D3C1 RID: 54209
		private static readonly Guid SharePointDesktopKillSwitch = new Guid("1cb27dd1-4dab-4e74-9a57-a0bae04b197a");
	}
}
