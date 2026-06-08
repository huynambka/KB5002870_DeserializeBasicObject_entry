using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.DataElementSync;

public class PartialDataElementNodeSyncFragment : DataElementNodeSyncFragment
{
	public DataElementGraphNodeType NodeType { get; set; }

	public ImmutableList<DataElementGraphNodeId> Children { get; set; }

	public NodeCompleteSyncContents Contents { get; set; }

	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 4u);

	public override bool Equals(SyncFragment other)
	{
		if (!base.Equals(other))
		{
			return false;
		}
		throw new NotImplementedException();
	}

	public override int GetHashCode()
	{
		throw new NotImplementedException();
	}

	public PartialDataElementNodeSyncFragment()
	{
	}

	protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		base.Serialize(polyWriter);
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += DataElementGraphNodeType.GetBinarySerializedSize(NodeType);
			if (Children != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((uint)Children.Count);
				Enumerator<DataElementGraphNodeId> enumerator = Children.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						DataElementGraphNodeId current = enumerator.Current;
						num += DataElementGraphNodeId.GetBinarySerializedSize(current);
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
			}
			else
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
			}
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			DataElementGraphNodeType.WriteToBinary(binarySerializationWriter.BinaryWriter, NodeType);
			if (Children != null)
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)Children.Count);
				Enumerator<DataElementGraphNodeId> enumerator2 = Children.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						DataElementGraphNodeId current2 = enumerator2.Current;
						DataElementGraphNodeId.WriteToBinary(binarySerializationWriter.BinaryWriter, current2);
					}
				}
				finally
				{
					((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
			}
			if (Contents != null)
			{
				Contents.Serialize(writer, 2, 0);
			}
			writer.Finish();
		}
	}

	public PartialDataElementNodeSyncFragment(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				NodeType = DataElementGraphNodeType.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Builder<DataElementGraphNodeId> val = ImmutableList.CreateBuilder<DataElementGraphNodeId>();
					for (ulong num2 = 0uL; num2 < num; num2 = checked(num2 + 1))
					{
						DataElementGraphNodeId dataElementGraphNodeId = DataElementGraphNodeId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						val.Add(dataElementGraphNodeId);
					}
					Children = val.ToImmutable();
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		SerializationReader serializationReader;
		while ((serializationReader = nextReader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 2)
			{
				Contents = NodeCompleteSyncContents.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}
}
