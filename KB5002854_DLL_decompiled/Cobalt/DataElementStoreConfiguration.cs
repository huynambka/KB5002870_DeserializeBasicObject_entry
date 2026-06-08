using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomFromFields]
public class DataElementStoreConfiguration : ICobaltSerializable, IDiagnosticDumpable
{
	public class Builder
	{
		public bool DisableReads { get; set; }

		public bool DisableWrites { get; set; }

		public Builder()
		{
		}

		public Builder(DataElementStoreConfiguration storeConfiguration)
		{
			DisableReads = storeConfiguration.DisableReads;
			DisableWrites = storeConfiguration.DisableWrites;
		}

		public DataElementStoreConfiguration FinishBuild()
		{
			return new DataElementStoreConfiguration(DisableReads, DisableWrites);
		}
	}

	public class DataElementStoreConfigurationRootElement : SerializationElementAuto
	{
		public bool DisableReads { get; set; }

		public bool DisableWrites { get; set; }

		public ulong ReservedMustBeZero { get; set; }

		public static DataElementStoreConfigurationRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			DataElementStoreConfigurationRootElement dataElementStoreConfigurationRootElement = new DataElementStoreConfigurationRootElement();
			dataElementStoreConfigurationRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return dataElementStoreConfigurationRootElement;
		}

		public static DataElementStoreConfigurationRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			DataElementStoreConfigurationRootElement dataElementStoreConfigurationRootElement = new DataElementStoreConfigurationRootElement();
			dataElementStoreConfigurationRootElement.ReadFromReader(binarySerializationReader);
			return dataElementStoreConfigurationRootElement;
		}

		public static DataElementStoreConfigurationRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			DataElementStoreConfigurationRootElement dataElementStoreConfigurationRootElement = new DataElementStoreConfigurationRootElement();
			dataElementStoreConfigurationRootElement.ReadFromReader(binarySerializationReader);
			return dataElementStoreConfigurationRootElement;
		}

		public static DataElementStoreConfigurationRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			DataElementStoreConfigurationRootElement dataElementStoreConfigurationRootElement = new DataElementStoreConfigurationRootElement();
			dataElementStoreConfigurationRootElement.ReadFromReader(binarySerializationReader);
			return dataElementStoreConfigurationRootElement;
		}

		public static DataElementStoreConfigurationRootElement Deserialize(SerializationReader reader)
		{
			DataElementStoreConfigurationRootElement dataElementStoreConfigurationRootElement = new DataElementStoreConfigurationRootElement();
			dataElementStoreConfigurationRootElement.ReadFromReader(reader);
			return dataElementStoreConfigurationRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId != 0)
			{
				return;
			}
			BitReader bitReader = new BitReader(reader);
			if (!bitReader.CanRead(1, positionEndOfItems))
			{
				return;
			}
			DisableReads = bitReader.ReadBits(1) != 0;
			if (bitReader.CanRead(1, positionEndOfItems))
			{
				DisableWrites = bitReader.ReadBits(1) != 0;
				if (bitReader.CanRead(6, positionEndOfItems))
				{
					ReservedMustBeZero = bitReader.ReadBits(6);
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
			bitWriter.WriteBits((ulong)(DisableReads ? 1 : 0), 1);
			bitWriter.WriteBits((ulong)(DisableWrites ? 1 : 0), 1);
			bitWriter.WriteBits(ReservedMustBeZero, 6);
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				return checked(num + 1);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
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

	public bool DisableReads { get; private set; }

	public bool DisableWrites { get; private set; }

	public FormattedString DiagnosticDumpName => "DataElementStoreConfiguration";

	public DataElementStoreConfiguration(bool disableReads, bool disableWrites)
	{
		DisableReads = disableReads;
		DisableWrites = disableWrites;
	}

	public static DataElementStoreConfiguration Deserialize(SerializationReader reader)
	{
		DataElementStoreConfigurationRootElement element = DataElementStoreConfigurationRootElement.Deserialize(reader);
		return new DataElementStoreConfiguration(element);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new DataElementStoreConfigurationRootElement
		{
			DisableReads = DisableReads,
			DisableWrites = DisableWrites
		}, idOfRootElement);
	}

	protected DataElementStoreConfiguration(DataElementStoreConfigurationRootElement element)
	{
		DisableReads = element.DisableReads;
		DisableWrites = element.DisableWrites;
	}

	public DataElementStoreConfiguration()
	{
	}

	public DataElementStoreConfiguration Clone()
	{
		DataElementStoreConfiguration dataElementStoreConfiguration = new DataElementStoreConfiguration();
		dataElementStoreConfiguration.DisableReads = DisableReads;
		dataElementStoreConfiguration.DisableWrites = DisableWrites;
		return dataElementStoreConfiguration;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("DisableReads", DisableReads);
		diagnosticDumpTable.AddRow("DisableWrites", DisableWrites);
		return diagnosticDumpTable;
	}
}
