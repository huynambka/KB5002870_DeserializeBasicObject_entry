using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BitTwiddle;
using Cobalt.BlobStorage;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomFromFields]
public class BlackBoxBlobAggregatorCommitRecord : BlackBoxRecord, ICobaltSerializable, IDiagnosticDumpable
{
	public class BlackBoxBlobAggregatorCommitRecordRootElement : SerializationElementAuto
	{
		public TimeSpan AggregatorUpdateDuration { get; set; }

		public ulong BsnStart { get; set; }

		public TransactionContext TransactionContext { get; set; }

		public bool SingleBlobMode { get; set; }

		public bool DeleteAllExistingState { get; set; }

		public ulong ReservedMustBeZero { get; set; }

		public ulong CountOfBlobsWritten { get; set; }

		public ulong CountOfBlobsCommitted { get; set; }

		public ulong CountOfBlobsDeleted { get; set; }

		public ulong TargetBlobSize { get; set; }

		public List<ulong> BlobsWritten { get; set; }

		public List<ulong> BlobsCommitted { get; set; }

		public List<ulong> BlobsDeleted { get; set; }

		public BuildNumber BuildNumber { get; set; }

		public static BlackBoxBlobAggregatorCommitRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxBlobAggregatorCommitRecordRootElement blackBoxBlobAggregatorCommitRecordRootElement = new BlackBoxBlobAggregatorCommitRecordRootElement();
			blackBoxBlobAggregatorCommitRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxBlobAggregatorCommitRecordRootElement;
		}

		public static BlackBoxBlobAggregatorCommitRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxBlobAggregatorCommitRecordRootElement blackBoxBlobAggregatorCommitRecordRootElement = new BlackBoxBlobAggregatorCommitRecordRootElement();
			blackBoxBlobAggregatorCommitRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxBlobAggregatorCommitRecordRootElement;
		}

		public static BlackBoxBlobAggregatorCommitRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxBlobAggregatorCommitRecordRootElement blackBoxBlobAggregatorCommitRecordRootElement = new BlackBoxBlobAggregatorCommitRecordRootElement();
			blackBoxBlobAggregatorCommitRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxBlobAggregatorCommitRecordRootElement;
		}

		public static BlackBoxBlobAggregatorCommitRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxBlobAggregatorCommitRecordRootElement blackBoxBlobAggregatorCommitRecordRootElement = new BlackBoxBlobAggregatorCommitRecordRootElement();
			blackBoxBlobAggregatorCommitRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxBlobAggregatorCommitRecordRootElement;
		}

		public static BlackBoxBlobAggregatorCommitRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxBlobAggregatorCommitRecordRootElement blackBoxBlobAggregatorCommitRecordRootElement = new BlackBoxBlobAggregatorCommitRecordRootElement();
			blackBoxBlobAggregatorCommitRecordRootElement.ReadFromReader(reader);
			return blackBoxBlobAggregatorCommitRecordRootElement;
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
			AggregatorUpdateDuration = TimeSpanBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			BsnStart = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			TransactionContext = (TransactionContext)checked((int)UInt32BinarySerializer.ReadFromBinary(reader));
			if (!bitReader.CanRead(1, positionEndOfItems))
			{
				return;
			}
			SingleBlobMode = bitReader.ReadBits(1) != 0;
			if (!bitReader.CanRead(1, positionEndOfItems))
			{
				return;
			}
			DeleteAllExistingState = bitReader.ReadBits(1) != 0;
			if (!bitReader.CanRead(6, positionEndOfItems))
			{
				return;
			}
			ReservedMustBeZero = bitReader.ReadBits(6);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CountOfBlobsWritten = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CountOfBlobsCommitted = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CountOfBlobsDeleted = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			TargetBlobSize = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			int num = Primitives.ReadInt32Count(reader);
			BlobsWritten = new List<ulong>(num);
			checked
			{
				for (int i = 0; i < num; i++)
				{
					ulong item = UInt64BinarySerializer.ReadFromBinary(reader);
					BlobsWritten.Add(item);
				}
				if (reader.LogicalPosition >= positionEndOfItems)
				{
					return;
				}
				int num2 = Primitives.ReadInt32Count(reader);
				BlobsCommitted = new List<ulong>(num2);
				for (int j = 0; j < num2; j++)
				{
					ulong item2 = UInt64BinarySerializer.ReadFromBinary(reader);
					BlobsCommitted.Add(item2);
				}
				if (reader.LogicalPosition < positionEndOfItems)
				{
					int num3 = Primitives.ReadInt32Count(reader);
					BlobsDeleted = new List<ulong>(num3);
					for (int k = 0; k < num3; k++)
					{
						ulong item3 = UInt64BinarySerializer.ReadFromBinary(reader);
						BlobsDeleted.Add(item3);
					}
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
			TimeSpanBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, AggregatorUpdateDuration);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, BsnStart);
			UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((uint)TransactionContext));
			bitWriter.WriteBits((ulong)(SingleBlobMode ? 1 : 0), 1);
			bitWriter.WriteBits((ulong)(DeleteAllExistingState ? 1 : 0), 1);
			bitWriter.WriteBits(ReservedMustBeZero, 6);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfBlobsWritten);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfBlobsCommitted);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfBlobsDeleted);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TargetBlobSize);
			checked
			{
				if (BlobsWritten != null)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)BlobsWritten.Count);
					foreach (ulong item in BlobsWritten)
					{
						UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, item);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
				}
				if (BlobsCommitted != null)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)BlobsCommitted.Count);
					foreach (ulong item2 in BlobsCommitted)
					{
						UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, item2);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
				}
				if (BlobsDeleted != null)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)BlobsDeleted.Count);
					foreach (ulong item3 in BlobsDeleted)
					{
						UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, item3);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
				}
				_ = BuildNumber;
				BuildNumber.Serialize(writer, 1);
			}
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += TimeSpanBinarySerializer.GetBinarySerializedSize(AggregatorUpdateDuration);
					num += UInt64BinarySerializer.GetBinarySerializedSize(BsnStart);
					num += UInt32BinarySerializer.GetBinarySerializedSize((uint)TransactionContext);
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfBlobsWritten);
					num++;
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfBlobsCommitted);
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfBlobsDeleted);
					num += UInt64BinarySerializer.GetBinarySerializedSize(TargetBlobSize);
					if (BlobsWritten != null)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)BlobsWritten.Count);
						foreach (ulong item in BlobsWritten)
						{
							num += UInt64BinarySerializer.GetBinarySerializedSize(item);
						}
					}
					else
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
					}
					if (BlobsCommitted != null)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)BlobsCommitted.Count);
						foreach (ulong item2 in BlobsCommitted)
						{
							num += UInt64BinarySerializer.GetBinarySerializedSize(item2);
						}
					}
					else
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
					}
					if (BlobsDeleted != null)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)BlobsDeleted.Count);
						foreach (ulong item3 in BlobsDeleted)
						{
							num += UInt64BinarySerializer.GetBinarySerializedSize(item3);
						}
					}
					else
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
					}
					return num;
				}
				throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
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
					BuildNumber = BuildNumber.Deserialize(serializationReader);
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

	public TimeSpan AggregatorUpdateDuration { get; set; }

	public ulong BsnStart { get; set; }

	public TransactionContext TransactionContext { get; set; }

	public ulong CountOfBlobsWritten { get; set; }

	public ulong CountOfBlobsCommitted { get; set; }

	public ulong CountOfBlobsDeleted { get; set; }

	public List<ulong> BlobsWritten { get; set; }

	public List<ulong> BlobsCommitted { get; set; }

	public List<ulong> BlobsDeleted { get; set; }

	public bool SingleBlobMode { get; set; }

	public bool DeleteAllExistingState { get; set; }

	public ulong TargetBlobSize { get; set; }

	public BuildNumber BuildNumber { get; set; }

	public override FormattedString DiagnosticDumpName => "BlackBoxBlobAggregatorCommitRecord";

	public BlackBoxBlobAggregatorCommitRecord()
	{
	}

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxBlobAggregatorCommitRecordRootElement
		{
			AggregatorUpdateDuration = AggregatorUpdateDuration,
			BsnStart = BsnStart,
			TransactionContext = TransactionContext,
			SingleBlobMode = SingleBlobMode,
			DeleteAllExistingState = DeleteAllExistingState,
			CountOfBlobsWritten = CountOfBlobsWritten,
			CountOfBlobsCommitted = CountOfBlobsCommitted,
			CountOfBlobsDeleted = CountOfBlobsDeleted,
			TargetBlobSize = TargetBlobSize,
			BuildNumber = BuildNumber,
			BlobsWritten = BlobsWritten,
			BlobsCommitted = BlobsCommitted,
			BlobsDeleted = BlobsDeleted
		}, idOfRootElement);
	}

	public BlackBoxBlobAggregatorCommitRecord(BlackBoxRecordRootElement baseElement, BlackBoxBlobAggregatorCommitRecordRootElement element)
		: base(baseElement)
	{
		AggregatorUpdateDuration = element.AggregatorUpdateDuration;
		BsnStart = element.BsnStart;
		TransactionContext = element.TransactionContext;
		SingleBlobMode = element.SingleBlobMode;
		DeleteAllExistingState = element.DeleteAllExistingState;
		CountOfBlobsWritten = element.CountOfBlobsWritten;
		CountOfBlobsCommitted = element.CountOfBlobsCommitted;
		CountOfBlobsDeleted = element.CountOfBlobsDeleted;
		TargetBlobSize = element.TargetBlobSize;
		BuildNumber = element.BuildNumber;
		BlobsWritten = element.BlobsWritten;
		BlobsCommitted = element.BlobsCommitted;
		BlobsDeleted = element.BlobsDeleted;
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = (DiagnosticDumpTable)base.ToDiagnosticDump();
		diagnosticDumpTable.AddRow("AggregatorUpdateDuration", AggregatorUpdateDuration);
		diagnosticDumpTable.AddRow("BsnStart", BsnStart);
		diagnosticDumpTable.AddRow("TransactionContext", TransactionContext);
		diagnosticDumpTable.AddRow("SingleBlobMode", SingleBlobMode);
		diagnosticDumpTable.AddRow("DeleteAllExistingState", DeleteAllExistingState);
		diagnosticDumpTable.AddRow("CountOfBlobsWritten", CountOfBlobsWritten);
		diagnosticDumpTable.AddRow("CountOfBlobsCommitted", CountOfBlobsCommitted);
		diagnosticDumpTable.AddRow("CountOfBlobsDeleted", CountOfBlobsDeleted);
		diagnosticDumpTable.AddRow("TargetBlobSize", TargetBlobSize);
		diagnosticDumpTable.AddRow("BuildNumber", BuildNumber);
		diagnosticDumpTable.AddRow("BlobsWritten", BlobsWritten);
		diagnosticDumpTable.AddRow("BlobsCommitted", BlobsCommitted);
		diagnosticDumpTable.AddRow("BlobsDeleted", BlobsDeleted);
		return diagnosticDumpTable;
	}
}
