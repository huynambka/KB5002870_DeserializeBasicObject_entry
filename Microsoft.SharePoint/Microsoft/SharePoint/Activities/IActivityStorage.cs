using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200021A RID: 538
	internal interface IActivityStorage
	{
		// Token: 0x06001CDC RID: 7388
		ActivityCreationAttributes PersistActivity(SPFile spFile, SPActivityClient clientActivity);

		// Token: 0x06001CDD RID: 7389
		ActivityCreationAttributes PersistActivity(SPListItem spItem, SPActivityClient clientActivity);

		// Token: 0x06001CDE RID: 7390
		ActivityCreationAttributes PersistActivities(SPFile spFile, List<ActivityForStore> activitiesForStore);

		// Token: 0x06001CDF RID: 7391
		ActivityCreationAttributes PersistActivities(SPListItem spItem, List<ActivityForStore> activitiesForStore);
	}
}
