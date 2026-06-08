using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Property(typeof(ArrayGuid), "Guid")]
public class GuidPropertyValue : PropertyValue
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 6u);

	public ArrayGuid Value { get; set; }

	public override object ValueAsObject => Value;

	public GuidPropertyValue()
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
		num = checked(num + ArrayGuid.GetBinarySerializedSize(Value));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, Value);
		writer.Finish();
	}

	public GuidPropertyValue(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Value = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected GuidPropertyValue(GuidPropertyValue source)
	{
		Value = source.Value;
	}

	public override object Clone()
	{
		return new GuidPropertyValue(this);
	}

	public GuidPropertyValue(string value)
	{
		if (!ArrayGuid.TryParse(value, out var result))
		{
			throw new ErrorExceptionTag(19178327u, ErrorValue.PropertyNotCorrectType);
		}
		Value = result;
	}

	[AutoRandomConstructor]
	public GuidPropertyValue(ArrayGuid value)
	{
		Value = value;
	}

	public override string SerializeToXmlText()
	{
		return Value.ToString();
	}

	public override bool Equals(PropertyValue other)
	{
		if (other is GuidPropertyValue guidPropertyValue)
		{
			return guidPropertyValue.Value == Value;
		}
		return false;
	}

	public override int GetHashCode2()
	{
		return Value.GetHashCode();
	}
}
