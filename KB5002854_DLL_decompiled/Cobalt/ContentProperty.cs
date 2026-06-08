using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class ContentProperty : ICobaltSerializable
{
	public virtual uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public ContentPropertyNamespaceAndId FullId { get; set; }

	public PropertyValue Value { get; set; }

	public DateTime? ExpiryTime { get; set; }

	public ContentPropertyRetention ContentPropertyRetention { get; set; }

	public ContentProperty(ArrayGuid ns, string id, PropertyValue value, DateTime? expiry, ContentPropertyRetention retention)
	{
		FullId = new ContentPropertyNamespaceAndId(ns, id);
		Value = value;
		ExpiryTime = expiry;
		ContentPropertyRetention = retention;
	}

	public ContentProperty(ContentPropertyNamespaceAndId fullId, PropertyValue value, DateTime? expiry, ContentPropertyRetention retention)
	{
		FullId = fullId;
		Value = value;
		ExpiryTime = expiry;
		ContentPropertyRetention = retention;
	}

	public ContentProperty()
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
			num += ContentPropertyNamespaceAndId.GetBinarySerializedSize(FullId);
			num++;
			if (ExpiryTime.HasValue)
			{
				num += DateTimeBinarySerializer.GetBinarySerializedSize(ExpiryTime.Value);
			}
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)ContentPropertyRetention));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			ContentPropertyNamespaceAndId.WriteToBinary(binarySerializationWriter.BinaryWriter, FullId);
			if (ExpiryTime.HasValue)
			{
				binarySerializationWriter.BinaryWriter.Write((byte)1);
				DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ExpiryTime.Value);
			}
			else
			{
				binarySerializationWriter.BinaryWriter.Write((byte)0);
			}
		}
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)ContentPropertyRetention);
		if (Value != null)
		{
			Value.Serialize(writer, 2, 0);
		}
		writer.Finish();
	}

	public static ContentProperty Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (ContentProperty)TypeFactoryRegistry.CreateInstance(typeof(ContentProperty), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public ContentProperty(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				FullId = ContentPropertyNamespaceAndId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
					{
						ExpiryTime = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						ContentPropertyRetention = (ContentPropertyRetention)checked((uint)num);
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
				Value = PropertyValue.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}
}
