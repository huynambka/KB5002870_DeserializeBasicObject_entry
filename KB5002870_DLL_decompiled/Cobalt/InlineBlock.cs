using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class InlineBlock : DiffBlock, IEquatable<InlineBlock>
{
	public Atom ChangedBytes { get; private set; }

	public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

	public InlineBlock(ulong startPositionNew, Atom changedBytes)
		: base(startPositionNew)
	{
		ChangedBytes = changedBytes;
	}

	public override void WriteTo(CobaltBinaryWriter writer)
	{
		writer.Write(1);
		writer.Write(ChangedBytes.Length);
		writer.WriteAtom(ChangedBytes);
	}

	public Tuple<InlineBlock, InlineBlock> BreakUpBySize(long firstBlockSize)
	{
		checked
		{
			ulong num = (ulong)ChangedBytes.Length;
			long num2 = firstBlockSize - 4 - 8;
			if (num2 <= 0)
			{
				return new Tuple<InlineBlock, InlineBlock>(null, this);
			}
			ulong num3 = (ulong)num2;
			if (num3 >= num)
			{
				return new Tuple<InlineBlock, InlineBlock>(this, null);
			}
			ulong num4 = num - num3;
			InlineBlock item = new InlineBlock(base.StartPositionNew, ChangedBytes.MakeAtom(Range.CreateFromFirstAndSize(0, num3)));
			InlineBlock item2 = new InlineBlock(base.StartPositionNew + num3, ChangedBytes.MakeAtom(Range.CreateFromFirstAndSize(num3, num4)));
			return new Tuple<InlineBlock, InlineBlock>(item, item2);
		}
	}

	public bool Equals(InlineBlock other)
	{
		if (object.ReferenceEquals(other, null))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		if (ChangedBytes.Equals(other.ChangedBytes))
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
		return Equals(right as InlineBlock);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(base.GetHashCode(), ChangedBytes.GetHashCode());
	}

	public override ulong GetSerializedSizeNGSC()
	{
		return checked(12 + (ulong)ChangedBytes.Length);
	}

	public override bool TryAppend(DiffBlock diffBlock)
	{
		if (diffBlock is InlineBlock inlineBlock && checked(base.StartPositionNew + (ulong)ChangedBytes.Length) == inlineBlock.StartPositionNew)
		{
			AtomBuilder atomBuilder = new AtomBuilder();
			atomBuilder.AppendAtom(ChangedBytes);
			atomBuilder.AppendAtom(inlineBlock.ChangedBytes);
			ChangedBytes = atomBuilder.FinishBuild();
			return true;
		}
		return false;
	}

	public InlineBlock()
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
		num = checked(num + Atom.GetBinarySerializedSize(ChangedBytes));
		binarySerializationWriter.WriteBeginItemGroup(0, num);
		Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, ChangedBytes);
		writer.Finish();
	}

	public InlineBlock(PolymorphicTypeSerializationReader polyReader)
		: base(polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				ChangedBytes = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected InlineBlock(InlineBlock source)
	{
		ChangedBytes = ((source.ChangedBytes != null) ? ((Atom)source.ChangedBytes.Clone()) : null);
	}

	public override object Clone()
	{
		return new InlineBlock(this);
	}
}
