using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.HostLockingStoreOnHostBlobStore;

public class MetadataStore : SerializationElementManual
{
	public static MetadataStore Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		MetadataStore metadataStore = new MetadataStore();
		metadataStore.ReadFromReader(new BinarySerializationReader(reader));
		return metadataStore;
	}

	public static MetadataStore Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MetadataStore metadataStore = new MetadataStore();
		metadataStore.ReadFromReader(binarySerializationReader);
		return metadataStore;
	}

	public static MetadataStore Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MetadataStore metadataStore = new MetadataStore();
		metadataStore.ReadFromReader(binarySerializationReader);
		return metadataStore;
	}

	public static MetadataStore Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MetadataStore metadataStore = new MetadataStore();
		metadataStore.ReadFromReader(binarySerializationReader);
		return metadataStore;
	}

	public static MetadataStore Deserialize(SerializationReader reader)
	{
		MetadataStore metadataStore = new MetadataStore();
		metadataStore.ReadFromReader(reader);
		return metadataStore;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}
}
