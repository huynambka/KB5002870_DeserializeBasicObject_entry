using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class DocIdHandler : SPItemEventReceiver
{
	internal static bool AssignDocIdsToFolderItems(SPListItem item)
	{
		if (item == null)
		{
			return false;
		}
		if ((item.Folder != null && item.Properties["docset_LastRefresh"] != null) || DocumentId.DocIdEventReceiverCheck(item, null))
		{
			return DocumentId.AssignDocId(item);
		}
		return false;
	}

	private void AddScopedWorkItemForFolder(SPSite site, Guid webId, Guid listId, Guid folderItemId)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ScopedDocIdWorkItemPayload scopedRequestPayload = new ScopedDocIdWorkItemPayload
		{
			WebId = webId,
			ListId = listId,
			ListItemId = folderItemId
		};
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					DocIdWorkitem.StartScopedWorkItem(site, scopedRequestPayload);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(573068295u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Unexpected, "AssignDocIdsToFolderItems: AddScopedWorkItemForFolder failed with exception: {0}", ex);
			throw new SPException(SPResource.GetString("GenericUnexpectedError", new object[0]), ex);
		}
	}

	public override void ItemAdded(SPItemEventProperties properties)
	{
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		ItemChangedInternal(properties, fOverwrite: true);
		if (!properties.Web.IncludeStorageMetrics)
		{
			properties.Web.IncludeStorageMetrics = true;
		}
		SPListItem folderItem = properties.ListItem;
		SPSite currentSite = properties.Site;
		if (folderItem == null || properties.IsMoveOperation || !(properties.BeforePath != (SPResourcePath)null) || !(properties.AfterPath != (SPResourcePath)null) || !(properties.BeforePath.DecodedUrl != string.Empty) || folderItem.Folder == null)
		{
			return;
		}
		ULS.SendTraceTag(573068294u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "AssignDocIdsToFolderItems: Assigning DocId to folder items for site: {0} folder: {1}", folderItem.Web.Path, folderItem.Path);
		SPFolder folder = properties.Web.GetFolder(properties.BeforePath);
		ULS.SendTraceTag(573068293u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "AssignDocIdsToFolderItems: Folderitem totalcount: {0}", folder.StorageMetrics.TotalFileCount);
		if (folder.StorageMetrics.TotalFileCount > 1000)
		{
			AddScopedWorkItemForFolder(currentSite, properties.Web.ID, folderItem.ParentList.ID, folderItem.UniqueId);
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("DocumentId: AssignDocIdsToFolderItems", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter()
		});
		try
		{
			int itemsFailed = 0;
			int itemsProcessed = 0;
			int itemsAssigned = 0;
			ContentIterator ci = new ContentIterator();
			ci.ProcessItemsInFolder(folderItem.ParentList, folderItem.Folder, fRecursive: true, fIncludeFolderItems: true, delegate(SPListItem item)
			{
				if (itemsProcessed > 1000)
				{
					ULS.SendTraceTag(573068292u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "AssignDocIdsToFolderItems: Item count exceeded threshlod limit scheduling workitem for folder: {0}", folderItem.Path);
					AddScopedWorkItemForFolder(currentSite, properties.Web.ID, folderItem.ParentList.ID, folderItem.UniqueId);
					ci.Cancel = true;
				}
				else
				{
					if (AssignDocIdsToFolderItems(item))
					{
						itemsAssigned++;
					}
					itemsProcessed++;
				}
			}, delegate(SPListItem item, Exception ex)
			{
				itemsFailed++;
				if (itemsFailed == 1)
				{
					ULS.SendTraceTag(573068291u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "AssignDocIdsToFolderItems exception processing item: site {0}, web {1}, list {2}, item {3}: {4}", currentSite.Url, properties.Web.Url, folderItem.ParentList.Title, item.Path, ex);
				}
				return false;
			});
			ULS.SendTraceTag(573068290u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "AssignDocIdsToFolderItems total items processed: {0} assigned: {1} failed: {2}", itemsProcessed, itemsAssigned, itemsFailed);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		ItemChangedInternal(properties, fOverwrite: false);
	}

	public override void ItemCheckedIn(SPItemEventProperties properties)
	{
		ItemChangedInternal(properties, fOverwrite: false);
	}

	public override void ItemUncheckedOut(SPItemEventProperties properties)
	{
		ItemChangedInternal(properties, fOverwrite: false);
	}

	private static void ItemChangedInternal(SPItemEventProperties properties, bool fOverwrite)
	{
		DocumentId.ItemChangedInternal(properties, fOverwrite);
	}
}
