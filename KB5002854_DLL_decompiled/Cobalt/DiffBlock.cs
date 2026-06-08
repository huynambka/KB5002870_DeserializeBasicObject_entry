using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class DiffBlock : ICobaltSerializable, ICloneable
{
	public ulong StartPositionNew { get; private set; }

	public abstract uint TypeId { get; }

	protected DiffBlock(ulong startPositionNew)
	{
		StartPositionNew = startPositionNew;
	}

	public abstract void WriteTo(CobaltBinaryWriter writer);

	public static DiffBlock ReadFrom(CobaltBinaryReader reader, ulong startPositionCounter, out ulong size)
	{
		switch (reader.ReadInt32())
		{
		case 0:
		{
			ulong num = reader.ReadUInt64();
			size = reader.ReadUInt64();
			return new ReferenceBlock(Range.CreateFromFirstAndSize(num, size), startPositionCounter);
		}
		case 1:
		{
			size = reader.ReadUInt64();
			Atom changedBytes = reader.ReadAtom(size);
			return new InlineBlock(startPositionCounter, changedBytes);
		}
		case 2:
			size = 0uL;
			return null;
		default:
			throw new NotSupportedException();
		}
	}

	public override int GetHashCode()
	{
		return Hashing.Hash(StartPositionNew);
	}

	public abstract ulong GetSerializedSizeNGSC();

	public abstract bool TryAppend(DiffBlock diffBlock);

	public DiffBlock()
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
		num = checked(num + UInt64BinarySerializer.GetBinarySerializedSize(StartPositionNew));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, StartPositionNew);
		writer.Finish();
	}

	public static DiffBlock Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (DiffBlock)TypeFactoryRegistry.CreateInstance(typeof(DiffBlock), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public DiffBlock(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				StartPositionNew = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected DiffBlock(DiffBlock source)
	{
		StartPositionNew = source.StartPositionNew;
	}

	public abstract object Clone();
}
