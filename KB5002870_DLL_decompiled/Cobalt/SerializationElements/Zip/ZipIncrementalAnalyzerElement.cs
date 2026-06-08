using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.Zip;

public class ZipIncrementalAnalyzerElement : SerializationElementAuto
{
	public ZipIncrementalAnalyzer.AnalysisState State { get; set; }

	public Atom BufferedData { get; set; }

	public long ChunkLocationAdjust { get; set; }

	public ulong PendingDataByteCount { get; set; }

	public bool ComplexFile { get; set; }

	public bool FoundAnyZipHeaders { get; set; }

	public bool FoundZipCentralDirectory { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public UnitOfChange PendingUnitOfChangeHeader { get; set; }

	public UnitOfChange PendingUnitOfChangeData { get; set; }

	public UnitOfChangeAnalysis.Config Config { get; set; }

	public static ZipIncrementalAnalyzerElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ZipIncrementalAnalyzerElement zipIncrementalAnalyzerElement = new ZipIncrementalAnalyzerElement();
		zipIncrementalAnalyzerElement.ReadFromReader(new BinarySerializationReader(reader));
		return zipIncrementalAnalyzerElement;
	}

	public static ZipIncrementalAnalyzerElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ZipIncrementalAnalyzerElement zipIncrementalAnalyzerElement = new ZipIncrementalAnalyzerElement();
		zipIncrementalAnalyzerElement.ReadFromReader(binarySerializationReader);
		return zipIncrementalAnalyzerElement;
	}

	public static ZipIncrementalAnalyzerElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ZipIncrementalAnalyzerElement zipIncrementalAnalyzerElement = new ZipIncrementalAnalyzerElement();
		zipIncrementalAnalyzerElement.ReadFromReader(binarySerializationReader);
		return zipIncrementalAnalyzerElement;
	}

	public static ZipIncrementalAnalyzerElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ZipIncrementalAnalyzerElement zipIncrementalAnalyzerElement = new ZipIncrementalAnalyzerElement();
		zipIncrementalAnalyzerElement.ReadFromReader(binarySerializationReader);
		return zipIncrementalAnalyzerElement;
	}

	public static ZipIncrementalAnalyzerElement Deserialize(SerializationReader reader)
	{
		ZipIncrementalAnalyzerElement zipIncrementalAnalyzerElement = new ZipIncrementalAnalyzerElement();
		zipIncrementalAnalyzerElement.ReadFromReader(reader);
		return zipIncrementalAnalyzerElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0)
		{
			return;
		}
		BitReader bitReader = new BitReader(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		State = (ZipIncrementalAnalyzer.AnalysisState)checked((int)UInt32BinarySerializer.ReadFromBinary(reader));
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		BufferedData = Atom.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ChunkLocationAdjust = Primitives.ReadInt64(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		PendingDataByteCount = UInt64BinarySerializer.ReadFromBinary(reader);
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		ComplexFile = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		FoundAnyZipHeaders = bitReader.ReadBits(1) != 0;
		if (bitReader.CanRead(1, positionEndOfItems))
		{
			FoundZipCentralDirectory = bitReader.ReadBits(1) != 0;
			if (bitReader.CanRead(5, positionEndOfItems))
			{
				ReservedMustBeZero = bitReader.ReadBits(5);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((uint)State));
		Atom.WriteToBinary(binaryWriter.BinaryWriter, BufferedData);
		Primitives.WriteInt64(binaryWriter.BinaryWriter, ChunkLocationAdjust);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, PendingDataByteCount);
		bitWriter.WriteBits((ulong)(ComplexFile ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(FoundAnyZipHeaders ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(FoundZipCentralDirectory ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 5);
		if (PendingUnitOfChangeHeader != null)
		{
			PendingUnitOfChangeHeader.Serialize(writer, 1);
		}
		if (PendingUnitOfChangeData != null)
		{
			PendingUnitOfChangeData.Serialize(writer, 2);
		}
		if (Config != null)
		{
			Config.Serialize(writer, 3, 0);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt32BinarySerializer.GetBinarySerializedSize((uint)State);
				num += Atom.GetBinarySerializedSize(BufferedData);
				num += Primitives.SerializedSizeOfInt64(ChunkLocationAdjust);
				num += UInt64BinarySerializer.GetBinarySerializedSize(PendingDataByteCount);
				return num + 1;
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 1:
				PendingUnitOfChangeHeader = UnitOfChange.Deserialize(serializationReader);
				break;
			case 2:
				PendingUnitOfChangeData = UnitOfChange.Deserialize(serializationReader);
				break;
			case 3:
				Config = UnitOfChangeAnalysis.Config.Deserialize(serializationReader);
				break;
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(DelayLoadedSerializationElement);
		case 2:
			return typeof(DelayLoadedSerializationElement);
		case 3:
			return typeof(DelayLoadedSerializationElement);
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
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
