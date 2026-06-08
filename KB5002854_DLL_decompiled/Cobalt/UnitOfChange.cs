using System;
using Cobalt.Serialization;
using Cobalt.SerializationElements;

namespace Cobalt;

[RoundtripTestSerialization]
public class UnitOfChange : ICobaltSerializable, IEquatable<UnitOfChange>
{
	public Range Location;

	public byte[] Signature;

	public string Filename;

	public UnitOfChange()
	{
	}

	public UnitOfChange(Range location, byte[] signature, string filename = null)
	{
		Location = location;
		Signature = signature;
		Filename = filename;
	}

	public override int GetHashCode()
	{
		int hashCode = Location.GetHashCode();
		int hash = (int)Crc32.ComputeChecksum(Signature);
		return Hashing.CombineHashes(hashCode, hash);
	}

	public bool Equals(UnitOfChange other)
	{
		if (object.ReferenceEquals(other, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		bool flag = Location.Equals(other.Location);
		bool result = ByteArrayUtils.AreEqualBytes(Signature, other.Signature);
		if (flag)
		{
			return result;
		}
		return false;
	}

	public override bool Equals(object right)
	{
		if (object.ReferenceEquals(right, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		UnitOfChange unitOfChange = right as UnitOfChange;
		if (object.ReferenceEquals(unitOfChange, null))
		{
			return false;
		}
		return Equals(unitOfChange);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new UnitOfChangeElement
		{
			Location = Location,
			Signature = Signature,
			Filename = Filename
		}, idOfRootElement);
	}

	public static UnitOfChange Deserialize(SerializationReader reader)
	{
		UnitOfChangeElement unitOfChangeElement = UnitOfChangeElement.Deserialize(reader);
		return new UnitOfChange(unitOfChangeElement.Location, unitOfChangeElement.Signature, unitOfChangeElement.Filename);
	}
}
