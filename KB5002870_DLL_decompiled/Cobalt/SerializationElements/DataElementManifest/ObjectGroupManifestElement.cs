using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.FragmentStorage;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementManifest;

public class ObjectGroupManifestElement : SerializationElementAuto
{
	public List<FragmentObjectManifest> ObjectManifests { get; set; }

	public static ObjectGroupManifestElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectGroupManifestElement objectGroupManifestElement = new ObjectGroupManifestElement();
		objectGroupManifestElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectGroupManifestElement;
	}

	public static ObjectGroupManifestElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupManifestElement objectGroupManifestElement = new ObjectGroupManifestElement();
		objectGroupManifestElement.ReadFromReader(binarySerializationReader);
		return objectGroupManifestElement;
	}

	public static ObjectGroupManifestElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupManifestElement objectGroupManifestElement = new ObjectGroupManifestElement();
		objectGroupManifestElement.ReadFromReader(binarySerializationReader);
		return objectGroupManifestElement;
	}

	public static ObjectGroupManifestElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupManifestElement objectGroupManifestElement = new ObjectGroupManifestElement();
		objectGroupManifestElement.ReadFromReader(binarySerializationReader);
		return objectGroupManifestElement;
	}

	public static ObjectGroupManifestElement Deserialize(SerializationReader reader)
	{
		ObjectGroupManifestElement objectGroupManifestElement = new ObjectGroupManifestElement();
		objectGroupManifestElement.ReadFromReader(reader);
		return objectGroupManifestElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		if (ObjectManifests == null)
		{
			return;
		}
		foreach (FragmentObjectManifest objectManifest in ObjectManifests)
		{
			objectManifest.Serialize(writer, 1);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 1)
			{
				if (ObjectManifests == null)
				{
					ObjectManifests = new List<FragmentObjectManifest>();
				}
				FragmentObjectManifest fragmentObjectManifest = FragmentObjectManifest.Deserialize(serializationReader);
				if (fragmentObjectManifest != null)
				{
					ObjectManifests.Add(fragmentObjectManifest);
				}
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 1)
		{
			return typeof(DelayLoadedSerializationElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(DelayLoadedSerializationElement))
		{
			return 1;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
