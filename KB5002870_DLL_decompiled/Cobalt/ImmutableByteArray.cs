using System.Collections.Generic;
using System.Linq;

namespace Cobalt;

public struct ImmutableByteArray
{
	private readonly byte[] _value;

	private static readonly byte[] EmptyByteArray = new byte[0];

	public int Length => Value.Length;

	public bool WasConstructedFromNull => _value == null;

	public byte[] Value => _value ?? EmptyByteArray;

	public ImmutableByteArray(byte[] value)
	{
		_value = value;
	}

	public static ImmutableByteArray FromCopy(IEnumerable<byte> value)
	{
		return new ImmutableByteArray(value.ToArray());
	}

	public static implicit operator byte[](ImmutableByteArray array)
	{
		return array.Value;
	}
}
