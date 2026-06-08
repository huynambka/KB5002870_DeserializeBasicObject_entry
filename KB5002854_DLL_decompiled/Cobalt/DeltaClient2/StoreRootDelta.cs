using System.Collections.Generic;

namespace Cobalt.DeltaClient2;

public class StoreRootDelta
{
	public StoreRoot Update { get; private set; }

	public StoreRoot Previous { get; private set; }

	public StoreRootDelta(StoreRoot update, StoreRoot previous)
	{
		Update = update;
		Previous = previous;
	}

	public void GetAsDataElementsForPut(CellStorageUpdate cellStorageUpdate)
	{
		StorageManifest.Builder builder = new StorageManifest.Builder();
		builder.SchemaId = Update.SchemaId;
		StorageManifest.Builder builder2 = builder;
		foreach (KeyValuePair<RootId, CellId> rootCell in Update.RootCells)
		{
			builder2.RootCells.Add(rootCell.Key, rootCell.Value);
		}
		StorageManifest storageManifest = builder2.FinishBuild();
		if (Previous != null)
		{
			StorageManifest.Builder builder3 = new StorageManifest.Builder();
			builder3.SchemaId = Previous.SchemaId;
			StorageManifest.Builder builder4 = builder3;
			foreach (KeyValuePair<RootId, CellId> rootCell2 in Previous.RootCells)
			{
				builder4.RootCells.Add(rootCell2.Key, rootCell2.Value);
			}
			StorageManifest storageManifest2 = builder4.FinishBuild();
			cellStorageUpdate.DataElements.AddDataElements(storageManifest2);
			cellStorageUpdate.StorageIndexBuilderExpected.AddEntry(IndexEntry.ForRoot(new DataElementGraphNodeId(storageManifest2.Id)));
		}
		else
		{
			cellStorageUpdate.StorageIndexBuilderExpected.AddEntry(IndexEntry.ForRoot(DataElementGraphNodeId.Nil));
		}
		cellStorageUpdate.DataElements.AddDataElements(storageManifest);
		cellStorageUpdate.StorageIndexBuilder.AddEntry(IndexEntry.ForRoot(new DataElementGraphNodeId(storageManifest.Id)));
	}
}
