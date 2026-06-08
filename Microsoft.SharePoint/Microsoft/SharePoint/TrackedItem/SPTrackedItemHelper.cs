using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Text;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.TrackedItem
{
	// Token: 0x02001BF0 RID: 7152
	internal static class SPTrackedItemHelper
	{
		// Token: 0x06011C4E RID: 72782 RVA: 0x006E073C File Offset: 0x006DE93C
		public static List<Dictionary<string, object>> GetTrackedItems(int skip, int limit, string sortFieldName, bool isAscendingSort, bool allowExternal, bool allowInaccessible, string mySiteUrl = null)
		{
			IRStorageManager irstorageManager = ((mySiteUrl != null) ? IRStorageManager.GetSPIRStorageManager(mySiteUrl) : IRStorageManager.GetSPIRStorageManager());
			Collection<IRReference> collection = irstorageManager.ReferenceReadAllItems(skip, limit, sortFieldName, isAscendingSort, false, allowExternal, allowInaccessible);
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			foreach (IRReference irreference in collection)
			{
				list.Add(irreference.GetAsDictionary(false));
			}
			return list;
		}

		// Token: 0x06011C4F RID: 72783 RVA: 0x006E07BC File Offset: 0x006DE9BC
		public static bool CreateIRReferencesFromMigrationItems(List<Dictionary<string, object>> migrationItems, string mySiteUrl)
		{
			IRStorageManager spirstorageManager = IRStorageManager.GetSPIRStorageManager(mySiteUrl);
			int num = 0;
			foreach (Dictionary<string, object> dictionary in migrationItems)
			{
				try
				{
					IRReference irreference = new IRReference();
					irreference.InitFromDictionary(dictionary);
					spirstorageManager.ReferenceUpsert(irreference);
					num++;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(33646093U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPTrackedItemHelper.CreateIRReferencesFromMigrationItems - Failed to create ItemReference object from migration item: {0}", new object[] { ex });
				}
			}
			ULS.SendTraceTag(33646094U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPTrackedItemHelper.CreateIRReferencesFromMigrationItems - Available migrationItems={0}, Upserted migrationItems={1}", new object[] { migrationItems.Count, num });
			return true;
		}

		// Token: 0x06011C50 RID: 72784 RVA: 0x006E089C File Offset: 0x006DEA9C
		public static void SendSharedWithInformation(SharedWithContext sharedWithContext)
		{
			SPTrackedItemHelper.SendSharedWithInformation(sharedWithContext, null);
		}

		// Token: 0x06011C51 RID: 72785 RVA: 0x006E08A8 File Offset: 0x006DEAA8
		internal static void SendSharedWithInformation(SharedWithContext sharedWithContext, IRReference iRReferece = null)
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_TrackedItemHelper, SPOperationId.ItemReference_TrackedItemHelper_SendSharedWithInformation_SharedWithContext);
			try
			{
				SPTrackedItemHelper.SendSharedWithInformationInternal(sharedWithContext, iRReferece);
				itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23633921U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPTrackedItemHelper::SendSharedWithInformation: exception while sending messages of sharing item. Exception {0}", new object[] { ex });
				itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SendSharedWithInformation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPTrackedItemHelper.cs", 125);
			}
		}

		// Token: 0x06011C52 RID: 72786 RVA: 0x006E0954 File Offset: 0x006DEB54
		private static void SendSharedWithInformationInternal(SharedWithContext sharedWithContext, IRReference iRReference)
		{
			if (sharedWithContext == null)
			{
				throw new ArgumentException("sharedWithContext");
			}
			if (!IRReferenceProvider.ValidateSharedWithContext(sharedWithContext))
			{
				return;
			}
			IRReference irreference;
			if (!SPKillSwitch.IsActivated(new Guid("{2916396B-F37D-40C5-8DBD-CAA1EF05BC27}"), "02/12/2018", "SendSharedWithInformationInternal with a reference item."))
			{
				if (iRReference == null)
				{
					irreference = IRReferenceProvider.GetIRReference(sharedWithContext);
				}
				else
				{
					irreference = IRReferenceProvider.GetIRReferenceForSharingEventWithIR(sharedWithContext, iRReference);
				}
			}
			else
			{
				irreference = IRReferenceProvider.GetIRReference(sharedWithContext);
			}
			ULS.SendTraceTag(23130785U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Before sending message for [{0}] SharedToUserObjectsAsLogin and {1} SharedToUserObjectsAsEmail.", new object[]
			{
				sharedWithContext.SharedToUserObjectsAsLogin.Count,
				sharedWithContext.SharedToUserObjectsAsEmail.Count
			});
			SPTrackedItemMessengerNew sptrackedItemMessengerNew = new SPTrackedItemMessengerNew();
			Guid[] array = sptrackedItemMessengerNew.TrySendSharedWithInformation(sharedWithContext.SharedToUserObjectsAsLogin, irreference, UserObjectTypeEnum.LoginName);
			Guid[] array2 = sptrackedItemMessengerNew.TrySendSharedWithInformation(sharedWithContext.SharedToUserObjectsAsEmail, irreference, UserObjectTypeEnum.Email);
			ULS.SendTraceTag(23130786U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Enqueued messages of sharing item with UniqueId [{0}] to [{1}] principals. The message Ids are [{2}]", new object[]
			{
				irreference.RemoteItemItemUniqueId,
				sharedWithContext.SharedToPrincipalsCount,
				SPTrackedItemHelper.ComposeMessageIds(array).ToString() + ";" + SPTrackedItemHelper.ComposeMessageIds(array2).ToString()
			});
		}

		// Token: 0x06011C53 RID: 72787 RVA: 0x006E0A80 File Offset: 0x006DEC80
		internal static void SendSharedWithInformation(SharedWithContext[] sharedWithContextArray)
		{
			IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_TrackedItemHelper, SPOperationId.ItemReference_TrackedItemHelper_SendSharedWithInformation_SharedWithContextArray);
			try
			{
				SPTrackedItemHelper.SendSharedWithInformationInternal(sharedWithContextArray);
				itemReferenceQosEvent.SetResult(QosErrorType.Success, MethodBase.GetCurrentMethod().Name + " is successful", 0, null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36315541U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPTrackedItemHelper::SendSharedWithInformation: exception while sending messages for sharedWithContextArray. Exception {0}", new object[] { ex });
				itemReferenceQosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.ToString(), 0, null);
				throw;
			}
			finally
			{
				SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SendSharedWithInformation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPTrackedItemHelper.cs", 209);
			}
		}

		// Token: 0x06011C54 RID: 72788 RVA: 0x006E0B30 File Offset: 0x006DED30
		private static void SendSharedWithInformationInternal(SharedWithContext[] sharedWithContextArray)
		{
			if (sharedWithContextArray == null)
			{
				throw new ArgumentNullException("sharedWithContextArray");
			}
			if (sharedWithContextArray.Length == 0)
			{
				throw new ArgumentException("The length of sharedWithContextArray can not be 0");
			}
			for (int i = 0; i < sharedWithContextArray.Length; i++)
			{
				if (sharedWithContextArray[i] == null)
				{
					string text = string.Format("sharedWithContextArray[{0}] is null", i);
					throw new ArgumentNullException(text);
				}
				if (sharedWithContextArray[i].SourceItem == null)
				{
					string text2 = string.Format("SourceItem of sharedWithContextArray[{0}] is null", i);
					throw new ArgumentNullException(text2);
				}
				if (sharedWithContextArray[i].SharedWithEntryPointType != SharedWithEntryPointType.ContentMigration)
				{
					string text3 = string.Format("SharedWithEntryPointType of sharedWithContextArray[{0}] is not ContentMigration", i);
					throw new ArgumentException(text3);
				}
				if (sharedWithContextArray[i].SharingInitiatedDateTime == null)
				{
					string text4 = string.Format("SharingInitiatedDateTime of sharedWithContextArray[{0}] is null", i);
					throw new ArgumentException(text4);
				}
				if (i != 0 && !SPTrackedItemHelper.CheckIfSameItem(sharedWithContextArray[i - 1].SourceItem, sharedWithContextArray[i].SourceItem))
				{
					string text5 = string.Format("sharedWithContextArray[{0}] and the previous one are not for the same source Item.", i);
					throw new ArgumentException(text5);
				}
			}
			IRReference irreference = null;
			for (int j = 0; j < sharedWithContextArray.Length; j++)
			{
				SharedWithContext sharedWithContext = sharedWithContextArray[j];
				if (j == 0)
				{
					irreference = IRReferenceProvider.GetIRReference(sharedWithContextArray[j]);
				}
				else
				{
					irreference = IRReferenceProvider.GetIRReferenceForSharingEventWithIR(sharedWithContextArray[j], irreference);
				}
				SPTrackedItemHelper.SendSharedWithInformation(sharedWithContext, irreference);
			}
		}

		// Token: 0x06011C55 RID: 72789 RVA: 0x006E0C7C File Offset: 0x006DEE7C
		private static bool CheckIfSameItem(SPListItem firstItem, SPListItem secondItem)
		{
			return firstItem != null && secondItem != null && (firstItem == secondItem || (firstItem.Web.Site.SiteId == secondItem.Web.Site.SiteId && firstItem.Web.ID == secondItem.Web.ID && firstItem.ParentList.ID == secondItem.ParentList.ID && firstItem.ID == secondItem.ID));
		}

		// Token: 0x06011C56 RID: 72790 RVA: 0x006E0D10 File Offset: 0x006DEF10
		private static StringBuilder ComposeMessageIds(Guid[] trackedItemMessageIds)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (trackedItemMessageIds != null && trackedItemMessageIds.Length != 0)
			{
				foreach (Guid guid in trackedItemMessageIds)
				{
					stringBuilder.Append(guid.ToString() + ",");
				}
				stringBuilder.Length--;
			}
			return stringBuilder;
		}

		// Token: 0x06011C57 RID: 72791 RVA: 0x006E0D75 File Offset: 0x006DEF75
		public static void EnsureSyncJobWorkItemForCurrentUser()
		{
			SPUserTrackedItemSyncJobScheduler.EnsureSyncJobWorkItemForCurrentUser();
		}
	}
}
