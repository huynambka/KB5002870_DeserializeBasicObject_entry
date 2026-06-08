using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Text;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.TrackedItem;

internal static class SPTrackedItemHelper
{
	public static List<Dictionary<string, object>> GetTrackedItems(int skip, int limit, string sortFieldName, bool isAscendingSort, bool allowExternal, bool allowInaccessible, string mySiteUrl = null)
	{
		IRStorageManager iRStorageManager = ((mySiteUrl != null) ? IRStorageManager.GetSPIRStorageManager(mySiteUrl) : IRStorageManager.GetSPIRStorageManager());
		Collection<IRReference> collection = iRStorageManager.ReferenceReadAllItems(skip, limit, sortFieldName, isAscendingSort, isHidden: false, allowExternal, allowInaccessible);
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		foreach (IRReference item in collection)
		{
			list.Add(item.GetAsDictionary(onlyChangedFields: false));
		}
		return list;
	}

	public static bool CreateIRReferencesFromMigrationItems(List<Dictionary<string, object>> migrationItems, string mySiteUrl)
	{
		IRStorageManager sPIRStorageManager = IRStorageManager.GetSPIRStorageManager(mySiteUrl);
		int num = 0;
		foreach (Dictionary<string, object> migrationItem in migrationItems)
		{
			try
			{
				IRReference iRReference = new IRReference();
				iRReference.InitFromDictionary(migrationItem);
				sPIRStorageManager.ReferenceUpsert(iRReference);
				num++;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(33646093u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPTrackedItemHelper.CreateIRReferencesFromMigrationItems - Failed to create ItemReference object from migration item: {0}", ex);
			}
		}
		ULS.SendTraceTag(33646094u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPTrackedItemHelper.CreateIRReferencesFromMigrationItems - Available migrationItems={0}, Upserted migrationItems={1}", migrationItems.Count, num);
		return true;
	}

	public static void SendSharedWithInformation(SharedWithContext sharedWithContext)
	{
		SendSharedWithInformation(sharedWithContext, null);
	}

	internal static void SendSharedWithInformation(SharedWithContext sharedWithContext, IRReference iRReferece = null)
	{
		IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_TrackedItemHelper, SPOperationId.ItemReference_TrackedItemHelper_SendSharedWithInformation_SharedWithContext);
		try
		{
			SendSharedWithInformationInternal(sharedWithContext, iRReferece);
			((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23633921u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPTrackedItemHelper::SendSharedWithInformation: exception while sending messages of sharing item. Exception {0}", ex);
			((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
			throw;
		}
		finally
		{
			SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SendSharedWithInformation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPTrackedItemHelper.cs", 125);
		}
	}

	private static void SendSharedWithInformationInternal(SharedWithContext sharedWithContext, IRReference iRReference)
	{
		if (sharedWithContext == null)
		{
			throw new ArgumentException("sharedWithContext");
		}
		if (IRReferenceProvider.ValidateSharedWithContext(sharedWithContext))
		{
			IRReference iRReference2 = null;
			iRReference2 = (SPKillSwitch.IsActivated(new Guid("{2916396B-F37D-40C5-8DBD-CAA1EF05BC27}"), "02/12/2018", "SendSharedWithInformationInternal with a reference item.") ? IRReferenceProvider.GetIRReference(sharedWithContext) : ((iRReference != null) ? IRReferenceProvider.GetIRReferenceForSharingEventWithIR(sharedWithContext, iRReference) : IRReferenceProvider.GetIRReference(sharedWithContext)));
			ULS.SendTraceTag(23130785u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Before sending message for [{0}] SharedToUserObjectsAsLogin and {1} SharedToUserObjectsAsEmail.", sharedWithContext.SharedToUserObjectsAsLogin.Count, sharedWithContext.SharedToUserObjectsAsEmail.Count);
			SPTrackedItemMessengerNew sPTrackedItemMessengerNew = new SPTrackedItemMessengerNew();
			Guid[] trackedItemMessageIds = sPTrackedItemMessengerNew.TrySendSharedWithInformation(sharedWithContext.SharedToUserObjectsAsLogin, iRReference2, UserObjectTypeEnum.LoginName);
			Guid[] trackedItemMessageIds2 = sPTrackedItemMessengerNew.TrySendSharedWithInformation(sharedWithContext.SharedToUserObjectsAsEmail, iRReference2, UserObjectTypeEnum.Email);
			ULS.SendTraceTag(23130786u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Enqueued messages of sharing item with UniqueId [{0}] to [{1}] principals. The message Ids are [{2}]", iRReference2.RemoteItemItemUniqueId, sharedWithContext.SharedToPrincipalsCount, ComposeMessageIds(trackedItemMessageIds).ToString() + ";" + ComposeMessageIds(trackedItemMessageIds2).ToString());
		}
	}

	internal static void SendSharedWithInformation(SharedWithContext[] sharedWithContextArray)
	{
		IncomingRequestQosEvent itemReferenceQosEvent = ItemReferenceUtil.GetItemReferenceQosEvent(SPServiceContext.Current, SPFeatureId.ItemReference_TrackedItemHelper, SPOperationId.ItemReference_TrackedItemHelper_SendSharedWithInformation_SharedWithContextArray);
		try
		{
			SendSharedWithInformationInternal(sharedWithContextArray);
			((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)0, MethodBase.GetCurrentMethod().Name + " is successful", 0, (string)null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36315541u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPTrackedItemHelper::SendSharedWithInformation: exception while sending messages for sharedWithContextArray. Exception {0}", ex);
			((QosEventBase)itemReferenceQosEvent).SetResult((QosErrorType)2, ex.ToString(), 0, (string)null);
			throw;
		}
		finally
		{
			SPLogger.LogEvent(itemReferenceQosEvent, SPLogLevel.Information, "SendSharedWithInformation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\ItemReference\\SPTrackedItemHelper.cs", 209);
		}
	}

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
				string paramName = $"sharedWithContextArray[{i}] is null";
				throw new ArgumentNullException(paramName);
			}
			if (sharedWithContextArray[i].SourceItem == null)
			{
				string paramName2 = $"SourceItem of sharedWithContextArray[{i}] is null";
				throw new ArgumentNullException(paramName2);
			}
			if (sharedWithContextArray[i].SharedWithEntryPointType != SharedWithEntryPointType.ContentMigration)
			{
				string message = $"SharedWithEntryPointType of sharedWithContextArray[{i}] is not ContentMigration";
				throw new ArgumentException(message);
			}
			if (!sharedWithContextArray[i].SharingInitiatedDateTime.HasValue)
			{
				string message2 = $"SharingInitiatedDateTime of sharedWithContextArray[{i}] is null";
				throw new ArgumentException(message2);
			}
			if (i != 0 && !CheckIfSameItem(sharedWithContextArray[i - 1].SourceItem, sharedWithContextArray[i].SourceItem))
			{
				string message3 = $"sharedWithContextArray[{i}] and the previous one are not for the same source Item.";
				throw new ArgumentException(message3);
			}
		}
		IRReference iRReference = null;
		SharedWithContext sharedWithContext = null;
		for (int j = 0; j < sharedWithContextArray.Length; j++)
		{
			sharedWithContext = sharedWithContextArray[j];
			iRReference = ((j != 0) ? IRReferenceProvider.GetIRReferenceForSharingEventWithIR(sharedWithContextArray[j], iRReference) : IRReferenceProvider.GetIRReference(sharedWithContextArray[j]));
			SendSharedWithInformation(sharedWithContext, iRReference);
		}
	}

	private static bool CheckIfSameItem(SPListItem firstItem, SPListItem secondItem)
	{
		return firstItem != null && secondItem != null && (firstItem == secondItem || (firstItem.Web.Site.SiteId == secondItem.Web.Site.SiteId && firstItem.Web.ID == secondItem.Web.ID && firstItem.ParentList.ID == secondItem.ParentList.ID && firstItem.ID == secondItem.ID));
	}

	private static StringBuilder ComposeMessageIds(Guid[] trackedItemMessageIds)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (trackedItemMessageIds != null && trackedItemMessageIds.Length != 0)
		{
			for (int i = 0; i < trackedItemMessageIds.Length; i++)
			{
				Guid guid = trackedItemMessageIds[i];
				stringBuilder.Append(guid.ToString() + ",");
			}
			stringBuilder.Length--;
		}
		return stringBuilder;
	}

	public static void EnsureSyncJobWorkItemForCurrentUser()
	{
		SPUserTrackedItemSyncJobScheduler.EnsureSyncJobWorkItemForCurrentUser();
	}
}
