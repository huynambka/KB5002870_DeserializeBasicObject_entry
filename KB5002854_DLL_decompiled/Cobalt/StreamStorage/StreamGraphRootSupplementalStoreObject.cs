using System;
using Cobalt.Base;
using Cobalt.BlobStorage;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class StreamGraphRootSupplementalStoreObject : SupplementalStoreObject
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

	public override FormattedString DiagnosticDumpName => "StreamGraphRootSupplementalStoreObject";

	public DataElementGraphNodeId TargetNodeId { get; set; }

	public ulong SerialNumberBsn { get; set; }

	public StreamGraphRootSupplementalStoreObject()
	{
	}

	protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		base.Serialize(polyWriter);
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += DataElementGraphNodeId.GetBinarySerializedSize(TargetNodeId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(SerialNumberBsn);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			DataElementGraphNodeId.WriteToBinary(binarySerializationWriter.BinaryWriter, TargetNodeId);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, SerialNumberBsn);
			writer.Finish();
		}
	}

	public StreamGraphRootSupplementalStoreObject(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				TargetNodeId = DataElementGraphNodeId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					SerialNumberBsn = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected override void OnAddToDiagnosticDump(DiagnosticDumpTable table)
	{
		base.OnAddToDiagnosticDump(table);
		table.AddRow("TargetNodeId", TargetNodeId);
		table.AddRow("SerialNumberBsn", SerialNumberBsn);
	}
}
