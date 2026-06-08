using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.DataElementSync;

public abstract class IndexNodeSyncFragment : SyncFragment
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 5u);

	public IndexNodeSyncFragment()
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

	public IndexNodeSyncFragment(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}
}
