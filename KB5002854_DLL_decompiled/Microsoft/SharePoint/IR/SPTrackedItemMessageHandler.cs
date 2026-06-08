using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR;

internal class SPTrackedItemMessageHandler : TrackedItemMessageHandler
{
	public static SPTrackedItemMessageHandler Instance = new SPTrackedItemMessageHandler();

	private SPTrackedItemMessageHandler()
	{
	}

	protected override IRStorageManager GetStorageManager(SPWeb targetWeb)
	{
		return IRStorageManager.GetSPIRStorageManager(targetWeb);
	}

	protected override string GetODBSiteUrl(string loginName)
	{
		SPSiteSubscriptionIdentifier siteSubscriptionId = SPServiceContext.Current.SiteSubscriptionId;
		string mySiteUrl = MySiteUtility.GetMySiteUrl(loginName);
		if (string.IsNullOrEmpty(mySiteUrl))
		{
			ULS.SendTraceTag(21071129u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find ODB site URL for user {0} in tenant {1}.", loginName, siteSubscriptionId);
		}
		else
		{
			ULS.SendTraceTag(21071130u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Found the URL of the ODB site of user {0} in tenant {1}: {2}", loginName, siteSubscriptionId, mySiteUrl);
		}
		return mySiteUrl;
	}

	protected override string EnsureStorageSite(string userObjectValue, UserObjectTypeEnum userObjectType, out bool shouldRetryLater)
	{
		shouldRetryLater = false;
		return null;
	}

	protected override string GetODBSiteUrl(string userObjectValue, UserObjectTypeEnum userObjectType)
	{
		SPSiteSubscriptionIdentifier siteSubscriptionId = SPServiceContext.Current.SiteSubscriptionId;
		string mySiteUrl = MySiteUtility.GetMySiteUrl(userObjectValue, userObjectType);
		if (string.IsNullOrEmpty(mySiteUrl))
		{
			ULS.SendTraceTag(24175311u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find ODB site URL for user {0} in tenant {1}.", userObjectValue, siteSubscriptionId);
		}
		else
		{
			ULS.SendTraceTag(24175312u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Found the URL of the ODB site of user {0} in tenant {1}: {2}", userObjectValue, siteSubscriptionId, mySiteUrl);
		}
		return mySiteUrl;
	}

	protected override bool IsFlightEnabled(SPSite site)
	{
		return ItemReferenceUtil.IsItemReferenceStorageEnabledForODB(site);
	}
}
