namespace Microsoft.SharePoint.FileSync;

internal interface ISyncResourcePointer
{
	SPListItem GetItemFromList(SPList list, ISyncView view);

	bool IsResourcePtrRootFolder(SPList list);
}
