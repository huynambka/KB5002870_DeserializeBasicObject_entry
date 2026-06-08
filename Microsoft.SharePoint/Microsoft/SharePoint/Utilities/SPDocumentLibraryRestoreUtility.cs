using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002123 RID: 8483
	internal class SPDocumentLibraryRestoreUtility
	{
		// Token: 0x06014CF9 RID: 85241 RVA: 0x008070C7 File Offset: 0x008052C7
		public static Guid CreateRestoreWorkItem(SPList docLib, DateTime utcDateTimeToRestore, bool attemptRestore)
		{
			throw new SPException("Restore feature is not supported.", -2130575225);
		}

		// Token: 0x06014CFA RID: 85242 RVA: 0x008070D8 File Offset: 0x008052D8
		public static SPDocumentLibraryRestoreJobStatus GetSPDocumentLibraryRestoreStatus(SPList docLib, Guid restoreWorkItemId)
		{
			throw new SPException("Restore feature is not supported.", -2130575225);
		}

		// Token: 0x06014CFB RID: 85243 RVA: 0x008070EC File Offset: 0x008052EC
		internal static Guid GetSPDocumentLibraryRestoreWorkItemId(SPList docLib)
		{
			SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(docLib.ParentWeb.Site.ContentDatabase, docLib.ParentWeb, null, SPDocumentLibraryRestoreJobDefinition.WorkItemTypeId, docLib.ID);
			spworkItemCollection.MustGetAllWorkItems = true;
			uint num;
			uint num2;
			object obj;
			docLib.ParentWeb.Site.GetWorkItems(spworkItemCollection, out num, out num2, out obj);
			if (num2 == 0U)
			{
				return Guid.Empty;
			}
			if (num2 > 1U)
			{
				ULS.SendTraceTag(25572824U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Duplicated workitems on one list(SiteId:{0}, ListId:{1})", new object[]
				{
					docLib.ParentWeb.Site.ID,
					docLib.ID
				});
			}
			SPWorkItem spworkItem = new SPWorkItem(spworkItemCollection, (object[,])obj, 0U);
			return spworkItem.Id;
		}

		// Token: 0x06014CFC RID: 85244 RVA: 0x008071AC File Offset: 0x008053AC
		internal static bool ProcessSPDocumentLibraryRestoreWorkItem(SPList docLib, IRestoreStatusHandler restoreStatusHandler)
		{
			SPDocumentLibraryRestoreJobPayLoad restorePayload = restoreStatusHandler.GetRestorePayload();
			SPDocumentLibraryRestoreUtility.ValidateRestoreTimeRange(docLib, restorePayload.utcDateTimeToRestore);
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
			return SPDocumentLibraryRestoreUtility.RollbackDocumentLibraryChangeEvents(docLib, restorePayload.startChangeToken, restorePayload.endChangeToken, restorePayload.utcDateTimeToRestore, restorePayload.attemptRestore, restorePayload.lastHandledIndex, restoreStatusHandler);
		}

		// Token: 0x06014CFD RID: 85245 RVA: 0x00807233 File Offset: 0x00805433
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

		// Token: 0x06014CFE RID: 85246 RVA: 0x0080726A File Offset: 0x0080546A
		private static void IsRestoreSupported(SPList docLib)
		{
			if (!docLib.ParentWeb.Site.ContentDatabase.SupportsSPDocumentLibraryRestore)
			{
				throw new SPException("Restore feature is not supported by content database.", -2130575225);
			}
		}

		// Token: 0x06014CFF RID: 85247 RVA: 0x00807294 File Offset: 0x00805494
		private static void ValidateRestoreTimeRange(SPList docLib, DateTime utcDateTimeToRestore)
		{
			DateTime dateTime = DateTime.MinValue;
			SPChangeToken earliestChangeToken = docLib.EarliestChangeToken;
			if (-1L == earliestChangeToken.ChangeNumber)
			{
				throw new SPException("No changes are available.", -2130575125);
			}
			dateTime = earliestChangeToken.ChangeTime;
			TimeSpan timeSpan = docLib.ParentWeb.Site.WebApplication.ChangeLogRetentionPeriod.Subtract(new TimeSpan(2, 0, 0));
			DateTime dateTime2 = DateTime.UtcNow.Subtract(timeSpan);
			if (dateTime > dateTime2)
			{
				dateTime2 = dateTime;
			}
			if (utcDateTimeToRestore < dateTime2)
			{
				string text = string.Format("Invalid utcDatetimeToRestore: No change found before {0}", dateTime2.ToString());
				throw new SPException(text, -2130575125);
			}
			if (DateTime.UtcNow < utcDateTimeToRestore)
			{
				throw new SPException("Invalid utcDatetimeToRestore: Can't be later than current time.", -2130575125);
			}
		}

		// Token: 0x06014D00 RID: 85248 RVA: 0x00807360 File Offset: 0x00805560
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

		// Token: 0x06014D01 RID: 85249 RVA: 0x008073AF File Offset: 0x008055AF
		private static void ValidateRestoreWorkItemNotExists(SPList docLib)
		{
			if (SPDocumentLibraryRestoreUtility.GetSPDocumentLibraryRestoreWorkItemCount(docLib) > 0)
			{
				throw new SPException("Error: Only 1 workitem is allowed per document library.", -2130575126);
			}
		}

		// Token: 0x06014D02 RID: 85250 RVA: 0x008073CA File Offset: 0x008055CA
		private static void ValidateVersioningStatus(SPList docLib)
		{
			if (!docLib.EnableVersioning)
			{
				throw new SPException("Error: Versioning must be enabled for restore feature.", -2130575124);
			}
		}

		// Token: 0x06014D03 RID: 85251 RVA: 0x008073E4 File Offset: 0x008055E4
		private static int GetSPDocumentLibraryRestoreWorkItemCount(SPList docLib)
		{
			SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(docLib.ParentWeb.Site.ContentDatabase, docLib.ParentWeb, null, SPDocumentLibraryRestoreJobDefinition.WorkItemTypeId, docLib.ID);
			spworkItemCollection.MustGetAllWorkItems = true;
			uint num;
			uint num2;
			object obj;
			docLib.ParentWeb.Site.GetWorkItems(spworkItemCollection, out num, out num2, out obj);
			return (int)num2;
		}

		// Token: 0x06014D04 RID: 85252 RVA: 0x00807438 File Offset: 0x00805638
		private static SPWorkItem GetSPDocumentLibraryRestoreWorkItem(SPList docLib, Guid restoreWorkItemId)
		{
			SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(docLib.ParentWeb.Site.ContentDatabase, docLib.ParentWeb, null, SPDocumentLibraryRestoreJobDefinition.WorkItemTypeId, docLib.ID);
			SPWorkItem spworkItem = spworkItemCollection[restoreWorkItemId];
			try
			{
				byte[] binaryPayload = spworkItem.BinaryPayload;
			}
			catch (ArgumentNullException)
			{
				return null;
			}
			return spworkItem;
		}

		// Token: 0x06014D05 RID: 85253 RVA: 0x00807498 File Offset: 0x00805698
		internal static SPFile CreateRestoreReportStubFile(SPList docLib, Guid workItemId)
		{
			SPFile spfile;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (StreamWriter streamWriter = new StreamWriter(memoryStream))
				{
					streamWriter.Write("ChangeType\tItemId\tItemUrl\tChangeTime\tRestoreStatus");
					streamWriter.Flush();
					memoryStream.Position = 0L;
					string text = string.Concat(new object[] { "RestoreLog", "-", workItemId, ".log" });
					spfile = docLib.RootFolder.Files.Add(text, memoryStream, true);
				}
			}
			SPDocumentLibraryRestoreUtility.RemoveAllItemPerms(spfile.Item);
			return spfile;
		}

		// Token: 0x06014D06 RID: 85254 RVA: 0x00807554 File Offset: 0x00805754
		private static void RemoveAllItemPerms(SPListItem item)
		{
			item.BreakRoleInheritance(true);
			SPRoleAssignmentCollection roleAssignments = item.RoleAssignments;
			for (int i = roleAssignments.Count - 1; i >= 0; i--)
			{
				roleAssignments.Remove(i);
			}
			item.Update();
		}

		// Token: 0x06014D07 RID: 85255 RVA: 0x00807590 File Offset: 0x00805790
		internal static SPFile GetRestoreLogFile(SPList docLib, Guid restoreWorkItemId)
		{
			SPResourcePath path = docLib.RootFolder.Path;
			string text = string.Concat(new object[] { "/", "RestoreLog", "-", restoreWorkItemId, ".log" });
			SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
			SPResourcePath spresourcePath2 = SPResourcePath.Concat(path, spresourcePath);
			return docLib.ParentWeb.GetFile(spresourcePath2);
		}

		// Token: 0x06014D08 RID: 85256 RVA: 0x00807608 File Offset: 0x00805808
		private static bool RollbackDocumentLibraryChangeEvents(SPList docLib, SPChangeToken startToken, SPChangeToken endToken, DateTime dateTimeUtcToRestore, bool attemptRestore, int startingIndex, IRestoreStatusHandler restoreStatusHandler)
		{
			SPDocumentLibraryRollbackEvents spdocumentLibraryRollbackEvents = SPDocumentLibraryRestoreUtility.GenerateEventsToRestore(docLib, startToken, endToken);
			SPDocumentLibraryRestoreJobPayLoad restorePayload = restoreStatusHandler.GetRestorePayload();
			if (attemptRestore)
			{
				SPDocumentLibraryRestoreUtility.RollbackDocumentLibraryChangeEvents(docLib, spdocumentLibraryRollbackEvents, dateTimeUtcToRestore, startingIndex, restoreStatusHandler);
				restorePayload.startChangeToken = spdocumentLibraryRollbackEvents.LastHandledChangeToken;
				restorePayload.lastHandledIndex = 0;
			}
			else
			{
				restoreStatusHandler.UpdateRestoreLogWithEventsInfo(spdocumentLibraryRollbackEvents.Events, true);
				restorePayload.numOfTotalEvents += (long)spdocumentLibraryRollbackEvents.Events.Count;
				restorePayload.startChangeToken = spdocumentLibraryRollbackEvents.LastHandledChangeToken;
			}
			if (spdocumentLibraryRollbackEvents.Events.Count > 0)
			{
				restoreStatusHandler.UpdateRestorePayLoad(restorePayload);
				restoreStatusHandler.UpdateRestorePayLoad(restorePayload);
			}
			return !spdocumentLibraryRollbackEvents.ExceededMaxCapacity;
		}

		// Token: 0x06014D09 RID: 85257 RVA: 0x008076A8 File Offset: 0x008058A8
		private static SPDocumentLibraryRollbackEvents GenerateEventsToRestore(SPList docLib, SPChangeToken startToken, SPChangeToken endToken)
		{
			SPDocumentLibraryRestoreUtility.SPParsedChangeCollection parsedChangeCollection = SPDocumentLibraryRestoreUtility.SPParsedChangeCollection.GetParsedChangeCollection(docLib, startToken, endToken);
			return SPDocumentLibraryRestoreUtility.GenerateEventsToRestore(parsedChangeCollection);
		}

		// Token: 0x06014D0A RID: 85258 RVA: 0x008076C8 File Offset: 0x008058C8
		private static SPDocumentLibraryRollbackEvents GenerateEventsToRestore(SPDocumentLibraryRestoreUtility.SPParsedChangeCollection parsedChangeCollection)
		{
			List<SPChangeItem> retrievedSPchanges = parsedChangeCollection.RetrievedSPchanges;
			SPDocumentLibraryRollbackEvents spdocumentLibraryRollbackEvents = new SPDocumentLibraryRollbackEvents();
			if (retrievedSPchanges.Count == 0)
			{
				return spdocumentLibraryRollbackEvents;
			}
			spdocumentLibraryRollbackEvents.ExceededMaxCapacity = parsedChangeCollection.IsCapacityExceeded;
			foreach (SPChangeItem spchangeItem in retrievedSPchanges)
			{
				SPDocumentLibraryRollBackEvent spdocumentLibraryRollBackEvent = null;
				if (SPChangeType.Add == spchangeItem.ChangeType)
				{
					spdocumentLibraryRollBackEvent = new SPDocumentLibraryRollbackAddEvent(spchangeItem.Id, spchangeItem.Url, SPDocumentLibraryRestoreStatus.None, spchangeItem.ChangeTime, "");
				}
				else if (SPChangeType.Delete == spchangeItem.ChangeType)
				{
					spdocumentLibraryRollBackEvent = new SPDocumentLibraryRollBackDeleteEvent(spchangeItem.Id, spchangeItem.Url, SPDocumentLibraryRestoreStatus.None, SPDocumentLibraryRestoreItemType.None, spchangeItem.ChangeTime, "");
				}
				else if (SPChangeType.Rename == spchangeItem.ChangeType)
				{
					spdocumentLibraryRollBackEvent = new SPDocumentLibraryRollBackRenameEvent(spchangeItem.Id, spchangeItem.Url, spchangeItem.ItemName, spchangeItem.BeforeParentId, SPDocumentLibraryRestoreStatus.None, spchangeItem.ChangeTime, "");
				}
				else if (SPChangeType.Update == spchangeItem.ChangeType)
				{
					if (parsedChangeCollection.ShouldHandleUpdatedItem(spchangeItem))
					{
						spdocumentLibraryRollBackEvent = new SPDocumentLibraryRollBackUpdateEvent(spchangeItem.Id, spchangeItem.Url, SPDocumentLibraryRestoreStatus.None, spchangeItem.ChangeTime, "");
					}
				}
				else
				{
					ULS.SendTraceTag(24420741U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unsupported restore change event type: {0}", new object[] { spchangeItem.ToString() });
				}
				if (spdocumentLibraryRollBackEvent != null)
				{
					spdocumentLibraryRollbackEvents.AddEvent(spdocumentLibraryRollBackEvent);
				}
			}
			spdocumentLibraryRollbackEvents.LastHandledChangeToken = new SPChangeToken(1, SPChangeCollection.CollectionScope.List, retrievedSPchanges[retrievedSPchanges.Count - 1].ListId, retrievedSPchanges[retrievedSPchanges.Count - 1].ChangeNumber, retrievedSPchanges[retrievedSPchanges.Count - 1].ChangeTime);
			return spdocumentLibraryRollbackEvents;
		}

		// Token: 0x06014D0B RID: 85259 RVA: 0x00807884 File Offset: 0x00805A84
		private static SPResourcePath GetPreviousItemUrl(SPList doclib, SPDocumentLibraryRollBackRenameEvent renameEventToRestore)
		{
			SPResourcePath spresourcePath = SPResourcePath.EmptyPath;
			SPResourcePath spresourcePath2;
			try
			{
				if (doclib.RootFolderUniqueId.Equals(renameEventToRestore.PreviousParentId))
				{
					spresourcePath = doclib.RootFolderPath;
				}
				else
				{
					SPFolder folder = doclib.ParentWeb.GetFolder(renameEventToRestore.PreviousParentId);
					spresourcePath = folder.Path;
				}
				if (SPResourcePath.EmptyPath.Equals(spresourcePath) || string.IsNullOrEmpty(renameEventToRestore.PreviousItemName))
				{
					spresourcePath2 = SPResourcePath.EmptyPath;
				}
				else
				{
					string text = "/" + renameEventToRestore.PreviousItemName;
					SPResourcePath spresourcePath3 = SPResourcePath.FromDecodedUrl(text);
					spresourcePath2 = SPResourcePath.Concat(spresourcePath, spresourcePath3);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24420742U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Error: GetPreviousItemUrl(ItemId: {0}, ItemUrl: {1}), Execption: {2}!", new object[]
				{
					renameEventToRestore.ItemId,
					renameEventToRestore.ItemUrl,
					ex.ToString()
				});
				spresourcePath2 = SPResourcePath.EmptyPath;
			}
			return spresourcePath2;
		}

		// Token: 0x06014D0C RID: 85260 RVA: 0x00807978 File Offset: 0x00805B78
		private static void RollbackDocumentLibraryChangeEvents(SPList docLib, SPDocumentLibraryRollbackEvents eventsToRollback, DateTime dateTimeUtcToRestore, int startingIndex, IRestoreStatusHandler restoreStatusHandler)
		{
			SPDocumentLibraryRollbackEvents spdocumentLibraryRollbackEvents = new SPDocumentLibraryRollbackEvents();
			SPDocumentLibraryRestoreJobPayLoad restorePayload = restoreStatusHandler.GetRestorePayload();
			DateTime dateTime = restorePayload.lastHandledEventTimestamp;
			int num = 0;
			int num2 = 0;
			for (int i = startingIndex; i < eventsToRollback.Events.Count; i++)
			{
				SPDocumentLibraryRollBackEvent spdocumentLibraryRollBackEvent = eventsToRollback.Events[i];
				SPDocumentLibraryRollBackEvent spdocumentLibraryRollBackEvent2 = null;
				SPListItem splistItem = null;
				try
				{
					splistItem = docLib.GetItemByIdSelectedFields(spdocumentLibraryRollBackEvent.ItemId, new string[] { "Name", "ProgId", "Url" });
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(34996995U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ERROR: Item Not Found(ItemId: {0}, ErrorMessage: {1})}", new object[]
					{
						spdocumentLibraryRollBackEvent.ItemId,
						ex.ToString()
					});
				}
				if (SPDocumentLibraryRestoreUtility.IsOneNoteItem(splistItem))
				{
					ULS.SendTraceTag(34996996U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skip OneNote file restore (ItemId: {0})}", new object[] { spdocumentLibraryRollBackEvent.ItemId });
				}
				else
				{
					if (spdocumentLibraryRollBackEvent.EventType == SPDocumentLibraryRestoreEventType.Add)
					{
						SPDocumentLibraryRollbackAddEvent spdocumentLibraryRollbackAddEvent = spdocumentLibraryRollBackEvent as SPDocumentLibraryRollbackAddEvent;
						spdocumentLibraryRollBackEvent2 = SPDocumentLibraryRestoreUtility.RollbackAddEvent(splistItem, spdocumentLibraryRollbackAddEvent);
					}
					else if (spdocumentLibraryRollBackEvent.EventType == SPDocumentLibraryRestoreEventType.Delete)
					{
						SPDocumentLibraryRollBackDeleteEvent spdocumentLibraryRollBackDeleteEvent = spdocumentLibraryRollBackEvent as SPDocumentLibraryRollBackDeleteEvent;
						spdocumentLibraryRollBackEvent2 = SPDocumentLibraryRestoreUtility.RollbackDeleteEvent(docLib, splistItem, spdocumentLibraryRollBackDeleteEvent);
					}
					else if (spdocumentLibraryRollBackEvent.EventType == SPDocumentLibraryRestoreEventType.Rename)
					{
						SPDocumentLibraryRollBackRenameEvent spdocumentLibraryRollBackRenameEvent = spdocumentLibraryRollBackEvent as SPDocumentLibraryRollBackRenameEvent;
						spdocumentLibraryRollBackEvent2 = SPDocumentLibraryRestoreUtility.RollbackRenameEvent(docLib, splistItem, spdocumentLibraryRollBackRenameEvent);
					}
					else if (spdocumentLibraryRollBackEvent.EventType == SPDocumentLibraryRestoreEventType.Update)
					{
						SPDocumentLibraryRollBackUpdateEvent spdocumentLibraryRollBackUpdateEvent = spdocumentLibraryRollBackEvent as SPDocumentLibraryRollBackUpdateEvent;
						spdocumentLibraryRollBackEvent2 = SPDocumentLibraryRestoreUtility.RollbackUpdateEvent(splistItem, spdocumentLibraryRollBackUpdateEvent, dateTimeUtcToRestore);
					}
					if (spdocumentLibraryRollBackEvent2 != null)
					{
						spdocumentLibraryRollbackEvents.AddEvent(spdocumentLibraryRollBackEvent2);
					}
					dateTime = spdocumentLibraryRollBackEvent.ChangeTime;
					num++;
					num2++;
					if (num == 100)
					{
						num = 0;
						restorePayload.lastHandledEventTimestamp = dateTime;
						restorePayload.lastHandledIndex = i;
						restoreStatusHandler.UpdateRestorePayLoad(restorePayload);
					}
					if (num2 == 1000)
					{
						num2 = 0;
						restoreStatusHandler.UpdateRestoreLogWithEventsInfo(spdocumentLibraryRollbackEvents.Events, false);
						restorePayload.numOfTotalEvents += (long)spdocumentLibraryRollbackEvents.Events.Count;
						restorePayload.numOfFailedEvents += (long)spdocumentLibraryRollbackEvents.GetEventCountByStatus(SPDocumentLibraryRestoreStatus.Failed);
						restoreStatusHandler.UpdateRestorePayLoad(restorePayload);
						spdocumentLibraryRollbackEvents = new SPDocumentLibraryRollbackEvents();
					}
				}
			}
			if (spdocumentLibraryRollbackEvents.Events.Count != 0)
			{
				restoreStatusHandler.UpdateRestoreLogWithEventsInfo(spdocumentLibraryRollbackEvents.Events, false);
				restorePayload.lastHandledEventTimestamp = dateTime;
				restorePayload.numOfTotalEvents += (long)spdocumentLibraryRollbackEvents.Events.Count;
				restorePayload.numOfFailedEvents += (long)spdocumentLibraryRollbackEvents.GetEventCountByStatus(SPDocumentLibraryRestoreStatus.Failed);
				restoreStatusHandler.UpdateRestorePayLoad(restorePayload);
			}
		}

		// Token: 0x06014D0D RID: 85261 RVA: 0x00807C04 File Offset: 0x00805E04
		private static SPDocumentLibraryRollBackDeleteEvent RollbackDeleteEvent(SPList list, SPListItem item, SPDocumentLibraryRollBackDeleteEvent deleteEventToRollback)
		{
			if (item != null)
			{
				return new SPDocumentLibraryRollBackDeleteEvent(deleteEventToRollback.ItemId, deleteEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Noop, SPDocumentLibraryRestoreItemType.None, deleteEventToRollback.ChangeTime, "");
			}
			SPDocumentLibraryRestoreUtility.DeletedItem deletedItem = null;
			SPDocumentLibraryRollBackDeleteEvent spdocumentLibraryRollBackDeleteEvent;
			try
			{
				deletedItem = SPDocumentLibraryRestoreUtility.GetDeletedItembyItemId(list, deleteEventToRollback.ItemId);
				if (deletedItem != null && deletedItem.DeleteTranscationId != Guid.Empty)
				{
					Guid[] array = new Guid[] { deletedItem.DeleteTranscationId };
					list.ParentWeb.Site.RecycleBin.Restore(array);
					spdocumentLibraryRollBackDeleteEvent = new SPDocumentLibraryRollBackDeleteEvent(deleteEventToRollback.ItemId, deleteEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Succeeded, deletedItem.GetItemType(), deleteEventToRollback.ChangeTime, "");
				}
				else
				{
					string text = string.Format("Error: Item can't be found in recycle bin. (ItemId: {0}, ItemUrl: {1})!", deleteEventToRollback.ItemId, deleteEventToRollback.ItemUrl);
					ULS.SendTraceTag(24420743U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text);
					spdocumentLibraryRollBackDeleteEvent = new SPDocumentLibraryRollBackDeleteEvent(deleteEventToRollback.ItemId, deleteEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, (deletedItem != null) ? deletedItem.GetItemType() : SPDocumentLibraryRestoreItemType.None, deleteEventToRollback.ChangeTime, "Item Not Found in Recycle Bin");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24420744U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, ex.ToString());
				spdocumentLibraryRollBackDeleteEvent = new SPDocumentLibraryRollBackDeleteEvent(deleteEventToRollback.ItemId, deleteEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, (deletedItem != null) ? deletedItem.GetItemType() : SPDocumentLibraryRestoreItemType.None, deleteEventToRollback.ChangeTime, ex.Message);
			}
			return spdocumentLibraryRollBackDeleteEvent;
		}

		// Token: 0x06014D0E RID: 85262 RVA: 0x00807D6C File Offset: 0x00805F6C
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
					ULS.SendTraceTag(24420746U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The file is checked out and can not be reverted to a previous definition (FileName: {0}, FileId: {1}).", new object[] { file.Name, file.UniqueId });
					return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.FileCheckedOut, updateEventToRollback.ChangeTime, "");
				}
				if (versions.Count == 0)
				{
					ULS.SendTraceTag(24420747U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No file verions available(FileName:{0}, FileId: {1}).", new object[] { file.Name, file.UniqueId });
					return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.NoVersionFound, updateEventToRollback.ChangeTime, "");
				}
				SPFileVersion spfileVersion = null;
				for (int i = versions.Count - 1; i >= 0; i--)
				{
					SPFileVersion spfileVersion2 = versions[i];
					DateTime dateTime = spfileVersion2.Created;
					if (spfileVersion2.Properties["vti_TimeOfLastCobaltVersionCreation"] != null)
					{
						dateTime = (DateTime)spfileVersion2.Properties["vti_TimeOfLastCobaltVersionCreation"];
					}
					if (dateTime < dateTimeUtcToRestore)
					{
						spfileVersion = spfileVersion2;
						break;
					}
				}
				if (spfileVersion == null)
				{
					ULS.SendTraceTag(24420748U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "No file versions found before {0} (FileName:{1}, FileId: {2}).", new object[]
					{
						dateTimeUtcToRestore.ToString(CultureInfo.InvariantCulture),
						file.Name,
						file.UniqueId
					});
					return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.NoVersionFound, updateEventToRollback.ChangeTime, "");
				}
				try
				{
					versions.RestoreByID(spfileVersion.ID);
					return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Succeeded, updateEventToRollback.ChangeTime, "");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24420749U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "File (FileName: {0}, FileId: {1}) failed to restore(recoveryVersionID: {2}): {3}", new object[]
					{
						file.Name,
						file.UniqueId.ToString(),
						spfileVersion.ID,
						ex.ToString()
					});
					return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, updateEventToRollback.ChangeTime, ex.Message);
				}
			}
			ULS.SendTraceTag(24420750U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Unsupported file type for restoring udpate.(ItemId: {0}, ItemName: <name>{1}</name>)!", new object[] { item.ID, item.Name });
			return new SPDocumentLibraryRollBackUpdateEvent(updateEventToRollback.ItemId, updateEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, updateEventToRollback.ChangeTime, "Update restore only support files.");
		}

		// Token: 0x06014D0F RID: 85263 RVA: 0x00808068 File Offset: 0x00806268
		private static SPDocumentLibraryRollbackAddEvent RollbackAddEvent(SPListItem item, SPDocumentLibraryRollbackAddEvent addEventToRollback)
		{
			if (item == null)
			{
				return new SPDocumentLibraryRollbackAddEvent(addEventToRollback.ItemId, addEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Noop, addEventToRollback.ChangeTime, "Item Not Found!");
			}
			SPDocumentLibraryRollbackAddEvent spdocumentLibraryRollbackAddEvent;
			try
			{
				if (item.File != null && item.File.Exists)
				{
					item.File.Recycle();
					spdocumentLibraryRollbackAddEvent = new SPDocumentLibraryRollbackAddEvent(addEventToRollback.ItemId, addEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Succeeded, addEventToRollback.ChangeTime, "");
				}
				else if (item.Folder != null && item.Folder.Exists)
				{
					item.Folder.Recycle();
					spdocumentLibraryRollbackAddEvent = new SPDocumentLibraryRollbackAddEvent(addEventToRollback.ItemId, addEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Succeeded, addEventToRollback.ChangeTime, "");
				}
				else
				{
					ULS.SendTraceTag(24420752U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Item must be File/Folder(ItemId: {0}, ItemName: <name>{1}</name>)!", new object[] { item.ID, item.Name });
					spdocumentLibraryRollbackAddEvent = new SPDocumentLibraryRollbackAddEvent(addEventToRollback.ItemId, addEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, addEventToRollback.ChangeTime, "Item Not Supported: Item must be file or folder.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24420753U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ERROR: Item restore  failed (ActionType: Add, ItemId: {0}, ItemName: <name>{1}</name>, Exception: {2})!", new object[]
				{
					item.ID,
					item.Name,
					ex.ToString()
				});
				spdocumentLibraryRollbackAddEvent = new SPDocumentLibraryRollbackAddEvent(addEventToRollback.ItemId, addEventToRollback.ItemUrl, SPDocumentLibraryRestoreStatus.Failed, addEventToRollback.ChangeTime, ex.Message);
			}
			return spdocumentLibraryRollbackAddEvent;
		}

		// Token: 0x06014D10 RID: 85264 RVA: 0x008081E4 File Offset: 0x008063E4
		private static SPDocumentLibraryRollBackRenameEvent RollbackRenameEvent(SPList docLib, SPListItem item, SPDocumentLibraryRollBackRenameEvent renameEventToRollback)
		{
			if (item == null)
			{
				return new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Failed, renameEventToRollback.ChangeTime, "Item Not Found!");
			}
			SPResourcePath previousItemUrl = SPDocumentLibraryRestoreUtility.GetPreviousItemUrl(docLib, renameEventToRollback);
			if (SPResourcePath.EmptyPath.Equals(previousItemUrl))
			{
				ULS.SendTraceTag(24420755U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ERROR: Rollback rename action failed (ItemId: {0}, ItemUrl: {1}, Exception: {2}", new object[] { renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, "InvalidPreviouseItemUrl" });
				throw new Exception("InvalidPreviouseItemUrl");
			}
			if (item.Url.Equals(previousItemUrl.DecodedUrl))
			{
				return new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Noop, renameEventToRollback.ChangeTime, "");
			}
			SPDocumentLibraryRollBackRenameEvent spdocumentLibraryRollBackRenameEvent;
			try
			{
				if (item.File != null && item.File.Exists)
				{
					item.File.MoveTo(previousItemUrl, SPMoveOperations.None);
					spdocumentLibraryRollBackRenameEvent = new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Succeeded, renameEventToRollback.ChangeTime, "");
				}
				else if (item.Folder != null && item.Folder.Exists)
				{
					item.Folder.MoveTo(previousItemUrl);
					spdocumentLibraryRollBackRenameEvent = new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Succeeded, renameEventToRollback.ChangeTime, "");
				}
				else
				{
					ULS.SendTraceTag(24420756U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Item must be File/Folder(ItemId: {0}, ItemName: <name>{1}</name>)!", new object[] { renameEventToRollback.ItemId, renameEventToRollback.ItemUrl });
					spdocumentLibraryRollBackRenameEvent = new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Failed, renameEventToRollback.ChangeTime, "Item Not Supported: Item must be file or folder.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24420757U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ERROR: Rollback rename action failed (ItemId: {0}, ItemUrl: {1}, Exception: {2}", new object[]
				{
					renameEventToRollback.ItemId,
					renameEventToRollback.ItemUrl,
					ex.ToString()
				});
				spdocumentLibraryRollBackRenameEvent = new SPDocumentLibraryRollBackRenameEvent(renameEventToRollback.ItemId, renameEventToRollback.ItemUrl, renameEventToRollback.PreviousItemName, renameEventToRollback.PreviousParentId, SPDocumentLibraryRestoreStatus.Failed, renameEventToRollback.ChangeTime, ex.Message);
			}
			return spdocumentLibraryRollBackRenameEvent;
		}

		// Token: 0x06014D11 RID: 85265 RVA: 0x0080844C File Offset: 0x0080664C
		private static bool IsOneNoteItem(SPListItem item)
		{
			return item != null && ("OneNote.Notebook".Equals(item.ProgId) || (!string.IsNullOrEmpty(item.Name) && SPDocumentLibraryRestoreUtility.OneNoteExts.Contains(Path.GetExtension(item.Name))));
		}

		// Token: 0x06014D12 RID: 85266 RVA: 0x0080849C File Offset: 0x0080669C
		private static SPDocumentLibraryRestoreUtility.DeletedItem GetDeletedItembyItemId(SPList list, int itemId)
		{
			SPSite site = list.ParentWeb.Site;
			SqlSession sqlSession = site.ContentDatabase.SqlSession;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetDeleteTransactionIdByItemId(new Guid?(site.ID), new Guid?(list.ID), new int?(itemId)))
			{
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, true))
				{
					if (sqlDataReader.Read())
					{
						return new SPDocumentLibraryRestoreUtility.DeletedItem(sqlDataReader.GetGuid(0), Convert.ToInt32(sqlDataReader.GetByte(1)));
					}
				}
			}
			return null;
		}

		// Token: 0x0400D890 RID: 55440
		private const int InvalidChangeNumber = -1;

		// Token: 0x0400D891 RID: 55441
		private const int ErrorMarginInDays = 2;

		// Token: 0x0400D892 RID: 55442
		private const int CoalesceEngineVersion = 1;

		// Token: 0x0400D893 RID: 55443
		private const double ZeroPercentage = 0.0;

		// Token: 0x0400D894 RID: 55444
		private const double HundredPercent = 100.0;

		// Token: 0x0400D895 RID: 55445
		private const int RestoreProgressionUpdateThreshold = 100;

		// Token: 0x0400D896 RID: 55446
		private const int RestoreLogUpdateThreshold = 1000;

		// Token: 0x0400D897 RID: 55447
		internal const string RestoreRecordKey = "vti_restoreRecord";

		// Token: 0x0400D898 RID: 55448
		internal const string CurrentLockedRestoreWorkItemIdKey = "vti_currentLockedRestoreWorkItemId";

		// Token: 0x0400D899 RID: 55449
		internal const string OneNoteProgId = "OneNote.Notebook";

		// Token: 0x0400D89A RID: 55450
		internal static readonly HashSet<string> OneNoteExts = new HashSet<string>(new string[] { ".one", ".onetoc2", ".onetmp" }, StringComparer.InvariantCultureIgnoreCase);

		// Token: 0x02002124 RID: 8484
		private class DeletedItem
		{
			// Token: 0x170063DD RID: 25565
			// (get) Token: 0x06014D15 RID: 85269 RVA: 0x00808594 File Offset: 0x00806794
			// (set) Token: 0x06014D16 RID: 85270 RVA: 0x0080859C File Offset: 0x0080679C
			public Guid DeleteTranscationId { get; private set; }

			// Token: 0x170063DE RID: 25566
			// (get) Token: 0x06014D17 RID: 85271 RVA: 0x008085A5 File Offset: 0x008067A5
			// (set) Token: 0x06014D18 RID: 85272 RVA: 0x008085AD File Offset: 0x008067AD
			public int Type { get; private set; }

			// Token: 0x06014D19 RID: 85273 RVA: 0x008085B6 File Offset: 0x008067B6
			public DeletedItem(Guid dti, int type)
			{
				this.DeleteTranscationId = dti;
				this.Type = type;
			}

			// Token: 0x06014D1A RID: 85274 RVA: 0x008085CC File Offset: 0x008067CC
			public SPDocumentLibraryRestoreItemType GetItemType()
			{
				if (this.Type == 5)
				{
					return SPDocumentLibraryRestoreItemType.Folder;
				}
				if (this.Type == 1)
				{
					return SPDocumentLibraryRestoreItemType.File;
				}
				ULS.SendTraceTag(24420758U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ERROR: Unsupported deleted item type (DTI: {0}, Type: {1}", new object[] { this.DeleteTranscationId, this.Type });
				return SPDocumentLibraryRestoreItemType.None;
			}

			// Token: 0x0400D89B RID: 55451
			private const int Folder = 5;

			// Token: 0x0400D89C RID: 55452
			private const int File = 1;
		}

		// Token: 0x02002125 RID: 8485
		private class SPParsedChangeCollection
		{
			// Token: 0x170063DF RID: 25567
			// (get) Token: 0x06014D1B RID: 85275 RVA: 0x0080862A File Offset: 0x0080682A
			// (set) Token: 0x06014D1C RID: 85276 RVA: 0x00808632 File Offset: 0x00806832
			public bool IsCapacityExceeded { get; private set; }

			// Token: 0x170063E0 RID: 25568
			// (get) Token: 0x06014D1D RID: 85277 RVA: 0x0080863B File Offset: 0x0080683B
			// (set) Token: 0x06014D1E RID: 85278 RVA: 0x00808643 File Offset: 0x00806843
			public List<SPChangeItem> RetrievedSPchanges { get; private set; }

			// Token: 0x170063E1 RID: 25569
			// (get) Token: 0x06014D1F RID: 85279 RVA: 0x0080864C File Offset: 0x0080684C
			// (set) Token: 0x06014D20 RID: 85280 RVA: 0x00808654 File Offset: 0x00806854
			public HashSet<int> AddedItemIds { get; private set; }

			// Token: 0x170063E2 RID: 25570
			// (get) Token: 0x06014D21 RID: 85281 RVA: 0x0080865D File Offset: 0x0080685D
			// (set) Token: 0x06014D22 RID: 85282 RVA: 0x00808665 File Offset: 0x00806865
			public Dictionary<int, long> UpdatedItemIdWithMaxChangeNumber { get; private set; }

			// Token: 0x06014D23 RID: 85283 RVA: 0x0080866E File Offset: 0x0080686E
			private SPParsedChangeCollection(List<SPChangeItem> retrievedSPchanges, HashSet<int> addedItemIds, Dictionary<int, long> updatedItemIdWithMaxChangeNumber, bool isCapacityExceeded)
			{
				this.RetrievedSPchanges = retrievedSPchanges;
				this.AddedItemIds = addedItemIds;
				this.UpdatedItemIdWithMaxChangeNumber = updatedItemIdWithMaxChangeNumber;
				this.IsCapacityExceeded = isCapacityExceeded;
			}

			// Token: 0x06014D24 RID: 85284 RVA: 0x00808694 File Offset: 0x00806894
			public static SPDocumentLibraryRestoreUtility.SPParsedChangeCollection GetParsedChangeCollection(SPList docLib, SPChangeToken startToken, SPChangeToken endToken)
			{
				List<SPChangeItem> list = new List<SPChangeItem>();
				bool flag = false;
				SPChangeQuery spchangeQuery = new SPChangeQuery(false, false)
				{
					Item = true,
					Add = true,
					Delete = true,
					Rename = true,
					Update = true,
					ChangeTokenEnd = endToken,
					IgnoreStartTokenNotFoundError = true,
					LatestFirst = true
				};
				SPChangeToken spchangeToken = startToken;
				for (int i = 0; i < 5; i++)
				{
					spchangeQuery.ChangeTokenStart = spchangeToken;
					if (i == 4)
					{
						spchangeQuery.FetchLimit = 1001L;
					}
					else
					{
						spchangeQuery.FetchLimit = 1000L;
					}
					SPChangeCollection changes = docLib.GetChanges(spchangeQuery);
					SPDocumentLibraryRestoreUtility.SPParsedChangeCollection.CopySPchangeCollection(list, changes);
					spchangeToken = changes.LastChangeToken;
					if (changes.Count > 1000)
					{
						flag = true;
					}
					else if (changes.Count < 1000)
					{
						break;
					}
				}
				HashSet<int> hashSet = new HashSet<int>();
				Dictionary<int, long> dictionary = new Dictionary<int, long>();
				for (int j = list.Count - 1; j >= 0; j--)
				{
					SPChangeItem spchangeItem = list[j];
					if (spchangeItem.ChangeType == SPChangeType.Add)
					{
						hashSet.Add(spchangeItem.Id);
					}
					else if (spchangeItem.ChangeType == SPChangeType.Update && !hashSet.Contains(spchangeItem.Id))
					{
						dictionary[spchangeItem.Id] = spchangeItem.ChangeNumber;
					}
				}
				return new SPDocumentLibraryRestoreUtility.SPParsedChangeCollection(list, hashSet, dictionary, flag);
			}

			// Token: 0x06014D25 RID: 85285 RVA: 0x008087EC File Offset: 0x008069EC
			private static void CopySPchangeCollection(List<SPChangeItem> target, SPChangeCollection from)
			{
				int num = ((from.Count > 1000) ? 1000 : from.Count);
				for (int i = 0; i < num; i++)
				{
					SPChangeItem spchangeItem = from[i] as SPChangeItem;
					target.Add(spchangeItem);
				}
			}

			// Token: 0x06014D26 RID: 85286 RVA: 0x00808834 File Offset: 0x00806A34
			public bool ShouldHandleUpdatedItem(SPChangeItem changeItem)
			{
				if (this.AddedItemIds.Contains(changeItem.Id))
				{
					return false;
				}
				long num = -1L;
				this.UpdatedItemIdWithMaxChangeNumber.TryGetValue(changeItem.Id, out num);
				return changeItem.ChangeNumber == num;
			}

			// Token: 0x0400D89F RID: 55455
			private const int MaxItemsPerBatch = 1000;

			// Token: 0x0400D8A0 RID: 55456
			private const int MaxBatchSize = 5;
		}

		// Token: 0x02002126 RID: 8486
		public class SPDocumentLibraryRollbackTypes
		{
			// Token: 0x170063E3 RID: 25571
			// (get) Token: 0x06014D27 RID: 85287 RVA: 0x00808879 File Offset: 0x00806A79
			// (set) Token: 0x06014D28 RID: 85288 RVA: 0x00808881 File Offset: 0x00806A81
			public bool Add { get; set; }

			// Token: 0x170063E4 RID: 25572
			// (get) Token: 0x06014D29 RID: 85289 RVA: 0x0080888A File Offset: 0x00806A8A
			// (set) Token: 0x06014D2A RID: 85290 RVA: 0x00808892 File Offset: 0x00806A92
			public bool Rename { get; set; }

			// Token: 0x170063E5 RID: 25573
			// (get) Token: 0x06014D2B RID: 85291 RVA: 0x0080889B File Offset: 0x00806A9B
			// (set) Token: 0x06014D2C RID: 85292 RVA: 0x008088A3 File Offset: 0x00806AA3
			public bool Remove { get; set; }

			// Token: 0x170063E6 RID: 25574
			// (get) Token: 0x06014D2D RID: 85293 RVA: 0x008088AC File Offset: 0x00806AAC
			// (set) Token: 0x06014D2E RID: 85294 RVA: 0x008088B4 File Offset: 0x00806AB4
			public bool Update { get; set; }

			// Token: 0x06014D2F RID: 85295 RVA: 0x008088BD File Offset: 0x00806ABD
			public SPDocumentLibraryRollbackTypes()
			{
				this.Add = false;
				this.Rename = false;
				this.Remove = false;
				this.Update = false;
			}
		}
	}
}
