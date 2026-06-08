using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.DataElementStorage.GenericStore;

public class VersionInfo : ICobaltSerializable, ICloneable, IDiagnosticDumpable
{
	public virtual uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public virtual FormattedString DiagnosticDumpName => "VersionInfo";

	public ulong StoreMajorVersion { get; set; }

	public ulong StoreMinorVersion { get; set; }

	public DateTime CreationTime { get; set; }

	public BuildNumber BuildNumberCreated { get; set; }

	public VersionInfo()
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
			num += UInt64BinarySerializer.GetBinarySerializedSize(StoreMajorVersion);
			num += UInt64BinarySerializer.GetBinarySerializedSize(StoreMinorVersion);
			num += DateTimeBinarySerializer.GetBinarySerializedSize(CreationTime);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, StoreMajorVersion);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, StoreMinorVersion);
			DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CreationTime);
			_ = BuildNumberCreated;
			BuildNumberCreated.Serialize(writer, 2);
			writer.Finish();
		}
	}

	public static VersionInfo Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (VersionInfo)TypeFactoryRegistry.CreateInstance(typeof(VersionInfo), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public VersionInfo(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				StoreMajorVersion = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					StoreMinorVersion = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						CreationTime = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		SerializationReader serializationReader;
		while ((serializationReader = nextReader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 2)
			{
				BuildNumberCreated = BuildNumber.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}

	protected VersionInfo(VersionInfo source)
	{
		StoreMajorVersion = source.StoreMajorVersion;
		StoreMinorVersion = source.StoreMinorVersion;
		CreationTime = source.CreationTime;
		BuildNumberCreated = source.BuildNumberCreated;
	}

	public virtual object Clone()
	{
		return new VersionInfo(this);
	}

	protected virtual void OnAddToDiagnosticDump(DiagnosticDumpTable table)
	{
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("StoreMajorVersion", StoreMajorVersion);
		diagnosticDumpTable.AddRow("StoreMinorVersion", StoreMinorVersion);
		diagnosticDumpTable.AddRow("CreationTime", CreationTime);
		diagnosticDumpTable.AddRow("BuildNumberCreated", BuildNumberCreated);
		OnAddToDiagnosticDump(diagnosticDumpTable);
		return diagnosticDumpTable;
	}
}
