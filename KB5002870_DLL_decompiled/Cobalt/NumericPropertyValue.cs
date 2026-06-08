using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class NumericPropertyValue : PropertyValue
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 99u);

	public NumericPropertyValue()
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
		writer.Finish();
	}

	public NumericPropertyValue(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}

	protected NumericPropertyValue(NumericPropertyValue source)
	{
	}

	public abstract NumericPropertyValue Add(NumericPropertyValue propertyValue, bool ignoreIncompatibleTypes, bool ignoreClipOverflowErrors);
}
