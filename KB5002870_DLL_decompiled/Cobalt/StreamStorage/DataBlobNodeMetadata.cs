using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class DataBlobNodeMetadata : StreamNodeBaseMetadata
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 5u);

	public DataBlobNodeMetadata()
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

	public DataBlobNodeMetadata(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}
}
