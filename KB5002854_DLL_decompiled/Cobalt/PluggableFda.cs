using Cobalt.Base;

namespace Cobalt;

public class PluggableFda : StreamFda
{
	public class SingleStream : StreamFdaSingleStream
	{
		public SingleStream(ICobaltGraphEndpoint endpoint, Config config = null)
			: base(new PluggableFda(endpoint, config))
		{
		}

		public SingleStream(ICobaltGraphEndpoint endpoint, FilePartitionId partitionId, Config config = null)
			: base(new PluggableFda(endpoint, partitionId, config))
		{
		}

		public SingleStream(ICobaltGraphEndpoint endpoint, ExtendedGuid streamId, Config config = null)
			: base(new PluggableFda(endpoint, config), streamId)
		{
		}

		public SingleStream(ICobaltGraphEndpoint endpoint, FilePartitionId partitionId, ExtendedGuid streamId, Config config = null)
			: base(new PluggableFda(endpoint, partitionId, config), streamId)
		{
		}
	}

	public class PluggableFdaGraph : StreamFdaGraph
	{
		protected override CellId RootCellId => new CellId(StaticGuids.PluggableFdaRootCell1, StaticGuids.PluggableFdaRootCell2);

		public PluggableFdaGraph(ICobaltGraphEndpoint endpoint, FilePartitionId partitionId, Config config = null)
			: base(endpoint, StaticGuids.PluggableSchemaId, partitionId, config)
		{
		}

		public PluggableFdaGraph(ICobaltGraphEndpoint endpoint, Config config = null)
			: base(endpoint, StaticGuids.PluggableSchemaId, config)
		{
		}

		public PluggableFdaGraph(DataElementGraph dataElementGraph, Config config = null)
			: base(dataElementGraph, StaticGuids.PluggableSchemaId, config)
		{
		}

		protected override StreamFdaRootCell CreateRootCell(CellId cellId, ulong objectBatchSize)
		{
			return new PluggableFdaRootCell(cellId, objectBatchSize);
		}
	}

	public class PluggableFdaRootCell : StreamFdaRootCell
	{
		private static readonly ClassIdTable OurClassIdTable = new ClassIdTable { 
		{
			typeof(PluggableSchemaRootObjectNode),
			1uL
		} };

		public override ClassIdTable OnDefineClassIdTable => OurClassIdTable;

		public PluggableFdaRootCell(CellId cellId, ulong objectBatchSize)
			: base(cellId, objectBatchSize)
		{
		}

		public override ObjectNode OnCreateChildNodeForLoad(ObjectNode parent, ObjectId childObjectId, ObjectLoadState objectLoadState)
		{
			return new PluggableSchemaRootObjectNode(childObjectId);
		}

		public override IStreamObjectRoot GetRootCreateIfNotExist(RootId rootId)
		{
			return GetRootObjectCreateIfNotFound<PluggableSchemaRootObjectNode>(rootId, expectSingleRoot: false);
		}
	}

	public override ArrayGuid SchemaId => StaticGuids.PluggableSchemaId;

	public PluggableFda(ICobaltGraphEndpoint endpoint, FilePartitionId filePartitionId, Config config = null)
		: base(new PluggableFdaGraph(endpoint, filePartitionId, config), config)
	{
	}

	public PluggableFda(ICobaltGraphEndpoint endpoint, Config config = null)
		: this(endpoint, FilePartitionId.Content, config)
	{
	}

	public PluggableFda(DataElementGraph dataElementGraph, Config config = null)
		: base(new PluggableFdaGraph(dataElementGraph, config), config)
	{
	}
}
