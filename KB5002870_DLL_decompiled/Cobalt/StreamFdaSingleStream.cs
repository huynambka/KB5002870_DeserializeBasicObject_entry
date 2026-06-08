using Cobalt.AllMetrics;
using Cobalt.Base.IO;

namespace Cobalt;

public class StreamFdaSingleStream : Bytes
{
	private readonly StreamFda _streamFda;

	private readonly StreamFdaStream _bytes;

	public Knowledge CurrentKnowledgeState => _streamFda.CurrentKnowledgeState;

	public override bool CanRead => _bytes.CanRead;

	public override bool CanWrite => _bytes.CanWrite;

	public override long Length => _bytes.Length;

	public StreamFdaSingleStream(StreamFda streamFda)
		: this(streamFda, StreamFda.ContentStreamId)
	{
	}

	public StreamFdaSingleStream(StreamFda streamFda, ExtendedGuid streamId)
	{
		_streamFda = streamFda;
		_bytes = _streamFda.GetStream(streamId);
	}

	public void CopyInto(Bytes data, out StreamFdaShreddingMetrics metrics)
	{
		_bytes.CopyFrom(data, out metrics);
	}

	public void CopyInto(Bytes data)
	{
		_bytes.CopyFrom(data, out var _);
	}

	public void CopyInto(Atom data, out StreamFdaShreddingMetrics metrics, UnitOfChangeAnalysis.Config config = null)
	{
		_bytes.CopyFrom(data, out metrics, config);
	}

	public void CopyInto(Atom data, UnitOfChangeAnalysis.Config config = null)
	{
		_bytes.CopyFrom(data, out var _, config);
	}

	public void Refresh(bool onlyIfFirstTime = false)
	{
		_streamFda.Refresh(onlyIfFirstTime);
	}

	public void CommitChanges()
	{
		_streamFda.CommitChanges();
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
