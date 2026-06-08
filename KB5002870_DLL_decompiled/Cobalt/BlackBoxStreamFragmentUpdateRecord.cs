using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBoxStreamFragmentUpdateRecord : BlackBoxRecord, ICobaltSerializable, IDiagnosticDumpable
{
	public class BlackBoxStreamFragmentUpdateRecordRootElement : SerializationElementAuto
	{
		public static BlackBoxStreamFragmentUpdateRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxStreamFragmentUpdateRecordRootElement blackBoxStreamFragmentUpdateRecordRootElement = new BlackBoxStreamFragmentUpdateRecordRootElement();
			blackBoxStreamFragmentUpdateRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxStreamFragmentUpdateRecordRootElement;
		}

		public static BlackBoxStreamFragmentUpdateRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxStreamFragmentUpdateRecordRootElement blackBoxStreamFragmentUpdateRecordRootElement = new BlackBoxStreamFragmentUpdateRecordRootElement();
			blackBoxStreamFragmentUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxStreamFragmentUpdateRecordRootElement;
		}

		public static BlackBoxStreamFragmentUpdateRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxStreamFragmentUpdateRecordRootElement blackBoxStreamFragmentUpdateRecordRootElement = new BlackBoxStreamFragmentUpdateRecordRootElement();
			blackBoxStreamFragmentUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxStreamFragmentUpdateRecordRootElement;
		}

		public static BlackBoxStreamFragmentUpdateRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxStreamFragmentUpdateRecordRootElement blackBoxStreamFragmentUpdateRecordRootElement = new BlackBoxStreamFragmentUpdateRecordRootElement();
			blackBoxStreamFragmentUpdateRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxStreamFragmentUpdateRecordRootElement;
		}

		public static BlackBoxStreamFragmentUpdateRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxStreamFragmentUpdateRecordRootElement blackBoxStreamFragmentUpdateRecordRootElement = new BlackBoxStreamFragmentUpdateRecordRootElement();
			blackBoxStreamFragmentUpdateRecordRootElement.ReadFromReader(reader);
			return blackBoxStreamFragmentUpdateRecordRootElement;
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

	public override FormattedString DiagnosticDumpName => "BlackBoxStreamFragmentUpdateRecord";

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxStreamFragmentUpdateRecordRootElement(), idOfRootElement);
	}

	public BlackBoxStreamFragmentUpdateRecord(BlackBoxRecordRootElement baseElement, BlackBoxStreamFragmentUpdateRecordRootElement element)
		: base(baseElement)
	{
	}

	public BlackBoxStreamFragmentUpdateRecord()
	{
	}

	public override object ToDiagnosticDump()
	{
		return (DiagnosticDumpTable)base.ToDiagnosticDump();
	}
}
