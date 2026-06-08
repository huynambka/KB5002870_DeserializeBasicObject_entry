using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities;

internal class DefaultActivityStorage : IActivityStorage
{
	public ActivityCreationAttributes PersistActivity(SPFile spFile, SPActivityClient activityClient)
	{
		ActivityCreationAttributes activityCreationAttributes = new ActivityCreationAttributes();
		try
		{
			activityCreationAttributes.ActivityId = SPActivity.InsertActivity(spFile, activityClient);
		}
		catch (SPDuplicateActivityException ex)
		{
			ULS.SendTraceTag(22098200u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DefaultActivityStorage.PersistActivity: Duplicate activity is attempted to be inserted. Skipped insertion. Stack: {0}", ex.StackTrace);
			activityCreationAttributes.CreationResult = ActivityCreationResult.Duplicate;
			return activityCreationAttributes;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(20547739u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DefaultActivityStorage.PersistActivity: Failed to persist activity. Exception {0}", ex2);
			throw ex2;
		}
		activityCreationAttributes.CreationResult = ActivityCreationResult.Created;
		return activityCreationAttributes;
	}

	public ActivityCreationAttributes PersistActivity(SPListItem spListItem, SPActivityClient activityClient)
	{
		ActivityCreationAttributes activityCreationAttributes = new ActivityCreationAttributes();
		try
		{
			activityCreationAttributes.ActivityId = SPActivity.InsertActivity(spListItem, activityClient);
		}
		catch (SPDuplicateActivityException ex)
		{
			ULS.SendTraceTag(22098201u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DefaultActivityStorage.PersistActivity: Duplicate activity is attempted to be inserted. Skipped insertion. Stack: {0}", ex.StackTrace);
			activityCreationAttributes.CreationResult = ActivityCreationResult.Duplicate;
			return activityCreationAttributes;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(21079778u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DefaultActivityStorage.PersistActivity: Failed to persist activity. Exception {0}", ex2);
			throw ex2;
		}
		activityCreationAttributes.CreationResult = ActivityCreationResult.Created;
		return activityCreationAttributes;
	}

	public ActivityCreationAttributes PersistActivities(SPFile spFile, List<ActivityForStore> activitiesForStore)
	{
		return null;
	}

	public ActivityCreationAttributes PersistActivities(SPListItem spListItem, List<ActivityForStore> activitiesForStore)
	{
		return null;
	}
}
