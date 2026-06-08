using System.Collections.Generic;

namespace Cobalt;

public class ByteArrayEqualityComparer : EqualityComparer<byte[]>
{
	public static readonly ByteArrayEqualityComparer Singleton = new ByteArrayEqualityComparer();

	private ByteArrayEqualityComparer()
	{
	}

	public override bool Equals(byte[] x, byte[] y)
	{
		return ByteArrayUtils.AreEqualBytes(x, y);
	}

	public override int GetHashCode(byte[] obj)
	{
		return (int)Crc32.ComputeChecksum(obj);
	}
}
