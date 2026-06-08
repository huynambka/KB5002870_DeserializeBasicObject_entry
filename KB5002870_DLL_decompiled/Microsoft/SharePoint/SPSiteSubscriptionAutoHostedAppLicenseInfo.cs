using System;

namespace Microsoft.SharePoint;

internal sealed class SPSiteSubscriptionAutoHostedAppLicenseInfo
{
	public Guid SiteSubscriptionId { get; set; }

	public double AppHostingLicenseQuota { get; set; }

	public double AutohostedAppInstanceCountQuota { get; set; }

	public int CurrentAutohostedAppInstanceCount { get; set; }

	internal SPSiteSubscriptionAutoHostedAppLicenseInfo(Guid siteSubscriptionId, double apphostingLicenseQuota, double autohostedAppInstanceCountQuota, int currentAutohostedAppInstanceCount)
	{
		SiteSubscriptionId = siteSubscriptionId;
		AppHostingLicenseQuota = apphostingLicenseQuota;
		AutohostedAppInstanceCountQuota = autohostedAppInstanceCountQuota;
		CurrentAutohostedAppInstanceCount = ((currentAutohostedAppInstanceCount >= 0) ? currentAutohostedAppInstanceCount : 0);
	}
}
