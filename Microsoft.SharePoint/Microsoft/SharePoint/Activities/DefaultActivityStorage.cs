using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200021B RID: 539
	internal class DefaultActivityStorage : IActivityStorage
	{
		// Token: 0x06001CE0 RID: 7392 RVA: 0x001C68DC File Offset: 0x001C4ADC
		public ActivityCreationAttributes PersistActivity(SPFile spFile, SPActivityClient activityClient)
		{
			ActivityCreationAttributes activityCreationAttributes = new ActivityCreationAttributes();
			try
			{
				activityCreationAttributes.ActivityId = SPActivity.InsertActivity(spFile, activityClient);
			}
			catch (SPDuplicateActivityException ex)
			{
				ULS.SendTraceTag(22098200U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DefaultActivityStorage.PersistActivity: Duplicate activity is attempted to be inserted. Skipped insertion. Stack: {0}", new object[] { ex.StackTrace });
				activityCreationAttributes.CreationResult = ActivityCreationResult.Duplicate;
				return activityCreationAttributes;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(20547739U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DefaultActivityStorage.PersistActivity: Failed to persist activity. Exception {0}", new object[] { ex2 });
				throw ex2;
			}
			activityCreationAttributes.CreationResult = ActivityCreationResult.Created;
			return activityCreationAttributes;
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x001C6984 File Offset: 0x001C4B84
		public ActivityCreationAttributes PersistActivity(SPListItem spListItem, SPActivityClient activityClient)
		{
			ActivityCreationAttributes activityCreationAttributes = new ActivityCreationAttributes();
			try
			{
				activityCreationAttributes.ActivityId = SPActivity.InsertActivity(spListItem, activityClient);
			}
			catch (SPDuplicateActivityException ex)
			{
				ULS.SendTraceTag(22098201U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DefaultActivityStorage.PersistActivity: Duplicate activity is attempted to be inserted. Skipped insertion. Stack: {0}", new object[] { ex.StackTrace });
				activityCreationAttributes.CreationResult = ActivityCreationResult.Duplicate;
				return activityCreationAttributes;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(21079778U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DefaultActivityStorage.PersistActivity: Failed to persist activity. Exception {0}", new object[] { ex2 });
				throw ex2;
			}
			activityCreationAttributes.CreationResult = ActivityCreationResult.Created;
			return activityCreationAttributes;
		}

		// Token: 0x06001CE2 RID: 7394 RVA: 0x001C6A2C File Offset: 0x001C4C2C
		public ActivityCreationAttributes PersistActivities(SPFile spFile, List<ActivityForStore> activitiesForStore)
		{
			return null;
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x001C6A2F File Offset: 0x001C4C2F
		public ActivityCreationAttributes PersistActivities(SPListItem spListItem, List<ActivityForStore> activitiesForStore)
		{
			return null;
		}
	}
}
