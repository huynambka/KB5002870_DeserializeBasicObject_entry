using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class ServerDiagnosticOption : RequestOptionBase<ServerDiagnosticOption.InputType, ServerDiagnosticOption.OutputType>
{
	[AutoRandomFromFields]
	public class InputType : RequestOptionInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 4u);

		public InputType()
		{
		}

		public override void AddToOptionCollection(RequestOptionCollection optionCollection)
		{
			optionCollection.Option<ServerDiagnosticOption>().Input = this;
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

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
		}

		protected InputType(InputType source)
			: base(source)
		{
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	public class OutputType : RequestOptionOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 4u);

		public string CorrelationId { get; set; }

		public OutputType()
		{
		}

		public override void AddToOptionCollection(RequestOptionCollection optionCollection)
		{
			optionCollection.Option<ServerDiagnosticOption>().Output = this;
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
			num = checked(num + StringBinarySerializer.GetBinarySerializedSize(CorrelationId));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CorrelationId);
			writer.Finish();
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
					CorrelationId = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			CorrelationId = ((source.CorrelationId != null) ? ((string)source.CorrelationId.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestOptionKind Kind => RequestOptionKind.ServerDiagnosticOption;

	public ServerDiagnosticOption()
	{
	}

	protected ServerDiagnosticOption(ServerDiagnosticOption source)
		: base((RequestOptionBase<InputType, OutputType>)source)
	{
	}

	public override object Clone()
	{
		return new ServerDiagnosticOption(this);
	}
}
