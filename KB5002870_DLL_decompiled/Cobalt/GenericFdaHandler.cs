using System;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public class GenericFdaHandler : FdaHandler
{
	private readonly GenericFda _genericFda;

	private readonly Action<ArrayGuid> _onObservedSchemaId;

	private readonly DataHashingMetrics _hashingMetrics;

	public override ArrayGuid? LastObservedSchemaId => GenericFda.SchemaId;

	public override bool DataHashingEnabled => _genericFda.DataHashingEnabled;

	public GenericFdaHandler(CobaltEndpoint endpoint, Action<ArrayGuid> onObservedSchemaId, bool singleUseOnFailure, bool dataHashingEnabled = false, DataHashingMetrics hashingMetrics = null, StreamStorageConfig streamStorageConfig = null)
	{
		streamStorageConfig = streamStorageConfig ?? StreamStorageConfig.Default;
		GenericFda.Config config = new GenericFda.Config
		{
			SingleUseOnFailure = singleUseOnFailure,
			ComputeDataHashes = dataHashingEnabled,
			ObjectBatchSize = streamStorageConfig.ReadPrefetchGranularityInBytes
		};
		_genericFda = new GenericFda(endpoint, config);
		_onObservedSchemaId = onObservedSchemaId;
		_hashingMetrics = hashingMetrics;
	}

	public override bool GetStream(ExtendedGuid streamId, out Bytes bytes)
	{
		try
		{
			bytes = _genericFda.GetStream(streamId, forceInitialChecks: true);
			SendLastObservedSchemaId();
			return true;
		}
		catch (ErrorException ex)
		{
			if (ex.Error.ErrorValue != ErrorValue.FdaSchemaInvalid)
			{
				throw;
			}
			bytes = null;
			return false;
		}
	}

	public override void SetStream(ExtendedGuid streamId, Atom source, out Metrics metrics)
	{
		_genericFda.GetStream(streamId).CopyFrom(source, out var metrics2);
		SendLastObservedSchemaId();
		metrics = metrics2;
	}

	public override void SetStream(ExtendedGuid streamId, Bytes source, out Metrics metrics)
	{
		_genericFda.GetStream(streamId).CopyFrom(source, out var metrics2);
		SendLastObservedSchemaId();
		metrics = metrics2;
	}

	public override void CommitChanges(ExtendedCoherencyMode extendedCoherencyMode)
	{
		_genericFda.CommitChanges(extendedCoherencyMode);
		SendLastObservedSchemaId();
	}

	public override byte[] GetDataHashForCommittedGraph(out bool success, DataHashComputeOption dataHashCompute)
	{
		return _genericFda.GetContentStream().GetDataHashForCommittedGraph(out success, dataHashCompute, _hashingMetrics);
	}

	private void SendLastObservedSchemaId()
	{
		if (_onObservedSchemaId != null)
		{
			_onObservedSchemaId(GenericFda.SchemaId);
		}
	}
}
