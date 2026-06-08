using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[Property(typeof(PropertyBag), "PropertyBag")]
public class PropertyBagPropertyValue : PropertyValue
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 8u);

	public PropertyBag Value { get; set; }

	public override object ValueAsObject => Value;

	public PropertyBagPropertyValue()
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
		if (Value != null)
		{
			Value.Serialize(writer, 2, 0);
		}
		writer.Finish();
	}

	public PropertyBagPropertyValue(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
		SerializationReader serializationReader;
		while ((serializationReader = nextReader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 2)
			{
				Value = PropertyBag.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}

	protected PropertyBagPropertyValue(PropertyBagPropertyValue source)
	{
		Value = ((source.Value != null) ? ((PropertyBag)source.Value.Clone()) : null);
	}

	public override object Clone()
	{
		return new PropertyBagPropertyValue(this);
	}

	[AutoRandomConstructor]
	public PropertyBagPropertyValue(PropertyBag value)
	{
		Value = value;
	}

	public override string SerializeToXmlText()
	{
		return Value.ToString();
	}

	public override bool Equals(PropertyValue other)
	{
		if (other is PropertyBagPropertyValue propertyBagPropertyValue)
		{
			return propertyBagPropertyValue.Value == Value;
		}
		return false;
	}

	public override int GetHashCode2()
	{
		return Value.GetHashCode();
	}
}
