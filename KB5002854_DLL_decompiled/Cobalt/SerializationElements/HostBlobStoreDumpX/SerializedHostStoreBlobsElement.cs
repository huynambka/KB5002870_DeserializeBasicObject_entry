using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.HostBlobStoreDumpX;

public class SerializedHostStoreBlobsElement : SerializationElementAuto
{
	public List<SerializedHostBlobElementCustomTagFormat> Blobs { get; set; }

	public List<SerializedMultiSessionHostBlobElement> MultiSessionBlobs { get; set; }

	public static SerializedHostStoreBlobsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		SerializedHostStoreBlobsElement serializedHostStoreBlobsElement = new SerializedHostStoreBlobsElement();
		serializedHostStoreBlobsElement.ReadFromReader(new BinarySerializationReader(reader));
		return serializedHostStoreBlobsElement;
	}

	public static SerializedHostStoreBlobsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerializedHostStoreBlobsElement serializedHostStoreBlobsElement = new SerializedHostStoreBlobsElement();
		serializedHostStoreBlobsElement.ReadFromReader(binarySerializationReader);
		return serializedHostStoreBlobsElement;
	}

	public static SerializedHostStoreBlobsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerializedHostStoreBlobsElement serializedHostStoreBlobsElement = new SerializedHostStoreBlobsElement();
		serializedHostStoreBlobsElement.ReadFromReader(binarySerializationReader);
		return serializedHostStoreBlobsElement;
	}

	public static SerializedHostStoreBlobsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerializedHostStoreBlobsElement serializedHostStoreBlobsElement = new SerializedHostStoreBlobsElement();
		serializedHostStoreBlobsElement.ReadFromReader(binarySerializationReader);
		return serializedHostStoreBlobsElement;
	}

	public static SerializedHostStoreBlobsElement Deserialize(SerializationReader reader)
	{
		SerializedHostStoreBlobsElement serializedHostStoreBlobsElement = new SerializedHostStoreBlobsElement();
		serializedHostStoreBlobsElement.ReadFromReader(reader);
		return serializedHostStoreBlobsElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		if (Blobs != null)
		{
			foreach (SerializedHostBlobElementCustomTagFormat blob in Blobs)
			{
				writer.Write(blob, 1);
			}
		}
		if (MultiSessionBlobs == null)
		{
			return;
		}
		foreach (SerializedMultiSessionHostBlobElement multiSessionBlob in MultiSessionBlobs)
		{
			writer.Write(multiSessionBlob, 2);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 1:
			{
				if (Blobs == null)
				{
					Blobs = new List<SerializedHostBlobElementCustomTagFormat>();
				}
				SerializedHostBlobElementCustomTagFormat item2 = SerializedHostBlobElementCustomTagFormat.Deserialize(serializationReader);
				Blobs.Add(item2);
				break;
			}
			case 2:
			{
				if (MultiSessionBlobs == null)
				{
					MultiSessionBlobs = new List<SerializedMultiSessionHostBlobElement>();
				}
				SerializedMultiSessionHostBlobElement item = SerializedMultiSessionHostBlobElement.Deserialize(serializationReader);
				MultiSessionBlobs.Add(item);
				break;
			}
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(SerializedHostBlobElementCustomTagFormat);
		case 2:
			return typeof(SerializedMultiSessionHostBlobElement);
		default:
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return null;
		}
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(SerializedHostBlobElementCustomTagFormat))
		{
			return 1;
		}
		if (childElementType == typeof(SerializedMultiSessionHostBlobElement))
		{
			return 2;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
