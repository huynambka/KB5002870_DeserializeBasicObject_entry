using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class SPDocumentLibraryRestoreUtility
{
	private class DeletedItem
	{
		private const int Folder = 5;

		private const int File = 1;

		public Guid DeleteTranscationId { get; private set; }

		public int Type { get; private set; }

		public DeletedItem(Guid dti, int type)
		{
			DeleteTranscationId = dti;
			Type = type;
		}

		public SPDocumentLibraryRestoreItemType GetItemType()
		{
			if (Type == 5)
			{
				return SPDocumentLibraryRestoreItemType.Folder;
			}
			if (Type == 1)
			{
				return SPDocumentLibraryRestoreItemType.File;
			}
			ULS.SendTraceTag(24420758u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ERROR: Unsupported deleted item type (DTI: {0}, Type: {1}", DeleteTranscationId, Type);
			return SPDocumentLibraryRestoreItemType.None;
		}
	}

	private class SPParsedChangeCollection
	{
		private const int MaxItemsPerBatch = 1000;

		private const int MaxBatchSize = 5;

		public bool IsCapacityExceeded { get; private set; }

		public List<SPChangeItem> RetrievedSPchanges { get; private set; }

		public HashSet<int> AddedItemIds { get; private set; }

		public Dictionary<int, long> UpdatedItemIdWithMaxChangeNumber { get; private set; }

		private SPParsedChangeCollection(List<SPChangeItem> retrievedSPchanges, HashSet<int> addedItemIds, Dictionary<int, long> updatedItemIdWithMaxChangeNumber, bool isCapacityExceeded)
		{
			RetrievedSPchanges = retrievedSPchanges;
			AddedItemIds = addedItemIds;
			UpdatedItemIdWithMaxChangeNumber = updatedItemIdWithMaxChangeNumber;
			IsCapacityExceeded = isCapacityExceeded;
		}

		public static SPParsedChangeCollection GetParsedChangeCollection(SPList docLib, SPChangeToken startToken, SPChangeToken endToken)
		{
			List<SPChangeItem> list = new List<SPChangeItem>();
			bool isCapacityExceeded = false;
			SPChangeQuery sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: false, AllChangeTypes: false);
			sPChangeQuery.Item = true;
			sPChangeQuery.Add = true;
			sPChangeQuery.Delete = true;
			sPChangeQuery.Rename = true;
			sPChangeQuery.Update = true;
			sPChangeQuery.ChangeTokenEnd = endToken;
			sPChangeQuery.IgnoreStartTokenNotFoundError = true;
			sPChangeQuery.LatestFirst = true;
			SPChangeQuery sPChangeQuery2 = sPChangeQuery;
			SPChangeToken changeTokenStart = startToken;
			for (int i = 0; i < 5; i++)
			{
				sPChangeQuery2.ChangeTokenStart = changeTokenStart;
				if (i == 4)
				{
					sPChangeQuery2.FetchLimit = 1001L;
				}
				else
				{
					sPChangeQuery2.FetchLimit = 1000L;
				}
				SPChangeCollection changes = docLib.GetChanges(sPChangeQuery2);
				CopySPchangeCollection(list, changes);
				changeTokenStart = changes.LastChangeToken;
				if (changes.Count > 1000)
				{
					isCapacityExceeded = true;
				}
				else if (changes.Count < 1000)
				{
					break;
				}
			}
			HashSet<int> hashSet = new HashSet<int>();
			Dictionary<int, long> dictionary = new Dictionary<int, long>();
			for (int num = list.Count - 1; num >= 0; num--)
			{
				SPChangeItem sPChangeItem = list[num];
				if (sPChangeItem.ChangeType == SPChangeType.Add)
				{
					hashSet.Add(sPChangeItem.Id);
				}
				else if (sPChangeItem.ChangeType == SPChangeType.Update && !hashSet.Contains(sPChangeItem.Id))
				{
					dictionary[sPChangeItem.Id] = sPChangeItem.ChangeNumber;
				}
			}
			return new SPParsedChangeCollection(list, hashSet, dictionary, isCapacityExceeded);
		}

		private static void CopySPchangeCollection(List<SPChangeItem> target, SPChangeCollection from)
		{
			int num = ((from.Count > 1000) ? 1000 : from.Count);
			for (int i = 0; i < num; i++)
			{
				SPChangeItem item = from[i] as SPChangeItem;
				target.Add(item);
			}
		}

		public bool ShouldHandleUpdatedItem(SPChangeItem changeItem)
		{
			if (AddedItemIds.Contains(changeItem.Id))
			{
				return false;
			}
			long value = -1L;
			UpdatedItemIdWithMaxChangeNumber.TryGetValue(changeItem.Id, out value);
			if (changeItem.ChangeNumber == value)
			{
				return true;
			}
			return false;
		}
	}

	public class SPDocumentLibraryRollbackTypes
	{
		public bool Add { get; set; }

		public bool Rename { get; set; }

		public bool Remove { get; set; }

		public bool Update { get; set; }

		public SPDocumentLibraryRollbackTypes()
		{
			Add = false;
			Rename = false;
			Remove = false;
			Update = false;
		}
	}

	private const int InvalidChangeNumber = -1;

	private const int ErrorMarginInDays = 2;

	private const int CoalesceEngineVersion = 1;

	private const double ZeroPercentage = 0.0;

	private const double HundredPercent = 100.0;

	private const int RestoreProgressionUpdateThreshold = 100;

	private const int RestoreLogUpdateThreshold = 1000;

	internal const string RestoreRecordKey = "vti_restoreRecord";

	internal const string CurrentLockedRestoreWorkItemIdKey = "vti_currentLockedRestoreWorkItemId";

	internal const string OneNoteProgId = "OneNote.Notebook";

	internal static readonly HashSet<string> OneNoteExts = new HashSet<string>(new string[3] { ".one", ".onetoc2", ".onetmp" }, StringComparer.InvariantCultureIgnoreCase);

	public static Guid CreateRestoreWorkItem(SPList docLib, DateTime utcDateTimeToRestore, bool attemptRestore)
	{
		throw new SPException("Restore feature is not supported.", -2130575225);
	}

	public static SPDocumentLibraryRestoreJobStatus GetSPDocumentLibraryRestoreStatus(SPList docLib, Guid restoreWorkItemId)
	{
		throw new SPException("Restore feature is not supported.", -2130575225);
	}

	internal static Guid GetSPDocumentLibraryRestoreWorkItemId(SPList docLib)
	{
		SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(docLib.ParentWeb.Site.ContentDatabase, docLib.ParentWeb, null, SPDocumentLibraryRestoreJobDefinition.WorkItemTypeId, docLib.ID);
		sPWorkItemCollection.MustGetAllWorkItems = true;
		docLib.ParentWeb.Site.GetWorkItems(sPWorkItemCollection, out var _, out var pdwRowCount, out var pvarWorkItems);
		switch (pdwRowCount)
		{
		case 0u:
			return Guid.Empty;
		default:
			ULS.SendTraceTag(25572824u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Duplicated workitems on one list(SiteId:{0}, ListId:{1})", docLib.ParentWeb.Site.ID, docLib.ID);
			break;
		case 1u:
			break;
		}
		SPWorkItem sPWorkItem = new SPWorkItem(sPWorkItemCollection, (object[,])pvarWorkItems, 0u);
		return sPWorkItem.Id;
	}

	internal static bool ProcessSPDocumentLibraryRestoreWorkItem(SPList docLib, IRestoreStatusHandler restoreStatusHandler)
	{
		SPDocumentLibraryRestoreJobPayLoad restorePayload = restoreStatusHandler.GetRestorePayload();
		ValidateRestoreTimeRange(docLib, restorePayload.utcDateTimeToRestore);
		if (1 != restorePayload.coalesceEngineVersion)
		{
			restorePayload.coalesceEngineVersion = 1;
			restorePayload.lastHandledIndex = 0;
		}
		if (restorePayload.jobStartedUtcDateTime == DateTime.MinValue)
		{
			restorePayload.jobStartedUtcDateTime = DateTime.UtcNow;
		}
		restorePayload.status = SPDocumentLibraryRestoreWorkItemState.Running;
		restoreStatusHandler.UpdateRestorePayLoad(restorePayload);
		return RollbackDocumentLibraryChangeEvents(docLib, restorePayload.startChangeToken, restorePayload.endChangeToken, restorePayload.utcDateTimeToRestore, restorePayload.attemptRestore, restorePayload.lastHandledIndex, restoreStatusHandler);
	}

	private static void ValidateListType(SPList docLib)
	{
		if (docLib == null)
		{
			throw new ArgumentNullException("docLib");
		}
		if (docLib.BaseTemplate != SPListTemplateType.DocumentLibrary && docLib.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
		{
			throw new SPException("Error: only DocumentLibrary and MySiteDocumentLibrary SPListTemplateType are supported.", -2130575225);
		}
	}

	private static void IsRestoreSupported(SPList docLib)
	{
		if (!docLib.ParentWeb.Site.ContentDatabase.SupportsSPDocumentLibraryRestore)
		{
			throw new SPException("Restore feature is not supported by content database.", -2130575225);
		}
	}

	private static void ValidateRestoreTimeRange(SPList docLib, DateTime utcDateTimeToRestore)
	{
		DateTime minValue = DateTime.MinValue;
		SPChangeToken earliestChangeToken = docLib.EarliestChangeToken;
		if (-1 == earliestChangeToken.ChangeNumber)
		{
			throw new SPException("No changes are available.", -2130575125);
		}
		minValue = earliestChangeToken.ChangeTime;
		TimeSpan value = docLib.ParentWeb.Site.WebApplication.ChangeLogRetentionPeriod.Subtract(new TimeSpan(2, 0, 0));
		DateTime dateTime = DateTime.UtcNow.Subtract(value);
		if (minValue > dateTime)
		{
			dateTime = minValue;
		}
		if (utcDateTimeToRestore < dateTime)
		{
			string strMessage = $"Invalid utcDatetimeToRestore: No change found before {dateTime.ToString()}";
			throw new SPException(strMessage, -2130575125);
		}
		if (DateTime.UtcNow < utcDateTimeToRestore)
		{
			throw new SPException("Invalid utcDatetimeToRestore: Can't be later than current time.", -2130575125);
		}
	}

	private static void ValidatePermissions(SPList docLib)
	{
		if (docLib.ParentWeb.CurrentUser == null)
		{
			throw new UnauthorizedAccessException();
		}
		if (!docLib.ParentWeb.CurrentUser.IsSiteAdmin && docLib.ParentWeb.CurrentUser.ID != 1073741823)
		{
			throw new UnauthorizedAccessException();
		}
	}

	private static void ValidateRestoreWorkItemNotExists(SPList docLib)
	{
		if (GetSPDocumentLibraryRestoreWorkItemCount(docLib) > 0)
		{
			throw new SPException("Error: Only 1 workitem is allowed per document library.", -2130575126);
		}
	}

	private static void ValidateVersioningStatus(SPList docLib)
	{
		if (!docLib.EnableVersioning)
		{
			throw new SPException("Error: Versioning must be enabled for restore feature.", -2130575124);
		}
	}

	private static int GetSPDocumentLibraryRestoreWorkItemCount(SPList docLib)
	{
		SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(docLib.ParentWeb.Site.ContentDatabase, docLib.ParentWeb, null, SPDocumentLibraryRestoreJobDefinition.WorkItemTypeId, docLib.ID);
		sPWorkItemCollection.MustGetAllWorkItems = true;
		docLib.ParentWeb.Site.GetWorkItems(sPWorkItemCollection, out var _, out var pdwRowCount, out var _);
		return (int)pdwRowCount;
	}

	private static SPWorkItem GetSPDocumentLibraryRestoreWorkItem(SPList docLib, Guid restoreWorkItemId)
	{
		SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(docLib.ParentWeb.Site.ContentDatabase, docLib.ParentWeb, null, SPDocumentLibraryRestoreJobDefinition.WorkItemTypeId, docLib.ID);
		SPWorkItem sPWorkItem = sPWorkItemCollection[restoreWorkItemId];
		try
		{
			_ = sPWorkItem.BinaryPayload;
			return sPWorkItem;
		}
		catch (ArgumentNullException)
		{
			return null;
		}
	}

	internal static SPFile CreateRestoreReportStubFile(SPList docLib, Guid workItemId)
	{
		SPFile sPFile;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using StreamWriter streamWriter = new StreamWriter(memoryStream);
			streamWriter.Write("ChangeType\tItemId\tItemUrl\tChangeTime\tRestoreStatus");
			streamWriter.Flush();
			memoryStream.Position = 0L;
			string urlOfFile = string.Concat("RestoreLog", "-", workItemId, ".log");
			sPFile = docLib.RootFolder.Files.Add(urlOfFile, memoryStream, overwrite: true);
		}
		RemoveAllItemPerms(sPFile.Item);
		return sPFile;
	}

	private static void RemoveAllItemPerms(SPListItem item)
	{
		item.BreakRoleInheritance(copyRoleAssignments: true);
		SPRoleAssignmentCollection roleAssignments = item.RoleAssignments;
		for (int num = roleAssignments.Count - 1; num >= 0; num--)
		{
			roleAssignments.Remove(num);
		}
		item.Update();
	}

	internal static SPFile GetRestoreLogFile(SPList docLib, Guid restoreWorkItemId)
	{
		SPResourcePath path = docLib.RootFolder.Path;
		string path2 = string.Concat("/", "RestoreLog", "-", restoreWorkItemId, ".log");
		SPResourcePath path3 = SPResourcePath.FromDecodedUrl(path2);
		SPResourcePath path4 = SPResourcePath.Concat(path, path3);
		return docLib.ParentWeb.GetFile(path4);
	}

	private static bool RollbackDocumentLibraryChangeEvents(SPList docLib, SPChangeToken startToken, SPChangeToken endToken, DateTime dateTimeUtcToRestore, bool attemptRestore, int startingIndex, IRestoreStatusHandler restoreStatusHandler)
	{
		SPDocumentLibraryRollbackEvents sPDocumentLibraryRollbackEvents = GenerateEventsToRestore(docLib, startToken, endToken);
		SPDocumentLibraryRestoreJobPayLoad restorePayload = restoreStatusHandler.GetRestorePayload();
		if (attemptRestore)
		{
			RollbackDocumentLibraryChangeEvents(docLib, sPDocumentLibraryRollbackEvents, dateTimeUtcToRestore, startingIndex, restoreStatusHandler);
			restorePayload.startChangeToken = sPDocumentLibraryRollbackEvents.LastHandledChangeToken;
			restorePayload.lastHandledIndex = 0;
		}
		else
		{
			restoreStatusHandler.UpdateRestoreLogWithEventsInfo(sPDocumentLibraryRollbackEvents.Events, isReadOnlyMode: true);
			restorePayload.numOfTotalEvents += sPDocumentLibraryRollbackEvents.Events.Count;
			restorePayload.startChangeToken = sPDocumentLibraryRollbackEvents.LastHandledChangeToken;
		}
		if (sPDocumentLibraryRollbackEvents.Events.Count > 0)
		{
			restoreStatusHandler.UpdateRestorePayLoad(restorePayload);
			restoreStatusHandler.UpdateRestorePayLoad(restorePayload);
		}
		return !sPDocumentLibraryRollbackEvents.ExceededMaxCapacity;
	}

	private static SPDocumentLibraryRollbackEvents GenerateEventsToRestore(SPList docLib, SPChangeToken startToken, SPChangeToken endToken)
	{
		SPParsedChangeCollection parsedChangeCollection = SPParsedChangeCollection.GetParsedChangeCollection(docLib, startToken, endToken);
		return GenerateEventsToRestore(parsedChangeCollection);
	}

	private static SPDocumentLibraryRollbackEvents GenerateEventsToRestore(SPParsedChangeCollection parsedChangeCollection)
	{
		List<SPChangeItem> retrievedSPchanges = parsedChangeCollection.RetrievedSPchanges;
		SPDocumentLibraryRollbackEvents sPDocumentLibraryRollbackEvents = new SPDocumentLibraryRollbackEvents();
		if (retrievedSPchanges.Count == 0)
		{
			return sPDocumentLibraryRollbackEvents;
		}
		sPDocumentLibraryRollbackEvents.ExceededMaxCapacity = parsedChangeCollection.IsCapacityExceeded;
		foreach (SPChangeItem item in retrievedSPchanges)
		{
			SPDocumentLibraryRollBackEvent sPDocumentLibraryRollBackEvent = null;
			if (SPChangeType.Add == item.ChangeType)
			{
				sPDocumentLibraryRollBackEvent = new SPDocumentLibraryRollbackAddEvent(item.Id, item.Url, SPDocumentLibraryRestoreStatus.None, item.ChangeTime);
			}
			else if (SPChangeType.Delete == item.ChangeType)
			{
				sPDocumentLibraryRollBackEvent = new SPDocumentLibraryRollBackDeleteEvent(item.Id, item.Url, SPDocumentLibraryRestoreStatus.None, SPDocumentLibraryRestoreItemType.None, item.ChangeTime);
			}
			else if (SPChangeType.Rename == item.ChangeType)
			{
				sPDocumentLibraryRollBackEvent = new SPDocumentLibraryRollBackRenameEvent(item.Id, item.Url, item.ItemName, item.BeforeParentId, SPDocumentLibraryRestoreStatus.None, item.ChangeTime);
			}
			else if (SPChangeType.Update == item.ChangeType)
			{
				if (parsedChangeCollection.ShouldHandleUpdatedItem(item))
				{
					sPDocumentLibraryRollBackEvent = new SPDocumentLibraryRollBackUpdateEvent(item.Id, item.Url, SPDocumentLibraryRestoreStatus.None, item.ChangeTime);
				}
			}
			else
			{
				ULS.SendTraceTag(24420741u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unsupported restore change event type: {0}", item.ToString());
			}
			if (sPDocumentLibraryRollBackEvent != null)
			{
				sPDocumentLibraryRollbackEvents.AddEvent(sPDocumentLibraryRollBackEvent);
			}
		}
		sPDocumentLibraryRollbackEvents.LastHandledChangeToken = new SPChangeToken(1, SPChangeCollection.CollectionScope.List, retrievedSPchanges[retrievedSPchanges.Count - 1].ListId, retrievedSPchanges[retrievedSPchanges.Count - 1].ChangeNumber, retrievedSPchanges[retrievedSPchanges.Count - 1].ChangeTime);
		return sPDocumentLibraryRollbackEvents;
	}

	private static SPResourcePath GetPreviousItemUrl(SPList doclib, SPDocumentLibraryRollBackRenameEvent renameEventToRestore)
	{
		SPResourcePath emptyPath = SPResourcePath.EmptyPath;
		try
		{
			if (doclib.RootFolderUniqueId.Equals(renameEventToRestore.PreviousParentId))
			{
				emptyPath = doclib.RootFolderPath;
			}
			else
			{
				SPFolder folder = doclib.ParentWeb.GetFolder(renameEventToRestore.PreviousParentId);
				emptyPath = folder.Path;
			}
			if (SPResourcePath.EmptyPath.Equals(emptyPath) || string.IsNullOrEmpty(renameEventToRestore.PreviousItemName))
			{
				return SPResourcePath.EmptyPath;
			}
			string path = "/" + renameEventToRestore.PreviousItemName;
			SPResourcePath path2 = SPResourcePath.FromDecodedUrl(path);
			return SPResourcePath.Concat(emptyPath, path2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24420742u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Error: GetPreviousItemUrl(ItemId: {0}, ItemUrl: {1}), Execption: {2}!", renameEventToRestore.ItemId, renameEventToRestore.ItemUrl, ex.ToString());
			return SPResourcePath.EmptyPath;
		}
	}

	private static void RollbackDocumentLibraryChangeEvents(SPList docLib, SPDocumentLibraryRollbackEvents eventsToRollback, DateTime dateTimeUtcToRestore, int startingIndex, IRestoreStatusHandler restoreStatusHandler)
	{
		SPDocumentLibraryRollbackEvents sPDocumentLibraryRollbackEvents = new SPDocumentLibraryRollbackEvents();
		SPDocumentLibraryRestoreJobPayLoad restorePayload = restoreStatusHandler.GetRestorePayload();
		DateTime lastHandledEventTimestamp = restorePayload.lastHandledEventTimestamp;
		int num = 0;
		int num2 = 0;
		for (int i = startingIndex; i < eventsToRollback.Events.Count; i++)
		{
			SPDocumentLibraryRollBackEvent sPDocumentLibraryRollBackEvent = eventsToRollback.Events[i];
			SPDocumentLibraryRollBackEvent sPDocumentLibraryRollBackEvent2 = null;
			SPListItem item = null;
			try
			{
				item = docLib.GetItemByIdSelectedFields(sPDocumentLibraryRollBackEvent.ItemId, "Name", "ProgId", "Url");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34996995u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ERROR: Item Not Found(ItemId: {0}, ErrorMessage: {1})}", sPDocumentLibraryRollBackEvent.ItemId, ex.ToString());
			}
			if (IsOneNoteItem(item))
			{
				ULS.SendTraceTag(34996996u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip OneNote file restore (ItemId: {0})}", sPDocumentLibraryRollBackEvent.ItemId);
				continue;
			}
			if (sPDocumentLibraryRollBackEvent.EventType == SPDocumentLibraryRestoreEventType.Add)
			{
				SPDocumentLibraryRollbackAddEvent addEventToRollback = sPDocumentLibraryRollBackEvent as SPDocumentLibraryRollbackAddEvent;
				sPDocumentLibraryRollBackEvent2 = RollbackAddEvent(item, addEventToRollback);
			}
			else if (sPDocumentLibraryRollBackEvent.EventType == SPDocumentLibraryRestoreEventType.Delete)
			{
				SPDocumentLibraryRollBackDeleteEvent deleteEventToRollback = sPDocumentLibraryRollBackEvent as SPDocumentLibraryRollBackDeleteEvent;
				sPDocumentLibraryRollBackEvent2 = RollbackDeleteEvent(docLib, item, deleteEventToRollback);
			}
			else if (sPDocumentLibraryRollBackEvent.EventType == SPDocumentLibraryRestoreEventType.Rename)
			{
				SPDocumentLibraryRollBackRenameEvent renameEventToRollback = sPDocumentLibraryRollBackEvent as SPDocumentLibraryRollBackRenameEvent;
				sPDocumentLibraryRollBackEvent2 = RollbackRenameEvent(docLib, item, renameEventToRollback);
			}
			else if (sPDocumentLibraryRollBackEvent.EventType == SPDocumentLibraryRestoreEventType.Update)
			{
				SPDocumentLibraryRollBackUpdateEvent updateEventToRollback = sPDocumentLibraryRollBackEvent as SPDocumentLibraryRollBackUpdateEvent;
				sPDocumentLibraryRollBackEvent2 = RollbackUpdateEvent(item, updateEventToRollback, dateTimeUtcToRestore);
			}
			if (sPDocumentLibraryRollBackEvent2 != null)
			{
				sPDocumentLibraryRollbackEvents.AddEvent(sPDocumentLibraryRollBackEvent2);
			}
			lastHandledEventTimestamp = sPDocumentLibraryRollBackEvent.ChangeTime;
			num++;
			num2++;
			if (num == 100)
			{
				num = 0;
				restorePayload.lastHandledEventTimestamp = lastHandledEventTimestamp;
				restorePayload.lastHandledIndex = i;
				restoreStatusHandler.UpdateRestorePayLoad(restorePayload);
			}
			if (num2 == 1000)
			{
				num2 = 0;
				restoreStatusHandler.UpdateRestoreLogWithEventsInfo(sPDocumentLibraryRollbackEvents.Events, isReadOnlyMode: false);
				restorePayload.numOfTotalEvents += sPDocumentLibraryRollbackEvents.Events.Count;
				restorePayload.numOfFailedEvents += sPDocumentLibraryRollbackEvents.GetEventCountByStatus(SPDocumentLibraryRestoreStatus.Failed);
				restoreStatusHandler.UpdateRestorePayLoad(restorePayload);
				sPDocumentLibraryRollbackEvents = new SPDocumentLibraryRollbackEvents();
			}
		}
		if (sPDocumentLibraryRollbackEvents.Events.Count != 0)
		{
			restoreStatusHandler.UpdateRestoreLogWithEventsInfo(sPDocumentLibraryRollbackEvents.Events, isReadOnlyMode: false);
			restorePayload.lastHandledEventTimestamp = lastHandledEventTimestamp;
			restorePayload.numOfTotalEvents += sPDocumentLibraryRollbackEvents.Events.Count;
			restorePayload.numOfFailedEvents += sPDocumentLibraryRollbackEvents.GetEventCountByStatus(SPDocumentLibraryRestoreStatus.Failed);
			restoreStatusHandler.UpdateRestorePayLoad(restorePayload);
		}
	}

	private static SPDocumentLibraryRollBackDeleteEvent RollbackDeleteEvent(SPList list, SPListItem item, SPDocumentLibraryRollBackDeleteEvent deleteEventToRollback)
	{
		if (item != null)
		{
			return new SPDocumentLibraryRollBackDeleteEvent(deleteEventToRollback.ItemId, deleteEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Noop, SPDocumentLibraryRestoreItemType.None, deleteEventToRollback.ChangeTime);
		}
		Guid[] array = null;
		DeletedItem deletedItem = null;
		try
		{
			deletedItem = GetDeletedItembyItemId(list, deleteEventToRollback.ItemId);
			if (deletedItem != null && deletedItem.DeleteTranscationId != Guid.Empty)
			{
				array = new Guid[1] { deletedItem.DeleteTranscationId };
				list.ParentWeb.Site.RecycleBin.Restore(array);
				return new SPDocumentLibraryRollBackDeleteEvent(deleteEventToRollback.ItemId, deleteEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Succeeded, deletedItem.GetItemType(), deleteEventToRollback.ChangeTime);
			}
			string output = $"Error: Item can't be found in recycle bin. (ItemId: {deleteEventToRollback.ItemId}, ItemUrl: {deleteEventToRollback.ItemUrl})!";
			ULS.SendTraceTag(24420743u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
			return new SPDocumentLibraryRollBackDeleteEvent(deleteEventToRollback.ItemId, deleteEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, deletedItem?.GetItemType() ?? SPDocumentLibraryRestoreItemType.None, deleteEventToRollback.ChangeTime, "Item Not Found in Recycle Bin");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24420744u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, ex.ToString());
			return new SPDocumentLibraryRollBackDeleteEvent(deleteEventToRollback.ItemId, deleteEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, deletedItem?.GetItemType() ?? SPDocumentLibraryRestoreItemType.None, deleteEventToRollback.ChangeTime, ex.Message);
		}
	}

	private static SPDocumentLibraryRollBackUpdateEvent RollbackUpdateEvent(SPListItem item, SPDocumentLibraryRollBackUpdateEvent updateEventToRollback, DateTime dateTimeUtcToRestore)
	{
		if (item == null)
		{
			return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, updateEventToRollback.ChangeTime, "Item Not Found!");
		}
		if (item.File != null && item.File.Exists)
		{
			SPFile file = item.File;
			SPFileVersionCollection versions = file.Versions;
			if (file.CheckOutType != SPFile.SPCheckOutType.None)
			{
				ULS.SendTraceTag(24420746u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The file is checked out and can not be reverted to a previous definition (FileName: {0}, FileId: {1}).", file.Name, file.UniqueId);
				return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.FileCheckedOut, updateEventToRollback.ChangeTime);
			}
			if (versions.Count == 0)
			{
				ULS.SendTraceTag(24420747u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No file verions available(FileName:{0}, FileId: {1}).", file.Name, file.UniqueId);
				return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.NoVersionFound, updateEventToRollback.ChangeTime);
			}
			SPFileVersion sPFileVersion = null;
			for (int num = versions.Count - 1; num >= 0; num--)
			{
				SPFileVersion sPFileVersion2 = versions[num];
				DateTime dateTime = sPFileVersion2.Created;
				if (sPFileVersion2.Properties["vti_TimeOfLastCobaltVersionCreation"] != null)
				{
					dateTime = (DateTime)sPFileVersion2.Properties["vti_TimeOfLastCobaltVersionCreation"];
				}
				if (dateTime < dateTimeUtcToRestore)
				{
					sPFileVersion = sPFileVersion2;
					break;
				}
			}
			if (sPFileVersion == null)
			{
				ULS.SendTraceTag(24420748u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No file versions found before {0} (FileName:{1}, FileId: {2}).", dateTimeUtcToRestore.ToString(CultureInfo.InvariantCulture), file.Name, file.UniqueId);
				return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.NoVersionFound, updateEventToRollback.ChangeTime);
			}
			try
			{
				versions.RestoreByID(sPFileVersion.ID);
				return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Succeeded, updateEventToRollback.ChangeTime);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24420749u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "File (FileName: {0}, FileId: {1}) failed to restore(recoveryVersionID: {2}): {3}", file.Name, file.UniqueId.ToString(), sPFileVersion.ID, ex.ToString());
				return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, updateEventToRollback.ChangeTime, ex.Message);
			}
		}
		ULS.SendTraceTag(24420750u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unsupported file type for restoring udpate.(ItemId: {0}, ItemName: <name>{1}</name>)!", item.ID, item.Name);
		return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, updateEventToRollback.ChangeTime, "Update restore only support files.");
	}

	private static SPDocumentLibraryRollbackAddEvent RollbackAddEvent(SPListItem item, SPDocumentLibraryRollbackAddEvent addEventToRollback)
	{
		if (item == null)
		{
			return new SPDocumentLibraryRollbackAddEvent(addEventToRollback.ItemId, addEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Noop, addEventToRollback.ChangeTime, "Item Not Found!");
		}
		try
		{
			if (item.File != null && item.File.Exists)
			{
				item.File.Recycle();
				return new SPDocumentLibraryRollbackAddEvent(addEventToRollback.ItemId, addEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Succeeded, addEventToRollback.ChangeTime);
			}
			if (item.Folder != null && item.Folder.Exists)
			{
				item.Folder.Recycle();
				return new SPDocumentLibraryRollbackAddEvent(addEventToRollback.ItemId, addEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Succeeded, addEventToRollback.ChangeTime);
			}
			ULS.SendTraceTag(24420752u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Item must be File/Folder(ItemId: {0}, ItemName: <name>{1}</name>)!", item.ID, item.Name);
			return new SPDocumentLibraryRollbackAddEvent(addEventToRollback.ItemId, addEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, addEventToRollback.ChangeTime, "Item Not Supported: Item must be file or folder.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24420753u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ERROR: Item restore  failed (ActionType: Add, ItemId: {0}, ItemName: <name>{1}</name>, Exception: {2})!", item.ID, item.Name, ex.ToString());
			return new SPDocumentLibraryRollbackAddEvent(addEventToRollback.ItemId, addEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, addEventToRollback.ChangeTime, ex.Message);
		}
	}

	private static SPDocumentLibraryRollBackRenameEvent RollbackRenameEvent(SPList docLib, SPListItem item, SPDocumentLibraryRollBackRenameEvent renameEventToRollback)
	{
		if (item == null)
		{
			return new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Failed, renameEventToRollback.ChangeTime, "Item Not Found!");
		}
		SPResourcePath previousItemUrl = GetPreviousItemUrl(docLib, renameEventToRollback);
		if (SPResourcePath.EmptyPath.Equals(previousItemUrl))
		{
			ULS.SendTraceTag(24420755u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ERROR: Rollback rename action failed (ItemId: {0}, ItemUrl: {1}, Exception: {2}", renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, "InvalidPreviouseItemUrl");
			throw new Exception("InvalidPreviouseItemUrl");
		}
		if (item.Url.Equals(previousItemUrl.DecodedUrl))
		{
			return new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Noop, renameEventToRollback.ChangeTime);
		}
		try
		{
			if (item.File != null && item.File.Exists)
			{
				item.File.MoveTo(previousItemUrl, SPMoveOperations.None);
				return new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Succeeded, renameEventToRollback.ChangeTime);
			}
			if (item.Folder != null && item.Folder.Exists)
			{
				item.Folder.MoveTo(previousItemUrl);
				return new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Succeeded, renameEventToRollback.ChangeTime);
			}
			ULS.SendTraceTag(24420756u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Item must be File/Folder(ItemId: {0}, ItemName: <name>{1}</name>)!", renameEventToRollback.ItemId, renameEventToRollback.ItemUrl);
			return new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Failed, renameEventToRollback.ChangeTime, "Item Not Supported: Item must be file or folder.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24420757u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ERROR: Rollback rename action failed (ItemId: {0}, ItemUrl: {1}, Exception: {2}", renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, ex.ToString());
			return new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Failed, renameEventToRollback.ChangeTime, ex.Message);
		}
	}

	private static bool IsOneNoteItem(SPListItem item)
	{
		if (item == null)
		{
			return false;
		}
		if ("OneNote.Notebook".Equals(item.ProgId))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(item.Name) && OneNoteExts.Contains(Path.GetExtension(item.Name)))
		{
			return true;
		}
		return false;
	}

	private static DeletedItem GetDeletedItembyItemId(SPList list, int itemId)
	{
		SPSite site = list.ParentWeb.Site;
		SqlSession sqlSession = site.ContentDatabase.SqlSession;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDeleteTransactionIdByItemId(site.ID, list.ID, itemId))
		{
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, retryForDeadLock: true);
			if (sqlDataReader.Read())
			{
				return new DeletedItem(sqlDataReader.GetGuid(0), Convert.ToInt32(sqlDataReader.GetByte(1)));
			}
		}
		return null;
	}
}
