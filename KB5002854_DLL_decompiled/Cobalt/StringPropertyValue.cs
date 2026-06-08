using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Property(typeof(string), "string")]
public class StringPropertyValue : PropertyValue
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 3u);

	public string Value { get; set; }

	public override object ValueAsObject => Value;

	public StringPropertyValue()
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
		num = checked(num + StringBinarySerializer.GetBinarySerializedSize(Value));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Value);
		writer.Finish();
	}

	public StringPropertyValue(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Value = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected StringPropertyValue(StringPropertyValue source)
	{
		Value = ((source.Value != null) ? ((string)source.Value.Clone()) : null);
	}

	public override object Clone()
	{
		return new StringPropertyValue(this);
	}

	[AutoRandomConstructor]
	public StringPropertyValue(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException();
		}
		Value = value;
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
			if (typeof(T) == typeof(Int64PropertyValue))
			{
				return (T)(PropertyValue)new Int64PropertyValue(Convert.ToInt64(Value));
			}
			if (typeof(T) == typeof(BoolPropertyValue))
			{
				return (T)(PropertyValue)new BoolPropertyValue(Value);
			}
			if (typeof(T) == typeof(DateTimePropertyValue))
			{
				return (T)(PropertyValue)new DateTimePropertyValue(Value);
			}
			if (typeof(T) == typeof(GuidPropertyValue))
			{
				return (T)(PropertyValue)new GuidPropertyValue(Value);
			}
			if (typeof(T) == typeof(ExtendedGuidPropertyValue))
			{
				return (T)(PropertyValue)new ExtendedGuidPropertyValue(Value);
			}
		}
		catch (ErrorException)
		{
			return null;
		}
		catch (FormatException)
		{
			return null;
		}
		catch (OverflowException)
		{
			return null;
		}
		return null;
	}

	public override string SerializeToXmlText()
	{
		return Value;
	}

	public override bool Equals(PropertyValue other)
	{
		if (other is StringPropertyValue stringPropertyValue)
		{
			return stringPropertyValue.Value.Equals(Value, StringComparison.InvariantCultureIgnoreCase);
		}
		return false;
	}

	public override int GetHashCode2()
	{
		return Value.GetHashCode();
	}
}
