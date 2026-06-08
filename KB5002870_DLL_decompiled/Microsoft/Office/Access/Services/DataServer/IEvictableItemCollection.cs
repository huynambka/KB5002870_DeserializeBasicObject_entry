namespace Microsoft.Office.Access.Services.DataServer;

internal interface IEvictableItemCollection
{
	bool SyncRemoveItem(EvictableItem item);

	void SyncAddStaleChild(EvictableItem item);

	void SyncRemoveStaleChild(EvictableItem item);
}
