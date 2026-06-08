using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBoxDataElementGraphRecord : BlackBoxRecord, ICobaltSerializable, IDiagnosticDumpable
{
	public class Builder : BlackBoxDataElementGraphRecord
	{
		private readonly bool _highVerbosity;

		public Builder(bool highVerbosity)
		{
			_highVerbosity = highVerbosity;
			if (_highVerbosity)
			{
				base.DataElementsAdded = new List<DataElementId>();
				base.DataElementsDeleted = new List<DataElementId>();
				base.IndexNodesUpdated = new List<IndexNodeId>();
				base.IndexNodesDeleted = new List<IndexNodeId>();
				base.MultiSessionKeyCommits = new List<IndexNodeId>();
				base.DataElementsOrphanedToExtendedCoherency = new List<DataElementId>();
				base.ExtendedCoherencyDataElementsDeleted = new List<DataElementId>();
				base.MultiSessionDataElementCommits = new List<DataElementId>();
			}
		}

		public void AddExtendedCoherencyDataElementsDeleted(DataElementId id)
		{
			checked
			{
				base.CountOfExtendedCoherencyDataElementsDeleted++;
				if (_highVerbosity)
				{
					base.ExtendedCoherencyDataElementsDeleted.Add(id);
				}
			}
		}

		public void AddMultiSessionDataElementCommits(DataElementId id, ulong sizeInBytes)
		{
			checked
			{
				base.CountOfMultiSessionDataElementCommits++;
				base.CountOfDataElementMultiSessionBytesCommitted += sizeInBytes;
				if (_highVerbosity)
				{
					base.MultiSessionDataElementCommits.Add(id);
				}
			}
		}

		public void AddMultiSessionKeyCommits(IndexNodeId indexNodeId)
		{
			checked
			{
				base.CountOfMultiSessionKeyCommits++;
				if (_highVerbosity)
				{
					base.MultiSessionKeyCommits.Add(indexNodeId);
				}
			}
		}

		public void AddDataElementsOrphanedToExtendedCoherency(DataElementId id)
		{
			checked
			{
				base.CountOfDataElementsOrphanedToExtendedCoherency++;
				if (_highVerbosity)
				{
					base.DataElementsOrphanedToExtendedCoherency.Add(id);
				}
			}
		}

		public void AddDataElementsDeleted(DataElementId id, ulong sizeInBytes)
		{
			checked
			{
				base.CountOfDataElementsDeleted++;
				base.CountOfDataElementBytesDeleted += sizeInBytes;
				if (_highVerbosity)
				{
					base.DataElementsDeleted.Add(id);
				}
			}
		}

		public void AddIndexNodesDeleted(IndexNodeId indexNodeId)
		{
			checked
			{
				base.CountOfIndexNodesDeleted++;
				if (_highVerbosity)
				{
					base.IndexNodesDeleted.Add(indexNodeId);
				}
			}
		}

		public void AddIndexNodesUpdated(IndexNodeId indexNodeId)
		{
			checked
			{
				base.CountOfIndexNodesUpdated++;
				if (_highVerbosity)
				{
					base.IndexNodesUpdated.Add(indexNodeId);
				}
			}
		}
	}

	public class BlackBoxDataElementGraphRecordRootElement : SerializationElementAuto
	{
		public bool ExtendedCoherencyWrite { get; set; }

		public bool OverwroteExtendedCoherencyChanges { get; set; }

		public ulong ReservedMustBeZero { get; set; }

		public ulong CountOfDataElementsAdded { get; set; }

		public ulong CountOfDataElementsDeleted { get; set; }

		public ulong CountOfIndexNodesUpdated { get; set; }

		public ulong CountOfIndexNodesDeleted { get; set; }

		public ulong CountOfMultiSessionKeyCommits { get; set; }

		public ulong CountOfDataElementsOrphanedToExtendedCoherency { get; set; }

		public ulong CountOfExtendedCoherencyDataElementsDeleted { get; set; }

		public ulong CountOfMultiSessionDataElementCommits { get; set; }

		public List<DataElementId> DataElementsAdded { get; set; }

		public List<DataElementId> DataElementsDeleted { get; set; }

		public List<IndexNodeId> IndexNodesUpdated { get; set; }

		public List<IndexNodeId> IndexNodesDeleted { get; set; }

		public List<IndexNodeId> MultiSessionKeyCommits { get; set; }

		public List<DataElementId> DataElementsOrphanedToExtendedCoherency { get; set; }

		public List<DataElementId> ExtendedCoherencyDataElementsDeleted { get; set; }

		public List<DataElementId> MultiSessionDataElementCommits { get; set; }

		public ulong CountOfDataElementBytesAdded { get; set; }

		public ulong CountOfDataElementBytesDeleted { get; set; }

		public ulong CountOfDataElementMultiSessionBytesCommitted { get; set; }

		public UserAgent UserAgent { get; set; }

		public static BlackBoxDataElementGraphRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxDataElementGraphRecordRootElement blackBoxDataElementGraphRecordRootElement = new BlackBoxDataElementGraphRecordRootElement();
			blackBoxDataElementGraphRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxDataElementGraphRecordRootElement;
		}

		public static BlackBoxDataElementGraphRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxDataElementGraphRecordRootElement blackBoxDataElementGraphRecordRootElement = new BlackBoxDataElementGraphRecordRootElement();
			blackBoxDataElementGraphRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxDataElementGraphRecordRootElement;
		}

		public static BlackBoxDataElementGraphRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxDataElementGraphRecordRootElement blackBoxDataElementGraphRecordRootElement = new BlackBoxDataElementGraphRecordRootElement();
			blackBoxDataElementGraphRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxDataElementGraphRecordRootElement;
		}

		public static BlackBoxDataElementGraphRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxDataElementGraphRecordRootElement blackBoxDataElementGraphRecordRootElement = new BlackBoxDataElementGraphRecordRootElement();
			blackBoxDataElementGraphRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxDataElementGraphRecordRootElement;
		}

		public static BlackBoxDataElementGraphRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxDataElementGraphRecordRootElement blackBoxDataElementGraphRecordRootElement = new BlackBoxDataElementGraphRecordRootElement();
			blackBoxDataElementGraphRecordRootElement.ReadFromReader(reader);
			return blackBoxDataElementGraphRecordRootElement;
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
			ExtendedCoherencyWrite = bitReader.ReadBits(1) != 0;
			if (!bitReader.CanRead(1, positionEndOfItems))
			{
				return;
			}
			OverwroteExtendedCoherencyChanges = bitReader.ReadBits(1) != 0;
			if (!bitReader.CanRead(6, positionEndOfItems))
			{
				return;
			}
			ReservedMustBeZero = bitReader.ReadBits(6);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CountOfDataElementsAdded = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CountOfDataElementsDeleted = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CountOfIndexNodesUpdated = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CountOfIndexNodesDeleted = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CountOfMultiSessionKeyCommits = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CountOfDataElementsOrphanedToExtendedCoherency = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CountOfExtendedCoherencyDataElementsDeleted = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CountOfMultiSessionDataElementCommits = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			int num = Primitives.ReadInt32Count(reader);
			DataElementsAdded = new List<DataElementId>(num);
			checked
			{
				for (int i = 0; i < num; i++)
				{
					DataElementId item = DataElementId.ReadFromBinary(reader);
					DataElementsAdded.Add(item);
				}
				if (reader.LogicalPosition >= positionEndOfItems)
				{
					return;
				}
				int num2 = Primitives.ReadInt32Count(reader);
				DataElementsDeleted = new List<DataElementId>(num2);
				for (int j = 0; j < num2; j++)
				{
					DataElementId item2 = DataElementId.ReadFromBinary(reader);
					DataElementsDeleted.Add(item2);
				}
				if (reader.LogicalPosition >= positionEndOfItems)
				{
					return;
				}
				int num3 = Primitives.ReadInt32Count(reader);
				IndexNodesUpdated = new List<IndexNodeId>(num3);
				for (int k = 0; k < num3; k++)
				{
					IndexNodeId item3 = IndexNodeId.ReadFromBinary(reader);
					IndexNodesUpdated.Add(item3);
				}
				if (reader.LogicalPosition >= positionEndOfItems)
				{
					return;
				}
				int num4 = Primitives.ReadInt32Count(reader);
				IndexNodesDeleted = new List<IndexNodeId>(num4);
				for (int l = 0; l < num4; l++)
				{
					IndexNodeId item4 = IndexNodeId.ReadFromBinary(reader);
					IndexNodesDeleted.Add(item4);
				}
				if (reader.LogicalPosition >= positionEndOfItems)
				{
					return;
				}
				int num5 = Primitives.ReadInt32Count(reader);
				MultiSessionKeyCommits = new List<IndexNodeId>(num5);
				for (int m = 0; m < num5; m++)
				{
					IndexNodeId item5 = IndexNodeId.ReadFromBinary(reader);
					MultiSessionKeyCommits.Add(item5);
				}
				if (reader.LogicalPosition >= positionEndOfItems)
				{
					return;
				}
				int num6 = Primitives.ReadInt32Count(reader);
				DataElementsOrphanedToExtendedCoherency = new List<DataElementId>(num6);
				for (int n = 0; n < num6; n++)
				{
					DataElementId item6 = DataElementId.ReadFromBinary(reader);
					DataElementsOrphanedToExtendedCoherency.Add(item6);
				}
				if (reader.LogicalPosition >= positionEndOfItems)
				{
					return;
				}
				int num7 = Primitives.ReadInt32Count(reader);
				ExtendedCoherencyDataElementsDeleted = new List<DataElementId>(num7);
				for (int num8 = 0; num8 < num7; num8++)
				{
					DataElementId item7 = DataElementId.ReadFromBinary(reader);
					ExtendedCoherencyDataElementsDeleted.Add(item7);
				}
				if (reader.LogicalPosition >= positionEndOfItems)
				{
					return;
				}
				int num9 = Primitives.ReadInt32Count(reader);
				MultiSessionDataElementCommits = new List<DataElementId>(num9);
				for (int num10 = 0; num10 < num9; num10++)
				{
					DataElementId item8 = DataElementId.ReadFromBinary(reader);
					MultiSessionDataElementCommits.Add(item8);
				}
				if (reader.LogicalPosition >= positionEndOfItems)
				{
					return;
				}
				CountOfDataElementBytesAdded = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					CountOfDataElementBytesDeleted = UInt64BinarySerializer.ReadFromBinary(reader);
					if (reader.LogicalPosition < positionEndOfItems)
					{
						CountOfDataElementMultiSessionBytesCommitted = UInt64BinarySerializer.ReadFromBinary(reader);
					}
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
			bitWriter.WriteBits((ulong)(ExtendedCoherencyWrite ? 1 : 0), 1);
			bitWriter.WriteBits((ulong)(OverwroteExtendedCoherencyChanges ? 1 : 0), 1);
			bitWriter.WriteBits(ReservedMustBeZero, 6);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfDataElementsAdded);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfDataElementsDeleted);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfIndexNodesUpdated);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfIndexNodesDeleted);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfMultiSessionKeyCommits);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfDataElementsOrphanedToExtendedCoherency);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfExtendedCoherencyDataElementsDeleted);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfMultiSessionDataElementCommits);
			checked
			{
				if (DataElementsAdded != null)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)DataElementsAdded.Count);
					foreach (DataElementId item in DataElementsAdded)
					{
						DataElementId.WriteToBinary(binaryWriter.BinaryWriter, item);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
				}
				if (DataElementsDeleted != null)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)DataElementsDeleted.Count);
					foreach (DataElementId item2 in DataElementsDeleted)
					{
						DataElementId.WriteToBinary(binaryWriter.BinaryWriter, item2);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
				}
				if (IndexNodesUpdated != null)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)IndexNodesUpdated.Count);
					foreach (IndexNodeId item3 in IndexNodesUpdated)
					{
						IndexNodeId.WriteToBinary(binaryWriter.BinaryWriter, item3);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
				}
				if (IndexNodesDeleted != null)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)IndexNodesDeleted.Count);
					foreach (IndexNodeId item4 in IndexNodesDeleted)
					{
						IndexNodeId.WriteToBinary(binaryWriter.BinaryWriter, item4);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
				}
				if (MultiSessionKeyCommits != null)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)MultiSessionKeyCommits.Count);
					foreach (IndexNodeId multiSessionKeyCommit in MultiSessionKeyCommits)
					{
						IndexNodeId.WriteToBinary(binaryWriter.BinaryWriter, multiSessionKeyCommit);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
				}
				if (DataElementsOrphanedToExtendedCoherency != null)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)DataElementsOrphanedToExtendedCoherency.Count);
					foreach (DataElementId item5 in DataElementsOrphanedToExtendedCoherency)
					{
						DataElementId.WriteToBinary(binaryWriter.BinaryWriter, item5);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
				}
				if (ExtendedCoherencyDataElementsDeleted != null)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)ExtendedCoherencyDataElementsDeleted.Count);
					foreach (DataElementId item6 in ExtendedCoherencyDataElementsDeleted)
					{
						DataElementId.WriteToBinary(binaryWriter.BinaryWriter, item6);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
				}
				if (MultiSessionDataElementCommits != null)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (ulong)MultiSessionDataElementCommits.Count);
					foreach (DataElementId multiSessionDataElementCommit in MultiSessionDataElementCommits)
					{
						DataElementId.WriteToBinary(binaryWriter.BinaryWriter, multiSessionDataElementCommit);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
				}
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfDataElementBytesAdded);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfDataElementBytesDeleted);
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CountOfDataElementMultiSessionBytesCommitted);
				if (UserAgent != null)
				{
					UserAgent.Serialize(writer, 1);
				}
			}
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfDataElementsAdded);
					num++;
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfDataElementsDeleted);
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfIndexNodesUpdated);
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfIndexNodesDeleted);
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfMultiSessionKeyCommits);
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfDataElementsOrphanedToExtendedCoherency);
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfExtendedCoherencyDataElementsDeleted);
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfMultiSessionDataElementCommits);
					if (DataElementsAdded != null)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)DataElementsAdded.Count);
						foreach (DataElementId item in DataElementsAdded)
						{
							num += DataElementId.GetBinarySerializedSize(item);
						}
					}
					else
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
					}
					if (DataElementsDeleted != null)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)DataElementsDeleted.Count);
						foreach (DataElementId item2 in DataElementsDeleted)
						{
							num += DataElementId.GetBinarySerializedSize(item2);
						}
					}
					else
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
					}
					if (IndexNodesUpdated != null)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)IndexNodesUpdated.Count);
						foreach (IndexNodeId item3 in IndexNodesUpdated)
						{
							num += IndexNodeId.GetBinarySerializedSize(item3);
						}
					}
					else
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
					}
					if (IndexNodesDeleted != null)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)IndexNodesDeleted.Count);
						foreach (IndexNodeId item4 in IndexNodesDeleted)
						{
							num += IndexNodeId.GetBinarySerializedSize(item4);
						}
					}
					else
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
					}
					if (MultiSessionKeyCommits != null)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)MultiSessionKeyCommits.Count);
						foreach (IndexNodeId multiSessionKeyCommit in MultiSessionKeyCommits)
						{
							num += IndexNodeId.GetBinarySerializedSize(multiSessionKeyCommit);
						}
					}
					else
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
					}
					if (DataElementsOrphanedToExtendedCoherency != null)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)DataElementsOrphanedToExtendedCoherency.Count);
						foreach (DataElementId item5 in DataElementsOrphanedToExtendedCoherency)
						{
							num += DataElementId.GetBinarySerializedSize(item5);
						}
					}
					else
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
					}
					if (ExtendedCoherencyDataElementsDeleted != null)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)ExtendedCoherencyDataElementsDeleted.Count);
						foreach (DataElementId item6 in ExtendedCoherencyDataElementsDeleted)
						{
							num += DataElementId.GetBinarySerializedSize(item6);
						}
					}
					else
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
					}
					if (MultiSessionDataElementCommits != null)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)MultiSessionDataElementCommits.Count);
						foreach (DataElementId multiSessionDataElementCommit in MultiSessionDataElementCommits)
						{
							num += DataElementId.GetBinarySerializedSize(multiSessionDataElementCommit);
						}
					}
					else
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
					}
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfDataElementBytesAdded);
					num += UInt64BinarySerializer.GetBinarySerializedSize(CountOfDataElementBytesDeleted);
					return num + UInt64BinarySerializer.GetBinarySerializedSize(CountOfDataElementMultiSessionBytesCommitted);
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
					UserAgent = UserAgent.Deserialize(serializationReader);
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

	public UserAgent UserAgent { get; set; }

	public bool ExtendedCoherencyWrite { get; set; }

	public bool OverwroteExtendedCoherencyChanges { get; set; }

	public ulong CountOfDataElementsAdded { get; set; }

	public ulong CountOfDataElementsDeleted { get; set; }

	public ulong CountOfIndexNodesUpdated { get; set; }

	public ulong CountOfIndexNodesDeleted { get; set; }

	public ulong CountOfMultiSessionKeyCommits { get; set; }

	public ulong CountOfDataElementsOrphanedToExtendedCoherency { get; set; }

	public ulong CountOfExtendedCoherencyDataElementsDeleted { get; set; }

	public ulong CountOfMultiSessionDataElementCommits { get; set; }

	public ulong CountOfDataElementBytesAdded { get; set; }

	public ulong CountOfDataElementBytesDeleted { get; set; }

	public ulong CountOfDataElementMultiSessionBytesCommitted { get; set; }

	public List<DataElementId> DataElementsAdded { get; set; }

	public List<DataElementId> DataElementsDeleted { get; set; }

	public List<IndexNodeId> IndexNodesUpdated { get; set; }

	public List<IndexNodeId> IndexNodesDeleted { get; set; }

	public List<IndexNodeId> MultiSessionKeyCommits { get; set; }

	public List<DataElementId> DataElementsOrphanedToExtendedCoherency { get; set; }

	public List<DataElementId> ExtendedCoherencyDataElementsDeleted { get; set; }

	public List<DataElementId> MultiSessionDataElementCommits { get; set; }

	public override FormattedString DiagnosticDumpName => "BlackBoxDataElementGraphRecord";

	public BlackBoxDataElementGraphRecord()
	{
	}

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxDataElementGraphRecordRootElement
		{
			UserAgent = UserAgent,
			ExtendedCoherencyWrite = ExtendedCoherencyWrite,
			OverwroteExtendedCoherencyChanges = OverwroteExtendedCoherencyChanges,
			CountOfDataElementsAdded = CountOfDataElementsAdded,
			CountOfDataElementsDeleted = CountOfDataElementsDeleted,
			CountOfIndexNodesUpdated = CountOfIndexNodesUpdated,
			CountOfIndexNodesDeleted = CountOfIndexNodesDeleted,
			CountOfMultiSessionKeyCommits = CountOfMultiSessionKeyCommits,
			CountOfDataElementsOrphanedToExtendedCoherency = CountOfDataElementsOrphanedToExtendedCoherency,
			CountOfExtendedCoherencyDataElementsDeleted = CountOfExtendedCoherencyDataElementsDeleted,
			CountOfMultiSessionDataElementCommits = CountOfMultiSessionDataElementCommits,
			DataElementsAdded = DataElementsAdded,
			DataElementsDeleted = DataElementsDeleted,
			IndexNodesUpdated = IndexNodesUpdated,
			IndexNodesDeleted = IndexNodesDeleted,
			MultiSessionKeyCommits = MultiSessionKeyCommits,
			DataElementsOrphanedToExtendedCoherency = DataElementsOrphanedToExtendedCoherency,
			ExtendedCoherencyDataElementsDeleted = ExtendedCoherencyDataElementsDeleted,
			MultiSessionDataElementCommits = MultiSessionDataElementCommits,
			CountOfDataElementBytesAdded = CountOfDataElementBytesAdded,
			CountOfDataElementBytesDeleted = CountOfDataElementBytesDeleted,
			CountOfDataElementMultiSessionBytesCommitted = CountOfDataElementMultiSessionBytesCommitted
		}, idOfRootElement);
	}

	public BlackBoxDataElementGraphRecord(BlackBoxRecordRootElement baseElement, BlackBoxDataElementGraphRecordRootElement element)
		: base(baseElement)
	{
		UserAgent = element.UserAgent;
		ExtendedCoherencyWrite = element.ExtendedCoherencyWrite;
		OverwroteExtendedCoherencyChanges = element.OverwroteExtendedCoherencyChanges;
		CountOfDataElementsAdded = element.CountOfDataElementsAdded;
		CountOfDataElementsDeleted = element.CountOfDataElementsDeleted;
		CountOfIndexNodesUpdated = element.CountOfIndexNodesUpdated;
		CountOfIndexNodesDeleted = element.CountOfIndexNodesDeleted;
		CountOfMultiSessionKeyCommits = element.CountOfMultiSessionKeyCommits;
		CountOfDataElementsOrphanedToExtendedCoherency = element.CountOfDataElementsOrphanedToExtendedCoherency;
		CountOfExtendedCoherencyDataElementsDeleted = element.CountOfExtendedCoherencyDataElementsDeleted;
		CountOfMultiSessionDataElementCommits = element.CountOfMultiSessionDataElementCommits;
		DataElementsAdded = element.DataElementsAdded;
		DataElementsDeleted = element.DataElementsDeleted;
		IndexNodesUpdated = element.IndexNodesUpdated;
		IndexNodesDeleted = element.IndexNodesDeleted;
		MultiSessionKeyCommits = element.MultiSessionKeyCommits;
		DataElementsOrphanedToExtendedCoherency = element.DataElementsOrphanedToExtendedCoherency;
		ExtendedCoherencyDataElementsDeleted = element.ExtendedCoherencyDataElementsDeleted;
		MultiSessionDataElementCommits = element.MultiSessionDataElementCommits;
		CountOfDataElementBytesAdded = element.CountOfDataElementBytesAdded;
		CountOfDataElementBytesDeleted = element.CountOfDataElementBytesDeleted;
		CountOfDataElementMultiSessionBytesCommitted = element.CountOfDataElementMultiSessionBytesCommitted;
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = (DiagnosticDumpTable)base.ToDiagnosticDump();
		diagnosticDumpTable.AddRow("UserAgent", UserAgent);
		diagnosticDumpTable.AddRow("ExtendedCoherencyWrite", ExtendedCoherencyWrite);
		diagnosticDumpTable.AddRow("OverwroteExtendedCoherencyChanges", OverwroteExtendedCoherencyChanges);
		diagnosticDumpTable.AddRow("CountOfDataElementsAdded", CountOfDataElementsAdded);
		diagnosticDumpTable.AddRow("CountOfDataElementsDeleted", CountOfDataElementsDeleted);
		diagnosticDumpTable.AddRow("CountOfIndexNodesUpdated", CountOfIndexNodesUpdated);
		diagnosticDumpTable.AddRow("CountOfIndexNodesDeleted", CountOfIndexNodesDeleted);
		diagnosticDumpTable.AddRow("CountOfMultiSessionKeyCommits", CountOfMultiSessionKeyCommits);
		diagnosticDumpTable.AddRow("CountOfDataElementsOrphanedToExtendedCoherency", CountOfDataElementsOrphanedToExtendedCoherency);
		diagnosticDumpTable.AddRow("CountOfExtendedCoherencyDataElementsDeleted", CountOfExtendedCoherencyDataElementsDeleted);
		diagnosticDumpTable.AddRow("CountOfMultiSessionDataElementCommits", CountOfMultiSessionDataElementCommits);
		diagnosticDumpTable.AddRow("DataElementsAdded", DataElementsAdded);
		diagnosticDumpTable.AddRow("DataElementsDeleted", DataElementsDeleted);
		diagnosticDumpTable.AddRow("IndexNodesUpdated", IndexNodesUpdated);
		diagnosticDumpTable.AddRow("IndexNodesDeleted", IndexNodesDeleted);
		diagnosticDumpTable.AddRow("MultiSessionKeyCommits", MultiSessionKeyCommits);
		diagnosticDumpTable.AddRow("DataElementsOrphanedToExtendedCoherency", DataElementsOrphanedToExtendedCoherency);
		diagnosticDumpTable.AddRow("ExtendedCoherencyDataElementsDeleted", ExtendedCoherencyDataElementsDeleted);
		diagnosticDumpTable.AddRow("MultiSessionDataElementCommits", MultiSessionDataElementCommits);
		diagnosticDumpTable.AddRow("CountOfDataElementBytesAdded", CountOfDataElementBytesAdded);
		diagnosticDumpTable.AddRow("CountOfDataElementBytesDeleted", CountOfDataElementBytesDeleted);
		diagnosticDumpTable.AddRow("CountOfDataElementMultiSessionBytesCommitted", CountOfDataElementMultiSessionBytesCommitted);
		return diagnosticDumpTable;
	}
}
