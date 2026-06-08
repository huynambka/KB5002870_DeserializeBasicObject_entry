using System;
using Cobalt.Serialization;

namespace Cobalt.DataElementSync;

public abstract class NodeCompleteSyncContents : IEquatable<NodeCompleteSyncContents>, ICobaltSerializable
{
	public abstract uint TypeId { get; }

	public NodeCompleteSyncContents()
	{
	}

	public abstract bool Equals(NodeCompleteSyncContents other);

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
		int[] hashes = new int[1];
		return Hashing.CombineHashes(hashes);
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		PolymorphicTypeSerializationWriter polymorphicTypeSerializationWriter = new PolymorphicTypeSerializationWriter((IBinarySerializationWriter)writer, idOfRootElement, TypeId);
		Serialize(polymorphicTypeSerializationWriter);
		polymorphicTypeSerializationWriter.Finish();
	}

	protected virtual void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		writer.Finish();
	}

	public static NodeCompleteSyncContents Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (NodeCompleteSyncContents)TypeFactoryRegistry.CreateInstance(typeof(NodeCompleteSyncContents), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public NodeCompleteSyncContents(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}
}
