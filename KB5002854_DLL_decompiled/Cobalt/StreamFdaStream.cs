using System;
using System.Globalization;
using Cobalt.AllMetrics;
using Cobalt.Base.IO;

namespace Cobalt;

public class StreamFdaStream : SmartSizingBytesBase
{
	private readonly StreamFda _streamFda;

	private readonly RootId _rootId;

	private IStreamObjectRoot _rootStreamObject;

	private bool _haveAccessedRoot;

	public ExtendedGuid StreamId => _rootId.Value;

	public override bool CanRead => true;

	public override bool CanWrite => true;

	public IStreamObjectRoot RootNode
	{
		get
		{
			_haveAccessedRoot = true;
			if (_rootStreamObject == null)
			{
				_rootStreamObject = _streamFda.RootCell.GetRootCreateIfNotExist(_rootId);
			}
			return _rootStreamObject;
		}
	}

	public StreamFdaStream(StreamFda streamFda, ExtendedGuid streamId)
	{
		streamFda.AddStream(this);
		_streamFda = streamFda;
		_rootId = new RootId(streamId);
	}

	public void CopyFrom(Bytes data, out StreamFdaShreddingMetrics metrics, UnitOfChangeAnalysis.Config config = null)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		using (new LogScope(ComponentId.StreamFda, Log.Level.Verbose, "StreamFda CopyFrom ({0} bytes)", data.Length.ToString(CultureInfo.InvariantCulture)))
		{
			_streamFda.Refresh(onlyIfFirstTime: true, allowSchemaChange: true);
			RootNode.SetStreamData(data);
			SetLengthInternal(checked((ulong)data.Length));
			metrics = null;
		}
	}

	public void CopyFrom(Bytes data, UnitOfChangeAnalysis.Config config = null)
	{
		CopyFrom(data, out var _, config);
	}

	internal void OnAfterRefresh()
	{
		InvalidateLength();
	}

	internal void OnBeforeCommitChanges()
	{
		if (_haveAccessedRoot)
		{
			InvalidateLength();
			if (RootNode.GetBytesForRead().Length != Length)
			{
				RootNode.GetBytesForWrite().SetLength(Length);
			}
			RootNode.EnsureValidBeforeCommit();
		}
	}

	public override void Flush()
	{
	}

	protected override ulong OnGetNewLength()
	{
		return OnBackingStoreLength();
	}

	protected override ulong OnBackingStoreLength()
	{
		return checked((ulong)RootNode.GetBytesForRead().Length);
	}

	protected override int OnReadFromBackingStore(Range rangeToRead, byte[] buffer, int offset)
	{
		if (rangeToRead.Length == 0 || rangeToRead.Max > checked((ulong)RootNode.GetBytesForRead().Length) || RootNode == null)
		{
			throw new CatastrophicBugException("OnReadFromBackingStore must only be invoked for known data");
		}
		Bytes bytesForRead = RootNode.GetBytesForRead();
		return bytesForRead.Read(rangeToRead, buffer, offset);
	}

	protected override void OnGrowBackingStore(ulong size)
	{
		checked
		{
			if (size > (ulong)RootNode.GetBytesForRead().Length)
			{
				RootNode.GetBytesForWrite().SetLength((long)size);
			}
		}
	}

	protected override void OnWriteToBackingStore(Range rangeToWrite, byte[] buffer, int offset)
	{
		if (rangeToWrite.Length == 0 || rangeToWrite.Max > checked((ulong)RootNode.GetBytesForRead().Length) || RootNode == null)
		{
			throw new CatastrophicBugException("OnWriteFromBackingStore must only be invoked for known data");
		}
		RootNode.GetBytesForWrite().Write(rangeToWrite, buffer, offset);
	}

	public override void EnsureConnected()
	{
		_streamFda.Refresh(onlyIfFirstTime: true);
	}
}
