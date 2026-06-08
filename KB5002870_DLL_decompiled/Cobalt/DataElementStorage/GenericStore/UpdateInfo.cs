using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.DataElementStorage.GenericStore;

public class UpdateInfo : ICobaltSerializable, ICloneable, IDiagnosticDumpable
{
	public virtual uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public virtual FormattedString DiagnosticDumpName => "UpdateInfo";

	public ulong WriteCount { get; set; }

	public DateTime LastModifiedTime { get; set; }

	public BuildNumber BuildNumberLastModified { get; set; }

	public BuildNumber BuildNumberRangeMin { get; set; }

	public BuildNumber BuildNumberRangeMax { get; set; }

	public UpdateInfo()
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
			num += UInt64BinarySerializer.GetBinarySerializedSize(WriteCount);
			num += DateTimeBinarySerializer.GetBinarySerializedSize(LastModifiedTime);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, WriteCount);
			DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, LastModifiedTime);
			_ = BuildNumberLastModified;
			BuildNumberLastModified.Serialize(writer, 4);
			_ = BuildNumberRangeMin;
			BuildNumberRangeMin.Serialize(writer, 5);
			_ = BuildNumberRangeMax;
			BuildNumberRangeMax.Serialize(writer, 6);
			writer.Finish();
		}
	}

	public static UpdateInfo Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (UpdateInfo)TypeFactoryRegistry.CreateInstance(typeof(UpdateInfo), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public UpdateInfo(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				WriteCount = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					LastModifiedTime = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		SerializationReader serializationReader;
		while ((serializationReader = nextReader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 4:
				BuildNumberLastModified = BuildNumber.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 5:
				BuildNumberRangeMin = BuildNumber.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 6:
				BuildNumberRangeMax = BuildNumber.Deserialize((BinarySerializationReader)serializationReader);
				break;
			}
		}
	}

	protected UpdateInfo(UpdateInfo source)
	{
		WriteCount = source.WriteCount;
		LastModifiedTime = source.LastModifiedTime;
		BuildNumberLastModified = source.BuildNumberLastModified;
		BuildNumberRangeMin = source.BuildNumberRangeMin;
		BuildNumberRangeMax = source.BuildNumberRangeMax;
	}

	public virtual object Clone()
	{
		return new UpdateInfo(this);
	}

	protected virtual void OnAddToDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("WriteCount", WriteCount);
		diagnosticDumpTable.AddRow("LastModifiedTime", LastModifiedTime);
		diagnosticDumpTable.AddRow("BuildNumberLastModified", BuildNumberLastModified);
		diagnosticDumpTable.AddRow("BuildNumberRangeMin", BuildNumberRangeMin);
		diagnosticDumpTable.AddRow("BuildNumberRangeMax", BuildNumberRangeMax);
		OnAddToDiagnosticDump(diagnosticDumpTable);
		return diagnosticDumpTable;
	}
}
