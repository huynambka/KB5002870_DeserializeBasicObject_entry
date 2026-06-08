using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.FragmentStorage;

public class FragmentObjectManifest : ICobaltSerializable, IDiagnosticDumpable
{
	public class FragmentObjectManifestRootElement : SerializationElementAuto
	{
		public ObjectPartitionId ObjectPartitionId { get; set; }

		public ulong TotalSize { get; set; }

		public RangeSet DataRange { get; set; }

		public static FragmentObjectManifestRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			FragmentObjectManifestRootElement fragmentObjectManifestRootElement = new FragmentObjectManifestRootElement();
			fragmentObjectManifestRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return fragmentObjectManifestRootElement;
		}

		public static FragmentObjectManifestRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			FragmentObjectManifestRootElement fragmentObjectManifestRootElement = new FragmentObjectManifestRootElement();
			fragmentObjectManifestRootElement.ReadFromReader(binarySerializationReader);
			return fragmentObjectManifestRootElement;
		}

		public static FragmentObjectManifestRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			FragmentObjectManifestRootElement fragmentObjectManifestRootElement = new FragmentObjectManifestRootElement();
			fragmentObjectManifestRootElement.ReadFromReader(binarySerializationReader);
			return fragmentObjectManifestRootElement;
		}

		public static FragmentObjectManifestRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			FragmentObjectManifestRootElement fragmentObjectManifestRootElement = new FragmentObjectManifestRootElement();
			fragmentObjectManifestRootElement.ReadFromReader(binarySerializationReader);
			return fragmentObjectManifestRootElement;
		}

		public static FragmentObjectManifestRootElement Deserialize(SerializationReader reader)
		{
			FragmentObjectManifestRootElement fragmentObjectManifestRootElement = new FragmentObjectManifestRootElement();
			fragmentObjectManifestRootElement.ReadFromReader(reader);
			return fragmentObjectManifestRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			ObjectPartitionId = ObjectPartitionId.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				TotalSize = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					DataRange = RangeSet.ReadFromBinary(reader);
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			ObjectPartitionId.WriteToBinary(binaryWriter.BinaryWriter, ObjectPartitionId);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalSize);
			RangeSet.WriteToBinary(binaryWriter.BinaryWriter, DataRange);
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += ObjectPartitionId.GetBinarySerializedSize(ObjectPartitionId);
					num += UInt64BinarySerializer.GetBinarySerializedSize(TotalSize);
					return num + RangeSet.GetBinarySerializedSize(DataRange);
				}
				throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
			}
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

	public ObjectPartitionId ObjectPartitionId { get; set; }

	public ulong TotalSize { get; set; }

	public RangeSet DataRange { get; set; }

	public bool IsComplete
	{
		get
		{
			if (DataRange.IsSingleRange)
			{
				return DataRange.SingleRange == Range.CreateFromFirstAndSize(0, TotalSize);
			}
			return false;
		}
	}

	public FormattedString DiagnosticDumpName => "FragmentObjectManifest";

	public FragmentObjectManifest(ObjectPartitionId objectPartitionId, ulong totalSize)
	{
		ObjectPartitionId = objectPartitionId;
		TotalSize = totalSize;
	}

	public static FragmentObjectManifest Deserialize(SerializationReader reader)
	{
		FragmentObjectManifestRootElement element = FragmentObjectManifestRootElement.Deserialize(reader);
		return new FragmentObjectManifest(element);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new FragmentObjectManifestRootElement
		{
			ObjectPartitionId = ObjectPartitionId,
			TotalSize = TotalSize,
			DataRange = DataRange
		}, idOfRootElement);
	}

	protected FragmentObjectManifest(FragmentObjectManifestRootElement element)
	{
		ObjectPartitionId = element.ObjectPartitionId;
		TotalSize = element.TotalSize;
		DataRange = element.DataRange;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("ObjectPartitionId", ObjectPartitionId);
		diagnosticDumpTable.AddRow("TotalSize", TotalSize);
		diagnosticDumpTable.AddRow("DataRange", DataRange);
		return diagnosticDumpTable;
	}
}
