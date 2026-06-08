using System;

namespace Microsoft.SharePoint.TrackedItem
{
	// Token: 0x02001BE1 RID: 7137
	internal interface ITrackedItemStorageProvider
	{
		// Token: 0x06011B6D RID: 72557
		string GetStorageSiteUrl();

		// Token: 0x06011B6E RID: 72558
		string EnsureStorageForUser(string login, SPServiceContext serviceContext, out TrackedItemStorageProvisionStatus provisionStatus);

		// Token: 0x06011B6F RID: 72559
		string EnsureStorageForUserWithEmail(string email, SPServiceContext serviceContext, out TrackedItemStorageProvisionStatus provisionStatus);
	}
}
