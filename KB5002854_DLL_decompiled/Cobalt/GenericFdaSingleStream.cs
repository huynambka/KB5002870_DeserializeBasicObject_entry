using Cobalt.AllMetrics;
using Cobalt.Base.IO;

namespace Cobalt;

public class GenericFdaSingleStream : Bytes
{
	private readonly GenericFda _genericFda;

	private readonly GenericFdaStream _bytes;

	public Knowledge CurrentKnowledgeState => _genericFda.CurrentKnowledgeState;

	public override bool CanRead => _bytes.CanRead;

	public override bool CanWrite => _bytes.CanWrite;

	public override long Length => _bytes.Length;

	public GenericFdaSingleStream(ICobaltGraphEndpoint cobaltEndpoint, GenericFda.Config config = null)
		: this(cobaltEndpoint, FilePartitionId.Content, config)
	{
	}

	public GenericFdaSingleStream(ICobaltGraphEndpoint cobaltEndpoint, FilePartitionId partitionId, GenericFda.Config config = null)
	{
		_genericFda = new GenericFda(cobaltEndpoint, partitionId, config);
		_bytes = _genericFda.GetStream(GenericFda.ContentStreamId);
	}

	public GenericFdaSingleStream(ICobaltGraphEndpoint cobaltEndpoint, ExtendedGuid streamId, GenericFda.Config config = null)
		: this(cobaltEndpoint, FilePartitionId.Content, streamId, config)
	{
	}

	public GenericFdaSingleStream(ICobaltGraphEndpoint cobaltEndpoint, FilePartitionId partitionId, ExtendedGuid streamId, GenericFda.Config config = null)
	{
		_genericFda = new GenericFda(cobaltEndpoint, partitionId, config);
		_bytes = _genericFda.GetStream(streamId);
	}

	public void CopyInto(Bytes data, out GenericFdaShreddingMetrics metrics)
	{
		_bytes.CopyFrom(data, out metrics);
	}

	public void CopyInto(Bytes data)
	{
		_bytes.CopyFrom(data, out var _);
	}

	public void CopyInto(Bytes data, out GenericFdaShreddingMetrics metrics, UnitOfChangeAnalysis.Config config)
	{
		_bytes.CopyFrom(data, out metrics, config);
	}

	public void CopyInto(Atom data, UnitOfChangeAnalysis.Config config = null)
	{
		_bytes.CopyFrom(data, out var _, config);
	}

	public void Refresh(bool onlyIfFirstTime = false)
	{
		_genericFda.Refresh(onlyIfFirstTime);
	}

	public void CommitChanges()
	{
		_genericFda.CommitChanges();
	}

	public override void Flush()
	{
		_bytes.Flush();
	}

	public override void SetLength(long value)
	{
		_bytes.SetLength(value);
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		return _bytes.Read(rangeToRead, buffer, offset);
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		_bytes.Write(rangeToWrite, buffer, offset);
	}

	public override void EnsureConnected()
	{
		_bytes.EnsureConnected();
	}
}
