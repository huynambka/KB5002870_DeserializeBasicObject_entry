using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Property(typeof(bool), "bool")]
public class BoolPropertyValue : PropertyValue
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 4u);

	public bool Value { get; set; }

	public override object ValueAsObject => Value;

	public BoolPropertyValue()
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
			b = (byte)(b | (Value ? 1 : 0));
			ulong num = 0uL;
			num++;
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			binarySerializationWriter.BinaryWriter.Write(b);
			writer.Finish();
		}
	}

	public BoolPropertyValue(PolymorphicTypeSerializationReader polyReader)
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
				Value = (b & 1) > 0;
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected BoolPropertyValue(BoolPropertyValue source)
	{
		Value = source.Value;
	}

	public override object Clone()
	{
		return new BoolPropertyValue(this);
	}

	[AutoRandomConstructor]
	public BoolPropertyValue(bool value)
	{
		Value = value;
	}

	public BoolPropertyValue(string value)
	{
		if (value.Equals("true", StringComparison.InvariantCultureIgnoreCase))
		{
			Value = true;
			return;
		}
		if (value.Equals("false", StringComparison.InvariantCultureIgnoreCase))
		{
			Value = false;
			return;
		}
		throw new ErrorExceptionTag(19178325u, ErrorValue.PropertyNotCorrectType);
	}

	public override string SerializeToXmlText()
	{
		if (!Value)
		{
			return "false";
		}
		return "true";
	}

	public override bool Equals(PropertyValue other)
	{
		if (other is BoolPropertyValue boolPropertyValue)
		{
			return boolPropertyValue.Value == Value;
		}
		return false;
	}

	public override int GetHashCode2()
	{
		return Value.GetHashCode();
	}
}
