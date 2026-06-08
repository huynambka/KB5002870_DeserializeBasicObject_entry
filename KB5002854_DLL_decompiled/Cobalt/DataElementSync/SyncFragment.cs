using System;
using Cobalt.Serialization;

namespace Cobalt.DataElementSync;

public abstract class SyncFragment : IEquatable<SyncFragment>, ICobaltSerializable
{
	public DataElementGraphNodeId NodeId { get; set; }

	public abstract uint TypeId { get; }

	protected SyncFragment(DataElementGraphNodeId nodeId)
	{
		NodeId = nodeId;
	}

	public virtual bool Equals(SyncFragment other)
	{
		if (object.ReferenceEquals(other, this))
		{
			return true;
		}
		if (other != null)
		{
			return other.NodeId == NodeId;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((SyncFragment)obj);
	}

	public override int GetHashCode()
	{
		return NodeId.GetHashCode();
	}

	public SyncFragment()
	{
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
		ulong num = 0uL;
		num = checked(num + DataElementGraphNodeId.GetBinarySerializedSize(NodeId));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		DataElementGraphNodeId.WriteToBinary(binarySerializationWriter.BinaryWriter, NodeId);
		writer.Finish();
	}

	public static SyncFragment Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (SyncFragment)TypeFactoryRegistry.CreateInstance(typeof(SyncFragment), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public SyncFragment(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				NodeId = DataElementGraphNodeId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
