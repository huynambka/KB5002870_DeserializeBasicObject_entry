using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class LogScopeBeginRecord : LogRecord
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public LogParams LogParams { get; set; }

	public string Label { get; set; }

	public LogScopeBeginRecord()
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
		num = checked(num + StringBinarySerializer.GetBinarySerializedSize(Label));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Label);
		if (LogParams != null)
		{
			LogParams.Serialize(writer, 2, 0);
		}
		writer.Finish();
	}

	public LogScopeBeginRecord(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Label = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
		SerializationReader serializationReader;
		while ((serializationReader = nextReader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 2)
			{
				LogParams = LogParams.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}
}
