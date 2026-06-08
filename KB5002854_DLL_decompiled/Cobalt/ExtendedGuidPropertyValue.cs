using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Property(typeof(ExtendedGuid), "ExtendedGuid")]
public class ExtendedGuidPropertyValue : PropertyValue
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 7u);

	public ExtendedGuid Value { get; set; }

	public override object ValueAsObject => Value;

	public ExtendedGuidPropertyValue()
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
		num = checked(num + ExtendedGuid.GetBinarySerializedSize(Value));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		ExtendedGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, Value);
		writer.Finish();
	}

	public ExtendedGuidPropertyValue(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Value = ExtendedGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected ExtendedGuidPropertyValue(ExtendedGuidPropertyValue source)
	{
		Value = source.Value;
	}

	public override object Clone()
	{
		return new ExtendedGuidPropertyValue(this);
	}

	public ExtendedGuidPropertyValue(string value)
	{
		if (!ExtendedGuid.TryParse(value, out var extendedGuid))
		{
			throw new ErrorExceptionTag(23414091u, ErrorValue.PropertyNotCorrectType);
		}
		Value = extendedGuid;
	}

	[AutoRandomConstructor]
	public ExtendedGuidPropertyValue(ExtendedGuid value)
	{
		Value = value;
	}

	public override string SerializeToXmlText()
	{
		return Value.ToString();
	}

	public override bool Equals(PropertyValue other)
	{
		if (other is ExtendedGuidPropertyValue extendedGuidPropertyValue)
		{
			return extendedGuidPropertyValue.Value == Value;
		}
		return false;
	}

	public override int GetHashCode2()
	{
		return Value.GetHashCode();
	}
}
