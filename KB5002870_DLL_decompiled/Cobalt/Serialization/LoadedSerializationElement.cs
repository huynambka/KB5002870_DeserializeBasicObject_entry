using System;
using Cobalt.Base.IO;

namespace Cobalt.Serialization;

public abstract class LoadedSerializationElement : SerializationElement
{
	public override void ReadFromReader(SerializationReader reader)
	{
		base.ElementId = reader.ElementId;
		base.Reader = reader;
		BinaryReadElementData(reader);
	}

	public override void EnsureReadFinished()
	{
		while (GetNextChild() != null)
		{
		}
	}

	public override T Cast<T>()
	{
		if (!(this is T result))
		{
			throw new InvalidOperationException();
		}
		return result;
	}

	protected void BinaryReadElementData(SerializationReader reader)
	{
		ItemGroupReader itemGroupReader;
		while ((itemGroupReader = reader.ReadNextItemGroup()) != null)
		{
			BinaryItemGroupReader binaryItemGroupReader = (BinaryItemGroupReader)itemGroupReader;
			ReadItemGroup(binaryItemGroupReader.BinaryReader, binaryItemGroupReader.ItemGroupId, binaryItemGroupReader.PositionEndOfGroup);
		}
	}

	protected abstract void ReadItemGroup(CobaltBinaryReader reader, int groupId, long positionEndOfAttributeGroup);
}
