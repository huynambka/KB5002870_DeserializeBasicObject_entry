using System;

namespace Cobalt.Base.IO;

public class CachedLength
{
	private ulong? _length;

	public bool HaveLength => _length.HasValue;

	public ulong Length
	{
		get
		{
			if (!_length.HasValue)
			{
				throw new InvalidOperationException("No length");
			}
			return _length.Value;
		}
	}

	public CachedLength()
	{
		_length = null;
	}

	public CachedLength(ulong length)
	{
		_length = length;
	}

	public void Invalidate()
	{
		_length = null;
	}
}
