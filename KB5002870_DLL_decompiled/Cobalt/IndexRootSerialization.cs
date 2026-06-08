using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class IndexRootSerialization : ICobaltSerializable
{
	public virtual uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public ulong BranchingFactor { get; set; }

	public ulong RootNodeId { get; set; }

	public ulong NextNodeId { get; set; }

	public Atom NodeIdToStorageToken { get; set; }

	public IndexRootSerialization()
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
			num += UInt64BinarySerializer.GetBinarySerializedSize(BranchingFactor);
			num += UInt64BinarySerializer.GetBinarySerializedSize(RootNodeId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(NextNodeId);
			num += Atom.GetBinarySerializedSize(NodeIdToStorageToken);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, BranchingFactor);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, RootNodeId);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, NextNodeId);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, NodeIdToStorageToken);
			writer.Finish();
		}
	}

	public static IndexRootSerialization Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (IndexRootSerialization)TypeFactoryRegistry.CreateInstance(typeof(IndexRootSerialization), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public IndexRootSerialization(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				BranchingFactor = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					RootNodeId = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						NextNodeId = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							NodeIdToStorageToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
