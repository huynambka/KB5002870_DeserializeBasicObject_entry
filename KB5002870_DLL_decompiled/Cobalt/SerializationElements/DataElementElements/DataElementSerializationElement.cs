using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.GuidTable;

namespace Cobalt.SerializationElements.DataElementElements;

public class DataElementSerializationElement : SerializationElementManual
{
	public static DataElementSerializationElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		DataElementSerializationElement dataElementSerializationElement = new DataElementSerializationElement();
		dataElementSerializationElement.ReadFromReader(new BinarySerializationReader(reader));
		return dataElementSerializationElement;
	}

	public static DataElementSerializationElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementSerializationElement dataElementSerializationElement = new DataElementSerializationElement();
		dataElementSerializationElement.ReadFromReader(binarySerializationReader);
		return dataElementSerializationElement;
	}

	public static DataElementSerializationElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementSerializationElement dataElementSerializationElement = new DataElementSerializationElement();
		dataElementSerializationElement.ReadFromReader(binarySerializationReader);
		return dataElementSerializationElement;
	}

	public static DataElementSerializationElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementSerializationElement dataElementSerializationElement = new DataElementSerializationElement();
		dataElementSerializationElement.ReadFromReader(binarySerializationReader);
		return dataElementSerializationElement;
	}

	public static DataElementSerializationElement Deserialize(SerializationReader reader)
	{
		DataElementSerializationElement dataElementSerializationElement = new DataElementSerializationElement();
		dataElementSerializationElement.ReadFromReader(reader);
		return dataElementSerializationElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(DataElementInfoElement);
		case 3:
			return typeof(GuidTableElement);
		case 4:
			return typeof(DataElementHashElement);
		case 5:
			return typeof(OriginalRevisionSerialNumberElement);
		case 2:
			return typeof(DerivedSerializationElement);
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
		if (childElementType == typeof(DataElementInfoElement))
		{
			return 1;
		}
		if (childElementType == typeof(GuidTableElement))
		{
			return 3;
		}
		if (childElementType == typeof(DataElementHashElement))
		{
			return 4;
		}
		if (childElementType == typeof(OriginalRevisionSerialNumberElement))
		{
			return 5;
		}
		if (childElementType == typeof(StorageIndexDataElement))
		{
			return 2;
		}
		if (childElementType == typeof(StorageManifestDataElement))
		{
			return 2;
		}
		if (childElementType == typeof(CellManifestDataElement))
		{
			return 2;
		}
		if (childElementType == typeof(RevisionManifestDataElement))
		{
			return 2;
		}
		if (childElementType == typeof(ObjectGroupDataElement))
		{
			return 2;
		}
		if (childElementType == typeof(ObjectDataBlobDataElement))
		{
			return 2;
		}
		if (childElementType == typeof(ObjectGroupFragmentElement))
		{
			return 2;
		}
		if (childElementType == typeof(ObjectDataBlobFragmentElement))
		{
			return 2;
		}
		if (childElementType == typeof(BinaryDataElementFragmentElement))
		{
			return 2;
		}
		if (childElementType == typeof(TestDataElementElement))
		{
			return 2;
		}
		if (childElementType == typeof(CompositeStreamBlobDataElementElement))
		{
			return 2;
		}
		if (childElementType == typeof(StreamBlobDataElementElement))
		{
			return 2;
		}
		if (childElementType == typeof(StreamIndexDataElementElement))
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
