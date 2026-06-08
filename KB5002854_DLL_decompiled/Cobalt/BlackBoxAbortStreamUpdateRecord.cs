using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBoxAbortStreamUpdateRecord : BlackBoxRecord, ICobaltSerializable, IDiagnosticDumpable
{
	public class BlackBoxAbortStreamUpdateRecordRootElement : SerializationElementAuto
	{
		public static BlackBoxAbortStreamUpdateRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxAbortStreamUpdateRecordRootElement blackBoxAbortStreamUpdateRecordRootElement = new BlackBoxAbortStreamUpdateRecordRootElement();
			blackBoxAbortStreamUpdateRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxAbortStreamUpdateRecordRootElement;
		}

		public static BlackBoxAbortStreamUpdateRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxAbortStreamUpdateRecordRootElement blackBoxAbortStreamUpdateRecordRootElement = new BlackBoxAbortStreamUpdateRecordRootElement();
			blackBoxAbortStreamUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxAbortStreamUpdateRecordRootElement;
		}

		public static BlackBoxAbortStreamUpdateRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxAbortStreamUpdateRecordRootElement blackBoxAbortStreamUpdateRecordRootElement = new BlackBoxAbortStreamUpdateRecordRootElement();
			blackBoxAbortStreamUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxAbortStreamUpdateRecordRootElement;
		}

		public static BlackBoxAbortStreamUpdateRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxAbortStreamUpdateRecordRootElement blackBoxAbortStreamUpdateRecordRootElement = new BlackBoxAbortStreamUpdateRecordRootElement();
			blackBoxAbortStreamUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxAbortStreamUpdateRecordRootElement;
		}

		public static BlackBoxAbortStreamUpdateRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxAbortStreamUpdateRecordRootElement blackBoxAbortStreamUpdateRecordRootElement = new BlackBoxAbortStreamUpdateRecordRootElement();
			blackBoxAbortStreamUpdateRecordRootElement.ReadFromReader(reader);
			return blackBoxAbortStreamUpdateRecordRootElement;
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

	public override FormattedString DiagnosticDumpName => "BlackBoxAbortStreamUpdateRecord";

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxAbortStreamUpdateRecordRootElement(), idOfRootElement);
	}

	public BlackBoxAbortStreamUpdateRecord(BlackBoxRecordRootElement baseElement, BlackBoxAbortStreamUpdateRecordRootElement element)
		: base(baseElement)
	{
	}

	public BlackBoxAbortStreamUpdateRecord()
	{
	}

	public override object ToDiagnosticDump()
	{
		return (DiagnosticDumpTable)base.ToDiagnosticDump();
	}
}
