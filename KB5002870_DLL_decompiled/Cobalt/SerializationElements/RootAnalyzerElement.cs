using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements;

public class RootAnalyzerElement : SerializationElementAuto
{
	public UnitOfChangeAnalyzer SelectedAnalyzer { get; set; }

	public static RootAnalyzerElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RootAnalyzerElement rootAnalyzerElement = new RootAnalyzerElement();
		rootAnalyzerElement.ReadFromReader(new BinarySerializationReader(reader));
		return rootAnalyzerElement;
	}

	public static RootAnalyzerElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootAnalyzerElement rootAnalyzerElement = new RootAnalyzerElement();
		rootAnalyzerElement.ReadFromReader(binarySerializationReader);
		return rootAnalyzerElement;
	}

	public static RootAnalyzerElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootAnalyzerElement rootAnalyzerElement = new RootAnalyzerElement();
		rootAnalyzerElement.ReadFromReader(binarySerializationReader);
		return rootAnalyzerElement;
	}

	public static RootAnalyzerElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootAnalyzerElement rootAnalyzerElement = new RootAnalyzerElement();
		rootAnalyzerElement.ReadFromReader(binarySerializationReader);
		return rootAnalyzerElement;
	}

	public static RootAnalyzerElement Deserialize(SerializationReader reader)
	{
		RootAnalyzerElement rootAnalyzerElement = new RootAnalyzerElement();
		rootAnalyzerElement.ReadFromReader(reader);
		return rootAnalyzerElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		if (SelectedAnalyzer != null)
		{
			SelectedAnalyzer.Serialize(writer, 1);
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
				SelectedAnalyzer = UnitOfChangeAnalyzer.Deserialize(serializationReader);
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
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
