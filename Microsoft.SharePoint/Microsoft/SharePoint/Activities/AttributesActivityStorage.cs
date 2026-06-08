using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200021C RID: 540
	internal class AttributesActivityStorage : IActivityStorage
	{
		// Token: 0x06001CE5 RID: 7397 RVA: 0x001C6A3C File Offset: 0x001C4C3C
		public ActivityCreationAttributes PersistActivity(SPFile spFile, SPActivityClient activityClient)
		{
			ActivityCreationAttributes activityCreationAttributes;
			try
			{
				activityCreationAttributes = SPActivity.InsertActivityReturnAttributes(spFile, activityClient);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23627669U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AttributesActivityStorage.PersistActivity: Failed to persist activity. Exception {0}", new object[] { ex });
				throw;
			}
			return activityCreationAttributes;
		}

		// Token: 0x06001CE6 RID: 7398 RVA: 0x001C6A8C File Offset: 0x001C4C8C
		public ActivityCreationAttributes PersistActivity(SPListItem spListItem, SPActivityClient activityClient)
		{
			ActivityCreationAttributes activityCreationAttributes;
			try
			{
				activityCreationAttributes = SPActivity.InsertActivityReturnAttributes(spListItem, activityClient);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23627670U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AttributesActivityStorage.PersistActivity: Failed to persist activity. Exception {0}", new object[] { ex });
				throw;
			}
			return activityCreationAttributes;
		}

		// Token: 0x06001CE7 RID: 7399 RVA: 0x001C6ADC File Offset: 0x001C4CDC
		public static ActivityCreationAttributes PersistActivityResource(ActivityResource resource, SPActivityClient activityClient)
		{
			ActivityResourceListItem activityResourceListItem = resource as ActivityResourceListItem;
			if (activityResourceListItem == null)
			{
				throw new InvalidOperationException("Attempt to store to database with non databse connected resource object");
			}
			ActivityCreationAttributes activityCreationAttributes;
			try
			{
				SPActivityAccessor spactivityAccessor = new SPActivityAccessor(activityResourceListItem.Item);
				activityCreationAttributes = spactivityAccessor.AddActivityReturnAttributes(activityClient);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23873301U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AttributesActivityStorage.PersistActivityResource: Failed to persist activity. Exception {0}", new object[] { ex });
				throw;
			}
			return activityCreationAttributes;
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x001C6B50 File Offset: 0x001C4D50
		public ActivityCreationAttributes PersistActivities(SPFile spFile, List<ActivityForStore> activitiesForStore)
		{
			return null;
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x001C6B53 File Offset: 0x001C4D53
		public ActivityCreationAttributes PersistActivities(SPListItem spListItem, List<ActivityForStore> activitiesForStore)
		{
			return null;
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x001C6B58 File Offset: 0x001C4D58
		public static ActivityCreationAttributes PersistActivitiesResource(ActivityResource resource, List<ActivityForStore> activitiesForStore)
		{
			ActivityResourceListItem activityResourceListItem = resource as ActivityResourceListItem;
			if (activityResourceListItem == null)
			{
				throw new InvalidOperationException("Attempt to store to invalid resource object");
			}
			ActivityCreationAttributes activityCreationAttributes;
			try
			{
				ClientActivityAccessor clientActivityAccessor = new ClientActivityAccessor(activityResourceListItem.Item);
				activityCreationAttributes = clientActivityAccessor.AddActivityReturnAttributes(activitiesForStore);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35726997U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "AttributesActivityStorage.PersistActivitiesResource: Failed to persist activities. Exception {0}", new object[] { ex });
				throw;
			}
			return activityCreationAttributes;
		}
	}
}
