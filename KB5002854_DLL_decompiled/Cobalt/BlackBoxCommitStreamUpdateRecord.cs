using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBoxCommitStreamUpdateRecord : BlackBoxRecord, ICobaltSerializable, IDiagnosticDumpable
{
	public class BlackBoxCommitStreamUpdateRecordRootElement : SerializationElementAuto
	{
		public static BlackBoxCommitStreamUpdateRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxCommitStreamUpdateRecordRootElement blackBoxCommitStreamUpdateRecordRootElement = new BlackBoxCommitStreamUpdateRecordRootElement();
			blackBoxCommitStreamUpdateRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxCommitStreamUpdateRecordRootElement;
		}

		public static BlackBoxCommitStreamUpdateRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxCommitStreamUpdateRecordRootElement blackBoxCommitStreamUpdateRecordRootElement = new BlackBoxCommitStreamUpdateRecordRootElement();
			blackBoxCommitStreamUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxCommitStreamUpdateRecordRootElement;
		}

		public static BlackBoxCommitStreamUpdateRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxCommitStreamUpdateRecordRootElement blackBoxCommitStreamUpdateRecordRootElement = new BlackBoxCommitStreamUpdateRecordRootElement();
			blackBoxCommitStreamUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxCommitStreamUpdateRecordRootElement;
		}

		public static BlackBoxCommitStreamUpdateRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxCommitStreamUpdateRecordRootElement blackBoxCommitStreamUpdateRecordRootElement = new BlackBoxCommitStreamUpdateRecordRootElement();
			blackBoxCommitStreamUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxCommitStreamUpdateRecordRootElement;
		}

		public static BlackBoxCommitStreamUpdateRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxCommitStreamUpdateRecordRootElement blackBoxCommitStreamUpdateRecordRootElement = new BlackBoxCommitStreamUpdateRecordRootElement();
			blackBoxCommitStreamUpdateRecordRootElement.ReadFromReader(reader);
			return blackBoxCommitStreamUpdateRecordRootElement;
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

	public override FormattedString DiagnosticDumpName => "BlackBoxCommitStreamUpdateRecord";

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxCommitStreamUpdateRecordRootElement(), idOfRootElement);
	}

	public BlackBoxCommitStreamUpdateRecord(BlackBoxRecordRootElement baseElement, BlackBoxCommitStreamUpdateRecordRootElement element)
		: base(baseElement)
	{
	}

	public BlackBoxCommitStreamUpdateRecord()
	{
	}

	public override object ToDiagnosticDump()
	{
		return (DiagnosticDumpTable)base.ToDiagnosticDump();
	}
}
