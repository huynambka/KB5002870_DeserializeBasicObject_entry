using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint.IR;

namespace Microsoft.FileServices;

internal class TrackedItemProvider : ITrackedItemProvider
{
	internal const int NumberOfItemsToRead = 1000;

	private IIRStorageManager m_iRStorageManager;

	private readonly Drive m_drive;

	internal Guid SiteId { get; private set; }

	internal Guid WebId { get; private set; }

	private IIRStorageManager IIRStorageManager
	{
		get
		{
			if (m_iRStorageManager == null)
			{
				m_iRStorageManager = (IIRStorageManager)(object)IRStorageManager.GetSPIRStorageManager(ItemReferenceUtil.GetMySiteUrl());
			}
			return m_iRStorageManager;
		}
	}

	internal TrackedItemProvider(Drive drive)
	{
		m_drive = drive;
		if (m_drive != null)
		{
			SiteId = m_drive.Site.SiteId;
			WebId = m_drive.Web.ID;
		}
	}

	public FileSystemItem CreateItem(FileSystemItemInformation fileSystemItemInformation)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		if (fileSystemItemInformation.RemoteItem == null || fileSystemItemInformation.RemoteItem.SharepointIds == null || string.IsNullOrEmpty(fileSystemItemInformation.RemoteItem.SharepointIds.TenantId) || string.IsNullOrEmpty(fileSystemItemInformation.RemoteItem.SharepointIds.SiteId) || string.IsNullOrEmpty(fileSystemItemInformation.RemoteItem.SharepointIds.WebId) || string.IsNullOrEmpty(fileSystemItemInformation.RemoteItem.SharepointIds.ListId) || string.IsNullOrEmpty(fileSystemItemInformation.RemoteItem.SharepointIds.ListItemId) || !int.TryParse(fileSystemItemInformation.RemoteItem.SharepointIds.ListItemId, out var result))
		{
			MonitoringData trackedItemsCreateObjectMonitoringData = MonitoringDataProvider.TrackedItemsCreateObjectMonitoringData;
			string message = "TenantId, SiteId, WebId, ListId and ItemId are required for creating a tracked item";
			throw new BadArgumentFileServiceException(trackedItemsCreateObjectMonitoringData, exposeMessageToClient: true, isExpected: true, null, message);
		}
		IRReference val2;
		try
		{
			IRReference val = new IRReference();
			val.Title = fileSystemItemInformation.Name;
			val.OwnerTenantId = new Guid(fileSystemItemInformation.RemoteItem.SharepointIds.TenantId);
			val.RemoteItemSiteId = new Guid(fileSystemItemInformation.RemoteItem.SharepointIds.SiteId);
			val.RemoteItemWebId = new Guid(fileSystemItemInformation.RemoteItem.SharepointIds.WebId);
			val.RemoteItemListId = new Guid(fileSystemItemInformation.RemoteItem.SharepointIds.ListId);
			val.RemoteItemItemId = result;
			val2 = val;
		}
		catch (FormatException ex)
		{
			MonitoringData trackedItemsCreateObjectMonitoringData2 = MonitoringDataProvider.TrackedItemsCreateObjectMonitoringData;
			Exception innerException = ex;
			string message2 = string.Format(CultureInfo.CurrentCulture, "Invalid Id passed in. OwnerTenantId:{0}, remoteItemSiteId:{1}, remoteItemWebId:{2}, remoteItemListId:{3}, remoteItemItemId:{4}", fileSystemItemInformation.RemoteItem.SharepointIds.TenantId, fileSystemItemInformation.RemoteItem.SharepointIds.SiteId, fileSystemItemInformation.RemoteItem.SharepointIds.WebId, fileSystemItemInformation.RemoteItem.SharepointIds.ListId, fileSystemItemInformation.RemoteItem.SharepointIds.ListItemId);
			throw new BadArgumentFileServiceException(trackedItemsCreateObjectMonitoringData2, exposeMessageToClient: true, isExpected: true, innerException, message2);
		}
		IRReference currentItem = IIRStorageManager.ReferenceCreate(val2);
		return ConvertItemToFileSystemItem(currentItem);
	}

	public FileSystemItem UpdateItem(FileSystemItem currentItem, FileSystemItemInformation fileSystemItemInformation, string itemId)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		if (currentItem == null || string.IsNullOrEmpty(itemId))
		{
			throw new ItemNotFoundFileServiceException(MonitoringDataProvider.TrackedItemsUpdateObjectMonitoringData);
		}
		Guid referenceId = new Guid(itemId);
		if (fileSystemItemInformation.RemoteItem != null && fileSystemItemInformation.RemoteItem.SharepointIds != null && ((!string.IsNullOrEmpty(fileSystemItemInformation.RemoteItem.SharepointIds.ListItemId) && !currentItem.RemoteItemFacet.SharepointIds.ListItemId.Equals(fileSystemItemInformation.RemoteItem.SharepointIds.ListItemId, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(fileSystemItemInformation.RemoteItem.SharepointIds.SiteId) && !currentItem.RemoteItemFacet.SharepointIds.SiteId.Equals(fileSystemItemInformation.RemoteItem.SharepointIds.SiteId, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(fileSystemItemInformation.RemoteItem.SharepointIds.TenantId) && !currentItem.RemoteItemFacet.SharepointIds.TenantId.Equals(fileSystemItemInformation.RemoteItem.SharepointIds.TenantId, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(fileSystemItemInformation.RemoteItem.SharepointIds.WebId) && !currentItem.RemoteItemFacet.SharepointIds.WebId.Equals(fileSystemItemInformation.RemoteItem.SharepointIds.WebId, StringComparison.OrdinalIgnoreCase))))
		{
			throw new BadArgumentFileServiceException(MonitoringDataProvider.TrackedItemsUpdateObjectMonitoringData, exposeMessageToClient: false, isExpected: true, null, "Cannot update remote item id.");
		}
		if (!string.IsNullOrEmpty(fileSystemItemInformation.Name) && !fileSystemItemInformation.Name.Equals(currentItem.Name, StringComparison.Ordinal))
		{
			IRReference val = new IRReference();
			val.Title = fileSystemItemInformation.Name;
			val.ReferenceId = referenceId;
			IRReference val2 = val;
			IRReference currentItem2 = IIRStorageManager.ReferenceUpdate(val2);
			return ConvertItemToFileSystemItem(currentItem2);
		}
		return currentItem;
	}

	public FileSystemItem GetTrackedItem(string trackedItemId)
	{
		try
		{
			IRReference currentItem = IIRStorageManager.ReferenceRead(new Guid(trackedItemId));
			return ConvertItemToFileSystemItem(currentItem);
		}
		catch (FormatException ex)
		{
			MonitoringData trackedItemsGetByIdMonitoringData = MonitoringDataProvider.TrackedItemsGetByIdMonitoringData;
			Exception innerException = ex;
			throw new BadArgumentFileServiceException(trackedItemsGetByIdMonitoringData, exposeMessageToClient: true, isExpected: true, innerException, "Invalid id passed in for getting trackedItem.");
		}
	}

	public void DeleteItem(string trackedItemId)
	{
		try
		{
			IIRStorageManager.ReferenceDelete(new Guid(trackedItemId));
		}
		catch (FormatException ex)
		{
			MonitoringData trackedItemsDeleteObjectMonitoringData = MonitoringDataProvider.TrackedItemsDeleteObjectMonitoringData;
			Exception innerException = ex;
			throw new BadArgumentFileServiceException(trackedItemsDeleteObjectMonitoringData, exposeMessageToClient: true, isExpected: true, innerException, "Invalid id passed in for getting trackedItem.");
		}
	}

	public List<FileSystemItem> GetTrackedItems()
	{
		Collection<IRReference> collection = IIRStorageManager.ReferenceReadAllItems(0, 1000, (string)null, false, false, false, false);
		if (collection == null || !collection.Any())
		{
			return new List<FileSystemItem>();
		}
		return collection.Select((IRReference itemReference) => ConvertItemToFileSystemItem(itemReference)).ToList();
	}

	private FileSystemItem ConvertItemToFileSystemItem(IRReference currentItem)
	{
		DateTime createdDateTime = DateTime.SpecifyKind(currentItem.RemoteItemModifiedDateTime, DateTimeKind.Utc);
		DateTime lastModifiedDateTime = DateTime.SpecifyKind(currentItem.RemoteItemCreatedDateTime, DateTimeKind.Utc);
		FileSystemItem fileSystemItem = new FileSystemItem(null, currentItem.Title, (currentItem.RemoteItemListId != Guid.Empty) ? currentItem.RemoteItemListId.ToString() : null, (currentItem.RemoteItemWebId != Guid.Empty) ? currentItem.RemoteItemWebId.ToString() : null, (currentItem.RemoteItemSiteId != Guid.Empty) ? currentItem.RemoteItemSiteId.ToString() : null, (currentItem.RemoteItemItemUniqueId != Guid.Empty) ? currentItem.RemoteItemItemUniqueId.ToString() : null, currentItem.RemoteItemItemId.ToString(), (long)currentItem.RemoteItemSize, lastModifiedDateTime, createdDateTime, currentItem.RemoteItemProgId, null, null, null, null, null, null, null, null, null, null, null, isItemShared: false, isTrackedItem: true);
		try
		{
			SharedFacet sharedFacet = new SharedFacet();
			sharedFacet.SharedDateTime = currentItem.SWMSharedByDateTime;
			SharedFacet sharedFacet2 = sharedFacet;
			if (!string.IsNullOrEmpty(currentItem.SWMSharedById) || !string.IsNullOrEmpty(currentItem.SWMSharedByDisplayName))
			{
				sharedFacet2.SharedBy = new IdentitySet
				{
					User = new Identity
					{
						Id = currentItem.SWMSharedById,
						Name = currentItem.SWMSharedByDisplayName
					}
				};
			}
			fileSystemItem.SharedFacet = sharedFacet2;
			return fileSystemItem;
		}
		catch (Exception)
		{
			fileSystemItem.Dispose();
			throw;
		}
	}
}
