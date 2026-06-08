using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Property(typeof(ulong), "UInt64")]
public class UInt64PropertyValue : NumericPropertyValue
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public ulong Value { get; set; }

	public override object ValueAsObject => Value;

	public UInt64PropertyValue()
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
		num = checked(num + UInt64BinarySerializer.GetBinarySerializedSize(Value));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Value);
		writer.Finish();
	}

	public UInt64PropertyValue(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Value = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected UInt64PropertyValue(UInt64PropertyValue source)
	{
		Value = source.Value;
	}

	public override object Clone()
	{
		return new UInt64PropertyValue(this);
	}

	[AutoRandomConstructor]
	public UInt64PropertyValue(ulong value)
	{
		Value = value;
	}

	public UInt64PropertyValue(string value)
	{
		if (!ulong.TryParse(value, out var result))
		{
			throw new ErrorExceptionTag(19178324u, ErrorValue.PropertyNotCorrectType);
		}
		Value = result;
	}

	public override T TryConvertTo<T>()
	{
		T val = base.TryConvertTo<T>();
		if (val != null)
		{
			return val;
		}
		try
		{
			if (typeof(T) == typeof(Int64PropertyValue))
			{
				return (T)(PropertyValue)new Int64PropertyValue(Convert.ToInt64(Value));
			}
		}
		catch (OverflowException)
		{
			return null;
		}
		return null;
	}

	public override string SerializeToXmlText()
	{
		return Value.ToString();
	}

	public override bool Equals(PropertyValue other)
	{
		if (other is UInt64PropertyValue uInt64PropertyValue)
		{
			return uInt64PropertyValue.Value == Value;
		}
		return false;
	}

	public override int GetHashCode2()
	{
		return Value.GetHashCode();
	}

	public override NumericPropertyValue Add(NumericPropertyValue propertyValue, bool ignoreIncompatibleTypes, bool ignoreClipOverflowErrors)
	{
		UInt64PropertyValue uInt64PropertyValue = propertyValue.TryConvertTo<UInt64PropertyValue>();
		if (uInt64PropertyValue == null)
		{
			if (ignoreIncompatibleTypes)
			{
				return null;
			}
			throw new ErrorExceptionTag(23414088u, ErrorValue.PropertyNotCorrectType);
		}
		ulong num = 0uL;
		try
		{
			num = checked(Value + uInt64PropertyValue.Value);
		}
		catch (OverflowException)
		{
			if (!ignoreClipOverflowErrors)
			{
				throw;
			}
			num = ulong.MaxValue;
		}
		return new UInt64PropertyValue(num);
	}
}
