using System;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public class PackagingFdaHandler : FdaHandler
{
	private readonly PackagingFda _packagingFda;

	public override ArrayGuid? LastObservedSchemaId => _packagingFda.LastObservedSchemaId;

	public override bool DataHashingEnabled => false;

	public PackagingFdaHandler(CobaltEndpoint endpoint, Action<ArrayGuid> onObservedSchemaId, CobaltFilePartition.FileDataExclusion fileDataExclusion)
	{
		_packagingFda = new PackagingFda(endpoint, onObservedSchemaId, fileDataExclusion);
	}

	public override bool GetStream(ExtendedGuid streamId, out Bytes bytes)
	{
		if (streamId != GenericFda.ContentStreamId)
		{
			throw new NotSupportedException("The packaging fda only supports the main content stream");
		}
		try
		{
			bytes = _packagingFda.GetStream();
			bytes.EnsureConnected();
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
		if (streamId != GenericFda.ContentStreamId)
		{
			throw new NotSupportedException("The packaging fda only supports the main content stream");
		}
		_packagingFda.PutStream(source);
		metrics = null;
	}

	public override void SetStream(ExtendedGuid streamId, Bytes source, out Metrics metrics)
	{
		if (streamId != GenericFda.ContentStreamId)
		{
			throw new NotSupportedException("The packaging fda only supports the main content stream");
		}
		_packagingFda.PutStream(source);
		metrics = null;
	}

	public override void CommitChanges(ExtendedCoherencyMode extendedCoherencyMode)
	{
	}

	public override byte[] GetDataHashForCommittedGraph(out bool success, DataHashComputeOption dataHashCompute)
	{
		throw new NotImplementedException();
	}
}
