using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class SPAnalyticsPrivacySettingsHelper
{
	internal static string DisplayNamesOfFileViewersPropertyName = "DisplayNamesOfFileViewers";

	internal static bool DisplayNamesOfFileViewersDefault = true;

	private SPSiteSubscription m_siteSubscription;

	internal bool DisplayNamesOfFileViewers
	{
		get
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(m_siteSubscription);
			return settings.TryGetPropertyWithDefault(DisplayNamesOfFileViewersPropertyName, DisplayNamesOfFileViewersDefault);
		}
	}

	public SPAnalyticsPrivacySettingsHelper(SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			ULS.SendTraceTag(23633939u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPAnalyticsPrivacySettingsHelper: siteSubscription is null.");
			throw new ArgumentNullException("siteSubscription");
		}
		m_siteSubscription = siteSubscription;
	}
}
