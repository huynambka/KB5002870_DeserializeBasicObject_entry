using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class DataBlobNodeContents : StreamNodeBaseContents
{
	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 5u);

	public Atom Data { get; set; }

	public DataBlobNodeContents()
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
		num = checked(num + Atom.GetBinarySerializedSize(Data));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Data);
		writer.Finish();
	}

	public DataBlobNodeContents(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Data = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
