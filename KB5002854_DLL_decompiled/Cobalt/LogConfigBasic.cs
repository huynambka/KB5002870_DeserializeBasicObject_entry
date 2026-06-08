using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class LogConfigBasic : SerializableLogConfig
{
	public bool Enabled { get; set; }

	public Log.Level Level { get; set; }

	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

	public LogConfigBasic(Log.Level level, bool enabled = true)
	{
		Enabled = enabled;
		Level = level;
	}

	public override bool IsEnabled(ComponentId tag, Log.Level level)
	{
		if (Enabled)
		{
			return level <= Level;
		}
		return false;
	}

	public LogConfigBasic()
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
		byte b = 0;
		checked
		{
			b = (byte)(b | (Enabled ? 1 : 0));
			ulong num = 0uL;
			num++;
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)Level));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			binarySerializationWriter.BinaryWriter.Write(b);
		}
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)Level);
		writer.Finish();
	}

	public LogConfigBasic(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				byte b = binaryItemGroupReader.BinaryReader.ReadByte();
				if (binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Level = (Log.Level)checked((uint)num);
					Enabled = (b & 1) > 0;
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
