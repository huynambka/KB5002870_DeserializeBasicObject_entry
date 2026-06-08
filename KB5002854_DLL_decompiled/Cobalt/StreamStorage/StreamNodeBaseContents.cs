using System;
using Cobalt.Base;
using Cobalt.DataElementSync;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class StreamNodeBaseContents : NodeCompleteSyncContents
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 3u);

	public ulong Length { get; set; }

	public byte[] XorHash { get; set; }

	public StreamNodeBaseContents()
	{
	}

	public override bool Equals(NodeCompleteSyncContents other)
	{
		StreamNodeBaseContents streamNodeBaseContents = other as StreamNodeBaseContents;
		if (object.ReferenceEquals(streamNodeBaseContents, null))
		{
			return false;
		}
		if (!Length.Equals(streamNodeBaseContents.Length))
		{
			return false;
		}
		if (!XorHash.Equals(streamNodeBaseContents.XorHash))
		{
			return false;
		}
		return true;
	}

	public override bool Equals(object other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (other.GetType() != GetType())
		{
			return false;
		}
		return Equals((NodeCompleteSyncContents)other);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(base.GetHashCode(), Hashing.Hash(Length), Hashing.Hash(XorHash));
	}

	protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		base.Serialize(polyWriter);
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(Length);
			num += ByteArrayBinarySerializer.GetBinarySerializedSize(XorHash);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Length);
			ByteArrayBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, XorHash);
			writer.Finish();
		}
	}

	public StreamNodeBaseContents(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Length = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					XorHash = ByteArrayBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
