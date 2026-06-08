using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBoxSetStreamDataRecord : BlackBoxRecord, ICobaltSerializable, IDiagnosticDumpable
{
	public class BlackBoxSetStreamDataRecordRootElement : SerializationElementAuto
	{
		public static BlackBoxSetStreamDataRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxSetStreamDataRecordRootElement blackBoxSetStreamDataRecordRootElement = new BlackBoxSetStreamDataRecordRootElement();
			blackBoxSetStreamDataRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxSetStreamDataRecordRootElement;
		}

		public static BlackBoxSetStreamDataRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxSetStreamDataRecordRootElement blackBoxSetStreamDataRecordRootElement = new BlackBoxSetStreamDataRecordRootElement();
			blackBoxSetStreamDataRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxSetStreamDataRecordRootElement;
		}

		public static BlackBoxSetStreamDataRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxSetStreamDataRecordRootElement blackBoxSetStreamDataRecordRootElement = new BlackBoxSetStreamDataRecordRootElement();
			blackBoxSetStreamDataRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxSetStreamDataRecordRootElement;
		}

		public static BlackBoxSetStreamDataRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxSetStreamDataRecordRootElement blackBoxSetStreamDataRecordRootElement = new BlackBoxSetStreamDataRecordRootElement();
			blackBoxSetStreamDataRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxSetStreamDataRecordRootElement;
		}

		public static BlackBoxSetStreamDataRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxSetStreamDataRecordRootElement blackBoxSetStreamDataRecordRootElement = new BlackBoxSetStreamDataRecordRootElement();
			blackBoxSetStreamDataRecordRootElement.ReadFromReader(reader);
			return blackBoxSetStreamDataRecordRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
		}

		protected override void ReadManagedChildElements(SerializationReader reader)
		{
			SerializationReader serializationReader;
			while ((serializationReader = reader.ReadNextChild()) != null)
			{
				_ = serializationReader.ElementId;
			}
		}
	}

	public override FormattedString DiagnosticDumpName => "BlackBoxSetStreamDataRecord";

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxSetStreamDataRecordRootElement(), idOfRootElement);
	}

	public BlackBoxSetStreamDataRecord(BlackBoxRecordRootElement baseElement, BlackBoxSetStreamDataRecordRootElement element)
		: base(baseElement)
	{
	}

	public BlackBoxSetStreamDataRecord()
	{
	}

	public override object ToDiagnosticDump()
	{
		return (DiagnosticDumpTable)base.ToDiagnosticDump();
	}
}
