using System.Collections.Generic;

namespace Microsoft.FileServices;

internal interface ITrackedItemProvider
{
	FileSystemItem CreateItem(FileSystemItemInformation fileSystemItemInformation);

	FileSystemItem GetTrackedItem(string trackedItemId);

	FileSystemItem UpdateItem(FileSystemItem currentItem, FileSystemItemInformation fileSystemItemInformation, string itemId);

	void DeleteItem(string trackedItemId);

	List<FileSystemItem> GetTrackedItems();
}
