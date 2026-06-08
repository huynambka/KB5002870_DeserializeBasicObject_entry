using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BPlusTreeLeafNodeData : BPlusTreeNodeData
{
	public override long Size => KeyValuePairSerialization.Length;

	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public Atom KeyValuePairSerialization { get; set; }

	public BPlusTreeLeafNodeData()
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
		ulong num = 0uL;
		num = checked(num + Atom.GetBinarySerializedSize(KeyValuePairSerialization));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, KeyValuePairSerialization);
		writer.Finish();
	}

	public BPlusTreeLeafNodeData(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				KeyValuePairSerialization = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
