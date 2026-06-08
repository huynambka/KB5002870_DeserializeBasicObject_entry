using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.DataElementStorage.GenericStore;

public class SerialNumberInfo : ICobaltSerializable, ICloneable, IDiagnosticDumpable
{
	public virtual uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public virtual FormattedString DiagnosticDumpName => "SerialNumberInfo";

	public ArrayGuid SerialNumberGuid { get; set; }

	public ulong MaxSerialNumberBsn { get; set; }

	public SerialNumberInfo()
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
			num += ArrayGuid.GetBinarySerializedSize(SerialNumberGuid);
			num += UInt64BinarySerializer.GetBinarySerializedSize(MaxSerialNumberBsn);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, SerialNumberGuid);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, MaxSerialNumberBsn);
			writer.Finish();
		}
	}

	public static SerialNumberInfo Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (SerialNumberInfo)TypeFactoryRegistry.CreateInstance(typeof(SerialNumberInfo), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public SerialNumberInfo(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				SerialNumberGuid = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					MaxSerialNumberBsn = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected SerialNumberInfo(SerialNumberInfo source)
	{
		SerialNumberGuid = source.SerialNumberGuid;
		MaxSerialNumberBsn = source.MaxSerialNumberBsn;
	}

	public virtual object Clone()
	{
		return new SerialNumberInfo(this);
	}

	protected virtual void OnAddToDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("SerialNumberGuid", SerialNumberGuid);
		diagnosticDumpTable.AddRow("MaxSerialNumberBsn", MaxSerialNumberBsn);
		OnAddToDiagnosticDump(diagnosticDumpTable);
		return diagnosticDumpTable;
	}
}
