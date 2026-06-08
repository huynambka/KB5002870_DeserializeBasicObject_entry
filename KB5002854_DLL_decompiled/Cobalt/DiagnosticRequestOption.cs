using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class DiagnosticRequestOption : RequestOptionBase<DiagnosticRequestOption.InputType, DiagnosticRequestOption.OutputType>
{
	[AutoRandomFromFields]
	public class InputType : RequestOptionInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

		public bool? ForceRevisionChainOptimization { get; set; }

		public InputType()
		{
		}

		public override void AddToOptionCollection(RequestOptionCollection optionCollection)
		{
			optionCollection.Option<DiagnosticRequestOption>().Input = this;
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
				num++;
				if (ForceRevisionChainOptimization.HasValue)
				{
					num += BoolBinarySerializer.GetBinarySerializedSize(ForceRevisionChainOptimization.Value);
				}
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				if (ForceRevisionChainOptimization.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					BoolBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ForceRevisionChainOptimization.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				writer.Finish();
			}
		}

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems && binaryItemGroupReader.BinaryReader.ReadByte() > 0)
				{
					ForceRevisionChainOptimization = BoolBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			ForceRevisionChainOptimization = source.ForceRevisionChainOptimization;
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	public class OutputType : RequestOptionOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

		public bool ForcedOptimizationOccurred { get; set; }

		public OutputType()
		{
		}

		public override void AddToOptionCollection(RequestOptionCollection optionCollection)
		{
			optionCollection.Option<DiagnosticRequestOption>().Output = this;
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
				b = (byte)(b | (ForcedOptimizationOccurred ? 1 : 0));
				ulong num = 0uL;
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				binarySerializationWriter.BinaryWriter.Write(b);
				writer.Finish();
			}
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					byte b = binaryItemGroupReader.BinaryReader.ReadByte();
					ForcedOptimizationOccurred = (b & 1) > 0;
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			ForcedOptimizationOccurred = source.ForcedOptimizationOccurred;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestOptionKind Kind => RequestOptionKind.DiagnosticRequestOption;

	public DiagnosticRequestOption()
	{
	}

	protected DiagnosticRequestOption(DiagnosticRequestOption source)
		: base((RequestOptionBase<InputType, OutputType>)source)
	{
	}

	public override object Clone()
	{
		return new DiagnosticRequestOption(this);
	}
}
