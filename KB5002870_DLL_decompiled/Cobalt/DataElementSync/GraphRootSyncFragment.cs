using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.DataElementSync;

public class GraphRootSyncFragment : SyncFragment
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public GraphRootSyncFragment(DataElementGraphNodeId nodeId)
		: base(nodeId)
	{
	}

	public GraphRootSyncFragment()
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

	public GraphRootSyncFragment(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}
}
