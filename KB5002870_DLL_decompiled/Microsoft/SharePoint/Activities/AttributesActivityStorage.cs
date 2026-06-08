using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities;

internal class AttributesActivityStorage : IActivityStorage
{
	public ActivityCreationAttributes PersistActivity(SPFile spFile, SPActivityClient activityClient)
	{
		try
		{
			return SPActivity.InsertActivityReturnAttributes(spFile, activityClient);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23627669u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AttributesActivityStorage.PersistActivity: Failed to persist activity. Exception {0}", ex);
			throw;
		}
	}

	public ActivityCreationAttributes PersistActivity(SPListItem spListItem, SPActivityClient activityClient)
	{
		try
		{
			return SPActivity.InsertActivityReturnAttributes(spListItem, activityClient);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23627670u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AttributesActivityStorage.PersistActivity: Failed to persist activity. Exception {0}", ex);
			throw;
		}
	}

	public static ActivityCreationAttributes PersistActivityResource(ActivityResource resource, SPActivityClient activityClient)
	{
		if (!(resource is ActivityResourceListItem activityResourceListItem))
		{
			throw new InvalidOperationException("Attempt to store to database with non databse connected resource object");
		}
		try
		{
			SPActivityAccessor sPActivityAccessor = new SPActivityAccessor(activityResourceListItem.Item);
			return sPActivityAccessor.AddActivityReturnAttributes(activityClient);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23873301u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AttributesActivityStorage.PersistActivityResource: Failed to persist activity. Exception {0}", ex);
			throw;
		}
	}

	public ActivityCreationAttributes PersistActivities(SPFile spFile, List<ActivityForStore> activitiesForStore)
	{
		return null;
	}

	public ActivityCreationAttributes PersistActivities(SPListItem spListItem, List<ActivityForStore> activitiesForStore)
	{
		return null;
	}

	public static ActivityCreationAttributes PersistActivitiesResource(ActivityResource resource, List<ActivityForStore> activitiesForStore)
	{
		if (!(resource is ActivityResourceListItem activityResourceListItem))
		{
			throw new InvalidOperationException("Attempt to store to invalid resource object");
		}
		try
		{
			ClientActivityAccessor clientActivityAccessor = new ClientActivityAccessor(activityResourceListItem.Item);
			return clientActivityAccessor.AddActivityReturnAttributes(activitiesForStore);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35726997u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AttributesActivityStorage.PersistActivitiesResource: Failed to persist activities. Exception {0}", ex);
			throw;
		}
	}
}
