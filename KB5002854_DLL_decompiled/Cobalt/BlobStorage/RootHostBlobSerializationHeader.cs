using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.BlobStorage;

public class RootHostBlobSerializationHeader : ICobaltSerializable
{
	public virtual uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public IdCompressionInfo IdCompressionInfo { get; set; }

	public Atom SerializedBlobData { get; set; }

	public ulong FlushGenerationNumber { get; set; }

	public RootHostBlobSerializationHeader()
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
			num += Atom.GetBinarySerializedSize(SerializedBlobData);
			num += UInt64BinarySerializer.GetBinarySerializedSize(FlushGenerationNumber);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, SerializedBlobData);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, FlushGenerationNumber);
			if (IdCompressionInfo != null)
			{
				IdCompressionInfo.Serialize(writer, 2);
			}
			writer.Finish();
		}
	}

	public static RootHostBlobSerializationHeader Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (RootHostBlobSerializationHeader)TypeFactoryRegistry.CreateInstance(typeof(RootHostBlobSerializationHeader), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public RootHostBlobSerializationHeader(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				SerializedBlobData = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					FlushGenerationNumber = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		SerializationReader serializationReader;
		while ((serializationReader = nextReader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 2)
			{
				IdCompressionInfo = IdCompressionInfo.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}
}
