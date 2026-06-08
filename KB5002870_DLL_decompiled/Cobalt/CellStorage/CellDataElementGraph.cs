using Cobalt.Base;

namespace Cobalt.CellStorage;

public class CellDataElementGraph : DataElementGraphNew
{
	public StorageManifestNode StorageManifest
	{
		get
		{
			return (StorageManifestNode)base.Root;
		}
		set
		{
			base.Root = value;
		}
	}

	public ArrayGuid CellSchemaId
	{
		get
		{
			if (StorageManifest != null)
			{
				return StorageManifest.SchemaId;
			}
			return ArrayGuid.Empty;
		}
	}

	public bool AllowUnknownNodeTypes { get; set; }

	public override SchemaType TheSchemaType
	{
		get
		{
			if (CellSchemaId == CellStorageUsageConstants.GenericFdaSchemaId)
			{
				return SchemaType.GenericFda;
			}
			if (CellSchemaId == CellStorageUsageConstants.OneNoteCellSchemaId)
			{
				return SchemaType.OneNoteSection;
			}
			if (CellSchemaId == CellStorageUsageConstants.OneNoteSimulatorCellSchemaId)
			{
				return SchemaType.OneNoteSimulator;
			}
			return base.TheSchemaType;
		}
	}

	public CellDataElementGraph(DataElementGraphStore store, Config config = null)
		: base(store, config)
	{
	}

	public CellDataElementGraph(HostBlobStore store, Config config = null)
		: base(new DataElementGraphStoreInBlobs(store), config)
	{
	}

	public static IndexNode CreateIndexNode(DataElementGraphUpdate update, DataElementGraphNodeId id)
	{
		return id.IndexNodeType switch
		{
			IndexNodeType.RevisionId => new RevisionNode(id.AsIndexNodeId.AsRevisionId()), 
			IndexNodeType.CellId => new CellNodeX(id.AsIndexNodeId.AsCellId()), 
			IndexNodeType.Generic => new GenericIndexNode(update, id), 
			_ => throw new MissingCodeException(), 
		};
	}

	protected override bool IsValidRoot(DataElementGraphNode node)
	{
		return node is StorageManifestNode;
	}
}
