using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class CoreRequestOption : RequestOptionBase<CoreRequestOption.InputType, CoreRequestOption.OutputType>
{
	[AutoRandomFromFields]
	public class InputType : RequestOptionInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

		public FilePartitionId PartitionId { get; set; }

		public InputType()
		{
		}

		public override void AddToOptionCollection(RequestOptionCollection optionCollection)
		{
			optionCollection.Option<CoreRequestOption>().Input = this;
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
			num = checked(num + FilePartitionId.GetBinarySerializedSize(PartitionId));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			FilePartitionId.WriteToBinary(binarySerializationWriter.BinaryWriter, PartitionId);
			writer.Finish();
		}

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					PartitionId = FilePartitionId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			PartitionId = source.PartitionId;
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	public class OutputType : RequestOptionOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

		public OutputType()
		{
		}

		public override void AddToOptionCollection(RequestOptionCollection optionCollection)
		{
			optionCollection.Option<CoreRequestOption>().Output = this;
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

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
		}

		protected OutputType(OutputType source)
			: base(source)
		{
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestOptionKind Kind => RequestOptionKind.CoreRequestOption;

	public CoreRequestOption()
	{
	}

	protected CoreRequestOption(CoreRequestOption source)
		: base((RequestOptionBase<InputType, OutputType>)source)
	{
	}

	public override object Clone()
	{
		return new CoreRequestOption(this);
	}
}
