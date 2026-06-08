using System;
using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BF7 RID: 7159
	internal class SPTrackedItemMessageHandler : TrackedItemMessageHandler
	{
		// Token: 0x06011CA6 RID: 72870 RVA: 0x006E18FC File Offset: 0x006DFAFC
		private SPTrackedItemMessageHandler()
		{
		}

		// Token: 0x06011CA7 RID: 72871 RVA: 0x006E1904 File Offset: 0x006DFB04
		protected override IRStorageManager GetStorageManager(SPWeb targetWeb)
		{
			return IRStorageManager.GetSPIRStorageManager(targetWeb);
		}

		// Token: 0x06011CA8 RID: 72872 RVA: 0x006E191C File Offset: 0x006DFB1C
		protected override string GetODBSiteUrl(string loginName)
		{
			SPSiteSubscriptionIdentifier siteSubscriptionId = SPServiceContext.Current.SiteSubscriptionId;
			string mySiteUrl = MySiteUtility.GetMySiteUrl(loginName);
			if (string.IsNullOrEmpty(mySiteUrl))
			{
				ULS.SendTraceTag(21071129U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find ODB site URL for user {0} in tenant {1}.", new object[] { loginName, siteSubscriptionId });
			}
			else
			{
				ULS.SendTraceTag(21071130U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Found the URL of the ODB site of user {0} in tenant {1}: {2}", new object[] { loginName, siteSubscriptionId, mySiteUrl });
			}
			return mySiteUrl;
		}

		// Token: 0x06011CA9 RID: 72873 RVA: 0x006E1996 File Offset: 0x006DFB96
		protected override string EnsureStorageSite(string userObjectValue, UserObjectTypeEnum userObjectType, out bool shouldRetryLater)
		{
			shouldRetryLater = false;
			return null;
		}

		// Token: 0x06011CAA RID: 72874 RVA: 0x006E199C File Offset: 0x006DFB9C
		protected override string GetODBSiteUrl(string userObjectValue, UserObjectTypeEnum userObjectType)
		{
			SPSiteSubscriptionIdentifier siteSubscriptionId = SPServiceContext.Current.SiteSubscriptionId;
			string mySiteUrl = MySiteUtility.GetMySiteUrl(userObjectValue, userObjectType);
			if (string.IsNullOrEmpty(mySiteUrl))
			{
				ULS.SendTraceTag(24175311U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find ODB site URL for user {0} in tenant {1}.", new object[] { userObjectValue, siteSubscriptionId });
			}
			else
			{
				ULS.SendTraceTag(24175312U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "Found the URL of the ODB site of user {0} in tenant {1}: {2}", new object[] { userObjectValue, siteSubscriptionId, mySiteUrl });
			}
			return mySiteUrl;
		}

		// Token: 0x06011CAB RID: 72875 RVA: 0x006E1A17 File Offset: 0x006DFC17
		protected override bool IsFlightEnabled(SPSite site)
		{
			return ItemReferenceUtil.IsItemReferenceStorageEnabledForODB(site);
		}

		// Token: 0x0400BA5B RID: 47707
		public static SPTrackedItemMessageHandler Instance = new SPTrackedItemMessageHandler();
	}
}
