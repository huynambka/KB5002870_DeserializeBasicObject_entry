using System;

namespace Cobalt.Base.IO;

public sealed class OnDemandBytes : Bytes
{
	private readonly Func<Bytes> _onDemandGet;

	private readonly Func<ulong> _onDemandGetLength;

	private Bytes _bytes;

	private readonly CachedLength _cachedLength;

	private readonly Action<long> _repairCachedLength;

	private readonly Action _setHandlerDirtyState;

	public override bool CanRead => TheBytes.CanRead;

	public override bool CanWrite => TheBytes.CanWrite;

	public override long Length
	{
		get
		{
			checked
			{
				if (_cachedLength.HaveLength)
				{
					return (long)_cachedLength.Length;
				}
				if (_onDemandGetLength != null)
				{
					return (long)_onDemandGetLength();
				}
				return TheBytes.Length;
			}
		}
	}

	private Bytes TheBytes
	{
		get
		{
			if (_bytes == null)
			{
				_bytes = _onDemandGet();
				if (_cachedLength.HaveLength && _cachedLength.Length != checked((ulong)_bytes.Length))
				{
					if (_repairCachedLength != null)
					{
						_repairCachedLength(_bytes.Length);
					}
					Log.WriteTag(23602880u, ComponentId.Memory, Log.Level.Critical, "OnDemandStreamSizeMismatchCorruptMetadata OnDemandBytes encountered inconsistency in cached lengths");
					throw new ErrorExceptionTag(23602881u, ErrorValue.OnDemandStreamSizeMismatchCorruptMetadata, "OnDemandStreamSizeMismatchCorruptMetadata OnDemandBytes encountered inconsistency in cached lengths");
				}
			}
			return _bytes;
		}
	}

	public OnDemandBytes(Func<Bytes> onDemandGet, Func<ulong> onDemandGetLength, Action setHandlerDirtyState = null, CachedLength cachedLength = null, Action<long> repairCachedLength = null)
	{
		_onDemandGet = onDemandGet;
		_onDemandGetLength = onDemandGetLength;
		_setHandlerDirtyState = setHandlerDirtyState;
		_cachedLength = cachedLength ?? new CachedLength();
		_repairCachedLength = repairCachedLength;
	}

	public override void Flush()
	{
		TheBytes.Flush();
	}

	public override void SetLength(long value)
	{
		_cachedLength.Invalidate();
		TheBytes.SetLength(value);
		if (_setHandlerDirtyState != null)
		{
			_setHandlerDirtyState();
		}
	}

	public override int Read(Range rangeToRead, byte[] buffer, int offset)
	{
		return TheBytes.Read(rangeToRead, buffer, offset);
	}

	public override void Write(Range rangeToWrite, byte[] buffer, int offset)
	{
		_cachedLength.Invalidate();
		TheBytes.Write(rangeToWrite, buffer, offset);
		if (_setHandlerDirtyState != null)
		{
			_setHandlerDirtyState();
		}
	}

	public override void EnsureConnected()
	{
		if (_bytes != null)
		{
			_bytes.EnsureConnected();
			return;
		}
		if (_onDemandGetLength != null)
		{
			_onDemandGetLength();
			return;
		}
		_bytes = _onDemandGet();
		_bytes.EnsureConnected();
	}
}
