using Cobalt.Base;

namespace Cobalt;

public abstract class StreamFdaGraph : CellGraph
{
	public new class Config : CellGraph.Config
	{
		public ulong ObjectBatchSize { get; set; }

		public bool SingleUseOnFailure
		{
			get
			{
				return base.OpportunisticallyReserveIds;
			}
			set
			{
				base.OpportunisticallyReserveIds = value;
			}
		}

		public Config()
		{
			ObjectBatchSize = 1048576uL;
		}
	}

	private readonly Config _config;

	public StreamFdaRootCell RootCell => base.Root.GetRootCell(RootId.Default, RootCellId, (CellGraph cellGraph, CellId cellId) => CreateRootCell(RootCellId, _config.ObjectBatchSize), expectSingleRoot: true);

	protected abstract CellId RootCellId { get; }

	protected StreamFdaGraph(ICobaltGraphEndpoint endpoint, ArrayGuid fdaSchemaId, FilePartitionId partitionId, Config config = null)
		: base(endpoint, fdaSchemaId, new Error(ErrorValue.FdaSchemaInvalid), config, newGraph: false, partitionId)
	{
		_config = config ?? new Config();
	}

	protected StreamFdaGraph(ICobaltGraphEndpoint endpoint, ArrayGuid fdaSchemaId, Config config = null)
		: this(endpoint, fdaSchemaId, FilePartitionId.Content, config)
	{
	}

	protected StreamFdaGraph(DataElementGraph dataElementGraph, ArrayGuid fdaSchemaId, Config config = null)
		: base(dataElementGraph, fdaSchemaId, new Error(ErrorValue.FdaSchemaInvalid), config)
	{
		_config = config ?? new Config();
	}

	protected override CellNode OnInstantiateRootCell(RootAndCellId rootAndCellId)
	{
		if (rootAndCellId.RootId != RootId.Default || rootAndCellId.CellId != RootCellId)
		{
			throw new ErrorExceptionTag(23660435u, ErrorValue.FdaSchemaInvalid);
		}
		return CreateRootCell(RootCellId, _config.ObjectBatchSize);
	}

	protected abstract StreamFdaRootCell CreateRootCell(CellId cellId, ulong objectBatchSize);
}
