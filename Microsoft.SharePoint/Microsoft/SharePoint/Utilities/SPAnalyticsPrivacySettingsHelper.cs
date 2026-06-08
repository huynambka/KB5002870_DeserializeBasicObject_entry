using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002006 RID: 8198
	internal class SPAnalyticsPrivacySettingsHelper
	{
		// Token: 0x17006143 RID: 24899
		// (get) Token: 0x06014386 RID: 82822 RVA: 0x007D1D4C File Offset: 0x007CFF4C
		internal bool DisplayNamesOfFileViewers
		{
			get
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(this.m_siteSubscription);
				return settings.TryGetPropertyWithDefault(SPAnalyticsPrivacySettingsHelper.DisplayNamesOfFileViewersPropertyName, SPAnalyticsPrivacySettingsHelper.DisplayNamesOfFileViewersDefault);
			}
		}

		// Token: 0x06014387 RID: 82823 RVA: 0x007D1D75 File Offset: 0x007CFF75
		public SPAnalyticsPrivacySettingsHelper(SPSiteSubscription siteSubscription)
		{
			if (siteSubscription == null)
			{
				ULS.SendTraceTag(23633939U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPAnalyticsPrivacySettingsHelper: siteSubscription is null.");
				throw new ArgumentNullException("siteSubscription");
			}
			this.m_siteSubscription = siteSubscription;
		}

		// Token: 0x0400D3D8 RID: 54232
		internal static string DisplayNamesOfFileViewersPropertyName = "DisplayNamesOfFileViewers";

		// Token: 0x0400D3D9 RID: 54233
		internal static bool DisplayNamesOfFileViewersDefault = true;

		// Token: 0x0400D3DA RID: 54234
		private SPSiteSubscription m_siteSubscription;
	}
}
