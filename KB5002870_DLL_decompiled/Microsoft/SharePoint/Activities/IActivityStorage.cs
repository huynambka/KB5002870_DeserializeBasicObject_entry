using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities;

internal interface IActivityStorage
{
	ActivityCreationAttributes PersistActivity(SPFile spFile, SPActivityClient clientActivity);

	ActivityCreationAttributes PersistActivity(SPListItem spItem, SPActivityClient clientActivity);

	ActivityCreationAttributes PersistActivities(SPFile spFile, List<ActivityForStore> activitiesForStore);

	ActivityCreationAttributes PersistActivities(SPListItem spItem, List<ActivityForStore> activitiesForStore);
}
