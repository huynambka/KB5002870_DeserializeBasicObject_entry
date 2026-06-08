using System;
using System.Linq;
using System.Text;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt;

public struct ContentPropertyNamespaceAndId : IEquatable<ContentPropertyNamespaceAndId>, IBinaryPrimitive
{
	public readonly ArrayGuid Namespace;

	public readonly string Id;

	public BinaryId ToBinaryId
	{
		get
		{
			BinaryId result = new BinaryId(Namespace.ByteArray.Concat(Encoding.UTF8.GetBytes(Id)));
			return result;
		}
	}

	public ContentPropertyNamespaceAndId(ArrayGuid ns, string id)
	{
		Namespace = ns;
		Id = id;
	}

	public ContentPropertyNamespaceAndId(BinaryId binaryId)
	{
		if (binaryId.Length <= 16)
		{
			throw new ErrorExceptionTag(35767953u, ErrorValue.InvalidContentPropertyId);
		}
		byte[] array = binaryId.ToByteArray();
		Namespace = new ArrayGuid(array, 0);
		Id = Encoding.UTF8.GetString(array, 16, checked(array.Length - 16));
	}

	[RandomFactory]
	public static ContentPropertyNamespaceAndId CreateRandom(Random random)
	{
		return new ContentPropertyNamespaceAndId(ArrayGuid.NewGuid(), ArrayGuid.NewGuid().ToString());
	}

	public bool Equals(ContentPropertyNamespaceAndId other)
	{
		if (Namespace.Equals(other.Namespace))
		{
			return string.Equals(Id, other.Id);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (obj is ContentPropertyNamespaceAndId)
		{
			return Equals((ContentPropertyNamespaceAndId)obj);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (Namespace.GetHashCode() * 397) ^ ((Id != null) ? Id.GetHashCode() : 0);
	}

	public static bool operator ==(ContentPropertyNamespaceAndId a, ContentPropertyNamespaceAndId b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(ContentPropertyNamespaceAndId a, ContentPropertyNamespaceAndId b)
	{
		return !a.Equals(b);
	}

	public static ContentPropertyNamespaceAndId ReadFromBinary(CobaltBinaryReader reader)
	{
		return new ContentPropertyNamespaceAndId(BinaryId.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, ContentPropertyNamespaceAndId value)
	{
		BinaryId.WriteToBinary(writer, value.ToBinaryId);
	}

	public static ulong GetBinarySerializedSize(ContentPropertyNamespaceAndId value)
	{
		return BinaryId.GetBinarySerializedSize(value.ToBinaryId);
	}
}
