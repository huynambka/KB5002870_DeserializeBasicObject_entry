using Cobalt.AllMetrics;
using Cobalt.Base.IO;
using Cobalt.CellStorage;

namespace Cobalt;

public class GenericFdaSingleStreamNew : Bytes
{
	private readonly GenericFdaNew _genericFda;

	private readonly GenericFdaStreamNew _bytes;

	public Knowledge CurrentKnowledgeState => _genericFda.CurrentKnowledgeState;

	public override bool CanRead => _bytes.CanRead;

	public override bool CanWrite => _bytes.CanWrite;

	public override long Length => _bytes.Length;

	public GenericFdaSingleStreamNew(CellDataElementGraph dataElementGraph, ExtendedGuid streamId, GenericFdaNew.Config config = null)
	{
		_genericFda = new GenericFdaNew(dataElementGraph, config);
		_bytes = _genericFda.GetStream(streamId);
	}

	public GenericFdaSingleStreamNew(HostBlobStore hostBlobStore, ExtendedGuid streamId, GenericFdaNew.Config config = null)
		: this(new CellDataElementGraph(hostBlobStore), streamId, config)
	{
	}

	public GenericFdaSingleStreamNew(HostBlobStore hostBlobStore, GenericFdaNew.Config config = null)
		: this(new CellDataElementGraph(hostBlobStore), ExtendedGuid.Nil, config)
	{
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

	public GenericFdaNew.UpdateTransaction CreateUpdateTransaction()
	{
		return _genericFda.CreateUpdateTransaction();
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
