using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBoxCreateStreamUpdateSessionRecord : BlackBoxRecord, ICobaltSerializable, IDiagnosticDumpable
{
	public class BlackBoxCreateStreamUpdateSessionRecordRootElement : SerializationElementAuto
	{
		public static BlackBoxCreateStreamUpdateSessionRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxCreateStreamUpdateSessionRecordRootElement blackBoxCreateStreamUpdateSessionRecordRootElement = new BlackBoxCreateStreamUpdateSessionRecordRootElement();
			blackBoxCreateStreamUpdateSessionRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxCreateStreamUpdateSessionRecordRootElement;
		}

		public static BlackBoxCreateStreamUpdateSessionRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxCreateStreamUpdateSessionRecordRootElement blackBoxCreateStreamUpdateSessionRecordRootElement = new BlackBoxCreateStreamUpdateSessionRecordRootElement();
			blackBoxCreateStreamUpdateSessionRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxCreateStreamUpdateSessionRecordRootElement;
		}

		public static BlackBoxCreateStreamUpdateSessionRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxCreateStreamUpdateSessionRecordRootElement blackBoxCreateStreamUpdateSessionRecordRootElement = new BlackBoxCreateStreamUpdateSessionRecordRootElement();
			blackBoxCreateStreamUpdateSessionRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxCreateStreamUpdateSessionRecordRootElement;
		}

		public static BlackBoxCreateStreamUpdateSessionRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxCreateStreamUpdateSessionRecordRootElement blackBoxCreateStreamUpdateSessionRecordRootElement = new BlackBoxCreateStreamUpdateSessionRecordRootElement();
			blackBoxCreateStreamUpdateSessionRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxCreateStreamUpdateSessionRecordRootElement;
		}

		public static BlackBoxCreateStreamUpdateSessionRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxCreateStreamUpdateSessionRecordRootElement blackBoxCreateStreamUpdateSessionRecordRootElement = new BlackBoxCreateStreamUpdateSessionRecordRootElement();
			blackBoxCreateStreamUpdateSessionRecordRootElement.ReadFromReader(reader);
			return blackBoxCreateStreamUpdateSessionRecordRootElement;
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

	public override FormattedString DiagnosticDumpName => "BlackBoxCreateStreamUpdateSessionRecord";

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxCreateStreamUpdateSessionRecordRootElement(), idOfRootElement);
	}

	public BlackBoxCreateStreamUpdateSessionRecord(BlackBoxRecordRootElement baseElement, BlackBoxCreateStreamUpdateSessionRecordRootElement element)
		: base(baseElement)
	{
	}

	public BlackBoxCreateStreamUpdateSessionRecord()
	{
	}

	public override object ToDiagnosticDump()
	{
		return (DiagnosticDumpTable)base.ToDiagnosticDump();
	}
}
