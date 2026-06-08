using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BPlusTreeIntermediateNodeData : BPlusTreeNodeData
{
	public override long Size => checked(ChildIdSerialization.Length + KeySerialization.Length);

	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

	public Atom KeySerialization { get; set; }

	public Atom ChildIdSerialization { get; set; }

	public BPlusTreeIntermediateNodeData()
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
		checked
		{
			num += Atom.GetBinarySerializedSize(KeySerialization);
			num += Atom.GetBinarySerializedSize(ChildIdSerialization);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, KeySerialization);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, ChildIdSerialization);
			writer.Finish();
		}
	}

	public BPlusTreeIntermediateNodeData(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				KeySerialization = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					ChildIdSerialization = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
