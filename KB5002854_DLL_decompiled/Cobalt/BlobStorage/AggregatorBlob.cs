using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.BlobStorage;

public class AggregatorBlob : BlobStore.Blob, ICobaltSerializable
{
	public ulong WriteCorrelationId { get; private set; }

	public bool FromMultiSessionUpdate { get; private set; }

	public ulong EstimatedSize => checked((ulong)base.Data.Length + 40);

	public virtual uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public AggregatorBlob(BlobStore.BlobId blobId, ulong bsn, ulong storageToken, Atom data, BlobStore.BlobProperties properties, ulong writeCorrelationId = 0uL, bool fromMultiSessionUpdate = false)
		: base(blobId, bsn, storageToken, data, properties)
	{
		WriteCorrelationId = writeCorrelationId;
		FromMultiSessionUpdate = fromMultiSessionUpdate;
	}

	protected AggregatorBlob(AggregatorBlob aggregatorBlob)
		: this(aggregatorBlob.BlobId, aggregatorBlob.Bsn, aggregatorBlob.StorageToken, aggregatorBlob.Data, aggregatorBlob.Properties, aggregatorBlob.WriteCorrelationId, aggregatorBlob.FromMultiSessionUpdate)
	{
	}

	public AggregatorBlob()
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
		byte b = 0;
		checked
		{
			b = (byte)(b | (FromMultiSessionUpdate ? 1 : 0));
			ulong num = 0uL;
			num += BlobStore.BlobId.GetBinarySerializedSize(base.BlobId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(base.Bsn);
			num += UInt64BinarySerializer.GetBinarySerializedSize(base.StorageToken);
			num += Atom.GetBinarySerializedSize(base.Data);
			num += UInt64BinarySerializer.GetBinarySerializedSize(WriteCorrelationId);
			num++;
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			BlobStore.BlobId.WriteToBinary(binarySerializationWriter.BinaryWriter, base.BlobId);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, base.Bsn);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, base.StorageToken);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, base.Data);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, WriteCorrelationId);
			binarySerializationWriter.BinaryWriter.Write(b);
			if (base.Properties != null)
			{
				base.Properties.Serialize(writer, 2, 0);
			}
			writer.Finish();
		}
	}

	public static AggregatorBlob Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (AggregatorBlob)TypeFactoryRegistry.CreateInstance(typeof(AggregatorBlob), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public AggregatorBlob(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				base.BlobId = BlobStore.BlobId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					base.Bsn = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						base.StorageToken = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							base.Data = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								WriteCorrelationId = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									byte b = binaryItemGroupReader.BinaryReader.ReadByte();
									FromMultiSessionUpdate = (b & 1) > 0;
								}
							}
						}
					}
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
				base.Properties = BlobStore.BlobProperties.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}
}
