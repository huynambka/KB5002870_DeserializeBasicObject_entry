using System;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public abstract class NodeMetadata : ICobaltSerializable
{
	public abstract uint TypeId { get; }

	public ulong RefCount { get; set; }

	public ulong IntegerOfStoreAssignedSerialNumber { get; set; }

	public DataElementGraphNodeType NodeType { get; set; }

	public NodeMetadata()
	{
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		PolymorphicTypeSerializationWriter polymorphicTypeSerializationWriter = new PolymorphicTypeSerializationWriter((IBinarySerializationWriter)writer, idOfRootElement, TypeId);
		Serialize(polymorphicTypeSerializationWriter);
		polymorphicTypeSerializationWriter.Finish();
	}

	protected virtual void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(RefCount);
			num += UInt64BinarySerializer.GetBinarySerializedSize(IntegerOfStoreAssignedSerialNumber);
			num += DataElementGraphNodeType.GetBinarySerializedSize(NodeType);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, RefCount);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, IntegerOfStoreAssignedSerialNumber);
			DataElementGraphNodeType.WriteToBinary(binarySerializationWriter.BinaryWriter, NodeType);
			writer.Finish();
		}
	}

	public static NodeMetadata Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (NodeMetadata)TypeFactoryRegistry.CreateInstance(typeof(NodeMetadata), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public NodeMetadata(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				RefCount = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					IntegerOfStoreAssignedSerialNumber = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						NodeType = DataElementGraphNodeType.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
