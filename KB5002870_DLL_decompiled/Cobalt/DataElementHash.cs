using System;
using Cobalt.Base.IO;

namespace Cobalt;

public struct DataElementHash : IEquatable<DataElementHash>
{
	private readonly HashingScheme _hashingScheme;

	private readonly Atom _hashValue;

	public HashingScheme Scheme => _hashingScheme;

	public Atom HashValue => _hashValue;

	public bool IsNil => _hashingScheme == HashingScheme.Nil;

	public DataElementHash(HashingScheme hashingScheme, Atom hashValueValue)
	{
		if (hashingScheme == HashingScheme.Nil || hashValueValue == null)
		{
			throw new ArgumentException();
		}
		_hashingScheme = hashingScheme;
		_hashValue = hashValueValue;
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		return Equals((ObjectPartitionId)right);
	}

	public bool Equals(DataElementHash other)
	{
		if (_hashingScheme == other._hashingScheme)
		{
			return Bytes.AreEqualBytes(_hashValue, other._hashValue);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Hashing.Hash(_hashValue);
	}

	public static bool operator ==(DataElementHash compare1, DataElementHash compare2)
	{
		if (compare1._hashingScheme == compare2._hashingScheme)
		{
			return Bytes.AreEqualBytes(compare1._hashValue, compare2._hashValue);
		}
		return false;
	}

	public static bool operator !=(DataElementHash compare1, DataElementHash compare2)
	{
		if (compare1._hashingScheme == compare2._hashingScheme)
		{
			return !Bytes.AreEqualBytes(compare1._hashValue, compare2._hashValue);
		}
		return true;
	}

	public override string ToString()
	{
		return string.Concat(Scheme, ":", HashValue);
	}
}
