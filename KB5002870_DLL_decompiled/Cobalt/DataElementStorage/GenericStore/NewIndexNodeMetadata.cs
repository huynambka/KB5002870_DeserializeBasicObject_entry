using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.DataElementStorage.GenericStore;

public class NewIndexNodeMetadata : NewNodeMetadata
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 10u);

	public bool StoreEdgesInMetadata { get; set; }

	public Dictionary<BinaryId, DataElementGraphNodeId> Edges { get; set; }

	public NewIndexNodeMetadata()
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
		byte b = 0;
		checked
		{
			b = (byte)(b | (StoreEdgesInMetadata ? 1 : 0));
			ulong num = 0uL;
			num++;
			if (Edges != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((uint)Edges.Count);
				foreach (KeyValuePair<BinaryId, DataElementGraphNodeId> edge in Edges)
				{
					num += BinaryId.GetBinarySerializedSize(edge.Key);
					num += DataElementGraphNodeId.GetBinarySerializedSize(edge.Value);
				}
			}
			else
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
			}
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			binarySerializationWriter.BinaryWriter.Write(b);
			if (Edges != null)
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)Edges.Count);
				foreach (KeyValuePair<BinaryId, DataElementGraphNodeId> edge2 in Edges)
				{
					BinaryId.WriteToBinary(binarySerializationWriter.BinaryWriter, edge2.Key);
					DataElementGraphNodeId.WriteToBinary(binarySerializationWriter.BinaryWriter, edge2.Value);
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
			}
			writer.Finish();
		}
	}

	public NewIndexNodeMetadata(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		checked
		{
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					byte b = binaryItemGroupReader.BinaryReader.ReadByte();
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						Edges = new Dictionary<BinaryId, DataElementGraphNodeId>((int)num);
						for (ulong num2 = 0uL; num2 < num; num2++)
						{
							BinaryId key = BinaryId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							DataElementGraphNodeId value = DataElementGraphNodeId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							Edges.Add(key, value);
						}
						StoreEdgesInMetadata = (b & 1) > 0;
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}
	}
}
