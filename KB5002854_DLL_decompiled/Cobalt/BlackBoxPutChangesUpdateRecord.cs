using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBoxPutChangesUpdateRecord : BlackBoxRecord, ICobaltSerializable, IDiagnosticDumpable
{
	public class BlackBoxPutChangesUpdateRecordRootElement : SerializationElementAuto
	{
		public static BlackBoxPutChangesUpdateRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxPutChangesUpdateRecordRootElement blackBoxPutChangesUpdateRecordRootElement = new BlackBoxPutChangesUpdateRecordRootElement();
			blackBoxPutChangesUpdateRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxPutChangesUpdateRecordRootElement;
		}

		public static BlackBoxPutChangesUpdateRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxPutChangesUpdateRecordRootElement blackBoxPutChangesUpdateRecordRootElement = new BlackBoxPutChangesUpdateRecordRootElement();
			blackBoxPutChangesUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxPutChangesUpdateRecordRootElement;
		}

		public static BlackBoxPutChangesUpdateRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxPutChangesUpdateRecordRootElement blackBoxPutChangesUpdateRecordRootElement = new BlackBoxPutChangesUpdateRecordRootElement();
			blackBoxPutChangesUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxPutChangesUpdateRecordRootElement;
		}

		public static BlackBoxPutChangesUpdateRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxPutChangesUpdateRecordRootElement blackBoxPutChangesUpdateRecordRootElement = new BlackBoxPutChangesUpdateRecordRootElement();
			blackBoxPutChangesUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxPutChangesUpdateRecordRootElement;
		}

		public static BlackBoxPutChangesUpdateRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxPutChangesUpdateRecordRootElement blackBoxPutChangesUpdateRecordRootElement = new BlackBoxPutChangesUpdateRecordRootElement();
			blackBoxPutChangesUpdateRecordRootElement.ReadFromReader(reader);
			return blackBoxPutChangesUpdateRecordRootElement;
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

	public override FormattedString DiagnosticDumpName => "BlackBoxPutChangesUpdateRecord";

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxPutChangesUpdateRecordRootElement(), idOfRootElement);
	}

	public BlackBoxPutChangesUpdateRecord(BlackBoxRecordRootElement baseElement, BlackBoxPutChangesUpdateRecordRootElement element)
		: base(baseElement)
	{
	}

	public BlackBoxPutChangesUpdateRecord()
	{
	}

	public override object ToDiagnosticDump()
	{
		return (DiagnosticDumpTable)base.ToDiagnosticDump();
	}
}
