using System;
using Cobalt.Base;
using Cobalt.DataElementSync;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class StreamNodeContents : NodeCompleteSyncContents
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

	public StreamNodeContents()
	{
	}

	public override bool Equals(NodeCompleteSyncContents other)
	{
		StreamNodeContents objA = other as StreamNodeContents;
		if (object.ReferenceEquals(objA, null))
		{
			return false;
		}
		return true;
	}

	public override bool Equals(object other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (other.GetType() != GetType())
		{
			return false;
		}
		return Equals((NodeCompleteSyncContents)other);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(base.GetHashCode());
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

	public StreamNodeContents(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}
}
