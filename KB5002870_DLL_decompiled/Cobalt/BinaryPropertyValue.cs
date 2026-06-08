using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
[Property(typeof(Atom), "binary")]
public class BinaryPropertyValue : PropertyValue
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 9u);

	public Atom Value { get; set; }

	public override object ValueAsObject => Value;

	public BinaryPropertyValue()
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
		num = checked(num + Atom.GetBinarySerializedSize(Value));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Value);
		writer.Finish();
	}

	public BinaryPropertyValue(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Value = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected BinaryPropertyValue(BinaryPropertyValue source)
	{
		Value = ((source.Value != null) ? ((Atom)source.Value.Clone()) : null);
	}

	public override object Clone()
	{
		return new BinaryPropertyValue(this);
	}

	[AutoRandomConstructor]
	public BinaryPropertyValue(Atom value)
	{
		if (value == null)
		{
			throw new ArgumentNullException();
		}
		Value = value;
	}

	public BinaryPropertyValue(string base64)
	{
		if (base64 == null)
		{
			throw new ArgumentNullException();
		}
		Value = Atom.CreateFromBase64(base64);
	}

	public override T TryConvertTo<T>()
	{
		return null;
	}

	public override string SerializeToXmlText()
	{
		return Value.ToBase64();
	}

	public override bool Equals(PropertyValue other)
	{
		if (other is BinaryPropertyValue binaryPropertyValue)
		{
			return Bytes.AreEqualBytes(binaryPropertyValue.Value, Value);
		}
		return false;
	}

	public override int GetHashCode2()
	{
		return Value.GetHashCode();
	}
}
