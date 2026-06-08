using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.DataElementStorage.GenericStore;

public class RootEdgeInfo : ICobaltSerializable, ICloneable, IDiagnosticDumpable
{
	public virtual uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public virtual FormattedString DiagnosticDumpName => "RootEdgeInfo";

	public DataElementGraphNodeId TargetNodeId { get; set; }

	public ulong SerialNumberBsn { get; set; }

	public RootEdgeInfo()
	{
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		PolymorphicTypeSerializationWriter polymorphicTypeSerializationWriter = new PolymorphicTypeSerializationWriter((IBinarySerializationWriter)writer, idOfRootElement, TypeId);
		Serialize(polymorphicTypeSerializationWriter);
		polymorphicTypeSerializationWriter.Finish();
	}

	protected virtual void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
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

	public static RootEdgeInfo Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (RootEdgeInfo)TypeFactoryRegistry.CreateInstance(typeof(RootEdgeInfo), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public RootEdgeInfo(PolymorphicTypeSerializationReader polyReader)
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

	protected RootEdgeInfo(RootEdgeInfo source)
	{
		TargetNodeId = source.TargetNodeId;
		SerialNumberBsn = source.SerialNumberBsn;
	}

	public virtual object Clone()
	{
		return new RootEdgeInfo(this);
	}

	protected virtual void OnAddToDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("TargetNodeId", TargetNodeId);
		diagnosticDumpTable.AddRow("SerialNumberBsn", SerialNumberBsn);
		OnAddToDiagnosticDump(diagnosticDumpTable);
		return diagnosticDumpTable;
	}
}
