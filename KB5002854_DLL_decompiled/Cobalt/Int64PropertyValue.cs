using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Property(typeof(long), "Int64")]
public class Int64PropertyValue : NumericPropertyValue
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

	public long Value { get; set; }

	public override object ValueAsObject => Value;

	public Int64PropertyValue()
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
		num = checked(num + Int64BinarySerializer.GetBinarySerializedSize(Value));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		Int64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Value);
		writer.Finish();
	}

	public Int64PropertyValue(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Value = Int64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected Int64PropertyValue(Int64PropertyValue source)
	{
		Value = source.Value;
	}

	public override object Clone()
	{
		return new Int64PropertyValue(this);
	}

	[AutoRandomConstructor]
	public Int64PropertyValue(long value)
	{
		Value = value;
	}

	public Int64PropertyValue(string value)
	{
		if (!long.TryParse(value, out var result))
		{
			throw new ErrorExceptionTag(23414089u, ErrorValue.PropertyNotCorrectType);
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
			if (typeof(T) == typeof(UInt64PropertyValue))
			{
				return (T)(PropertyValue)new UInt64PropertyValue(Convert.ToUInt64(Value));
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
		if (other is Int64PropertyValue int64PropertyValue)
		{
			return int64PropertyValue.Value == Value;
		}
		return false;
	}

	public override int GetHashCode2()
	{
		return Value.GetHashCode();
	}

	public override NumericPropertyValue Add(NumericPropertyValue propertyValue, bool ignoreIncompatibleTypes, bool ignoreClipOverflowErrors)
	{
		Int64PropertyValue int64PropertyValue = propertyValue.TryConvertTo<Int64PropertyValue>();
		if (int64PropertyValue == null)
		{
			if (ignoreIncompatibleTypes)
			{
				return null;
			}
			throw new ErrorExceptionTag(23414090u, ErrorValue.PropertyNotCorrectType);
		}
		long num = 0L;
		try
		{
			num = checked(Value + int64PropertyValue.Value);
		}
		catch (OverflowException)
		{
			if (!ignoreClipOverflowErrors)
			{
				throw;
			}
			num = ((int64PropertyValue.Value >= 0) ? long.MaxValue : long.MinValue);
		}
		return new Int64PropertyValue(num);
	}
}
