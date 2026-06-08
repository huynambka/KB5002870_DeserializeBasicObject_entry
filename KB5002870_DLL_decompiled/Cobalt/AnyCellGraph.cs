using Cobalt.Base;

namespace Cobalt;

public class AnyCellGraph : CellGraph
{
	public class AnyCellNode : CellNode
	{
		public AnyCellNode(CellId cellId)
			: base(cellId)
		{
		}

		public override ObjectNode OnCreateChildNodeForLoad(ObjectNode parent, ObjectId childObjectId, ObjectLoadState objectLoadState)
		{
			return new AnyObjectNode(childObjectId);
		}
	}

	public class AnyObjectNode : BinaryObjectNode
	{
		public AnyObjectNode(ObjectId objectId)
			: base(objectId)
		{
		}

		public override CellNode OnCreateChildCellForLoad(CellId childCellId)
		{
			return new AnyCellNode(childCellId);
		}
	}

	public AnyCellGraph(ICobaltGraphEndpoint endpoint, ArrayGuid? requiredSchema, Error schemaError, Config config = null, FilePartitionId? filePartitionId = null)
		: base(endpoint, requiredSchema, schemaError, config, newGraph: false, filePartitionId)
	{
	}

	public AnyCellGraph(DataElementGraph graph, ArrayGuid? requiredSchema, Error schemaError, Config config = null)
		: base(graph, requiredSchema, schemaError, config)
	{
	}

	protected override CellNode OnInstantiateRootCell(RootAndCellId rootAndCellId)
	{
		return new AnyCellNode(rootAndCellId.CellId);
	}
}
