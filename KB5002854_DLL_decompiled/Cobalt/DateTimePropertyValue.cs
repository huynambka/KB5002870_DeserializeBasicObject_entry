using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Property(typeof(DateTime), "DateTime")]
public class DateTimePropertyValue : PropertyValue
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 5u);

	public DateTime Value { get; set; }

	public override object ValueAsObject => Value;

	public DateTimePropertyValue()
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
		num = checked(num + DateTimeBinarySerializer.GetBinarySerializedSize(Value));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Value);
		writer.Finish();
	}

	public DateTimePropertyValue(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Value = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected DateTimePropertyValue(DateTimePropertyValue source)
	{
		Value = source.Value;
	}

	public override object Clone()
	{
		return new DateTimePropertyValue(this);
	}

	public DateTimePropertyValue(string value)
	{
		if (DateTime.TryParse(value, out var result))
		{
			Value = result.ToUniversalTime();
			return;
		}
		if (!long.TryParse(value, out var result2))
		{
			throw new ErrorExceptionTag(19178326u, ErrorValue.PropertyNotCorrectType);
		}
		Value = DateTime.FromFileTime(result2).ToUniversalTime();
	}

	[AutoRandomConstructor]
	public DateTimePropertyValue(DateTime value)
	{
		Value = value.ToUniversalTime();
	}

	public override string SerializeToXmlText()
	{
		return Value.ToString("O");
	}

	public override bool Equals(PropertyValue other)
	{
		if (other is DateTimePropertyValue dateTimePropertyValue)
		{
			return dateTimePropertyValue.Value == Value;
		}
		return false;
	}

	public override int GetHashCode2()
	{
		return Value.GetHashCode();
	}
}
