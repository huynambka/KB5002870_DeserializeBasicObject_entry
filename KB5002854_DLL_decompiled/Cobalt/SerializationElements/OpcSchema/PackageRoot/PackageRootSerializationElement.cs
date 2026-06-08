using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.OpcSchema.PackageRoot;

public class PackageRootSerializationElement : SerializationElementManual
{
	public static PackageRootSerializationElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		PackageRootSerializationElement packageRootSerializationElement = new PackageRootSerializationElement();
		packageRootSerializationElement.ReadFromReader(new BinarySerializationReader(reader));
		return packageRootSerializationElement;
	}

	public static PackageRootSerializationElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PackageRootSerializationElement packageRootSerializationElement = new PackageRootSerializationElement();
		packageRootSerializationElement.ReadFromReader(binarySerializationReader);
		return packageRootSerializationElement;
	}

	public static PackageRootSerializationElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PackageRootSerializationElement packageRootSerializationElement = new PackageRootSerializationElement();
		packageRootSerializationElement.ReadFromReader(binarySerializationReader);
		return packageRootSerializationElement;
	}

	public static PackageRootSerializationElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PackageRootSerializationElement packageRootSerializationElement = new PackageRootSerializationElement();
		packageRootSerializationElement.ReadFromReader(binarySerializationReader);
		return packageRootSerializationElement;
	}

	public static PackageRootSerializationElement Deserialize(SerializationReader reader)
	{
		PackageRootSerializationElement packageRootSerializationElement = new PackageRootSerializationElement();
		packageRootSerializationElement.ReadFromReader(reader);
		return packageRootSerializationElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}
}
