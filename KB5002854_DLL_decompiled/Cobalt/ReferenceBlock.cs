using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class ReferenceBlock : DiffBlock, IEquatable<ReferenceBlock>
{
	public const ulong BlockSizeNGSC = 20uL;

	public Range ByteRange { get; private set; }

	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

	public ReferenceBlock(Range byteRange, ulong startPositionNew)
		: base(startPositionNew)
	{
		if (ByteRange == null)
		{
			throw new ArgumentNullException("byteRange");
		}
		ByteRange = byteRange;
	}

	public override void WriteTo(CobaltBinaryWriter writer)
	{
		writer.Write(0);
		writer.Write(ByteRange.First);
		writer.Write(ByteRange.Length);
	}

	public bool Equals(ReferenceBlock other)
	{
		if (object.ReferenceEquals(other, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (ByteRange.Equals(other.ByteRange))
		{
			return base.StartPositionNew == other.StartPositionNew;
		}
		return false;
	}

	public override bool Equals(object right)
	{
		if (object.ReferenceEquals(right, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return Equals(right as ReferenceBlock);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(base.GetHashCode(), ByteRange.GetHashCode());
	}

	public override ulong GetSerializedSizeNGSC()
	{
		return 20uL;
	}

	public override bool TryAppend(DiffBlock diffBlock)
	{
		if (diffBlock is ReferenceBlock referenceBlock && checked(base.StartPositionNew + ByteRange.Length) == referenceBlock.StartPositionNew && ByteRange.IsAdjacent(referenceBlock.ByteRange) && ByteRange.IsBefore(referenceBlock.ByteRange))
		{
			ByteRange = Range.Union(ByteRange, (diffBlock as ReferenceBlock).ByteRange);
			return true;
		}
		return false;
	}

	public ReferenceBlock()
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
		num = checked(num + Range.GetBinarySerializedSize(ByteRange));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		Range.WriteToBinary(binarySerializationWriter.BinaryWriter, ByteRange);
		writer.Finish();
	}

	public ReferenceBlock(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				ByteRange = Range.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected ReferenceBlock(ReferenceBlock source)
	{
		ByteRange = source.ByteRange;
	}

	public override object Clone()
	{
		return new ReferenceBlock(this);
	}
}
