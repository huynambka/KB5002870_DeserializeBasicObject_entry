using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class CoreRequestBatchOption : RequestBatchOptionBase<CoreRequestBatchOption.InputType, CoreRequestBatchOption.OutputType>
{
	[AutoRandomFromFields]
	public class InputType : RequestBatchOptionInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

		public UserAgent UserAgent { get; set; }

		public RoundtripClientScenario RoundtripClientScenario { get; set; }

		public ulong RequestRepeatInterval { get; set; }

		public ulong TestOption { get; set; }

		public InputType()
		{
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<CoreRequestBatchOption>().Input = this;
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
				num += RoundtripClientScenario.GetBinarySerializedSize(RoundtripClientScenario);
				num += UInt64BinarySerializer.GetBinarySerializedSize(RequestRepeatInterval);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TestOption);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				RoundtripClientScenario.WriteToBinary(binarySerializationWriter.BinaryWriter, RoundtripClientScenario);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, RequestRepeatInterval);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, TestOption);
				if (UserAgent != null)
				{
					UserAgent.Serialize(writer, 2);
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
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					RoundtripClientScenario = RoundtripClientScenario.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						RequestRepeatInterval = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							TestOption = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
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
					UserAgent = UserAgent.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			UserAgent = ((source.UserAgent != null) ? ((UserAgent)source.UserAgent.Clone()) : null);
			RoundtripClientScenario = source.RoundtripClientScenario;
			RequestRepeatInterval = source.RequestRepeatInterval;
			TestOption = source.TestOption;
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	public class OutputType : RequestBatchOptionOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

		public OutputType()
		{
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<CoreRequestBatchOption>().Output = this;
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

	public override RequestBatchOptionKind Kind => RequestBatchOptionKind.CoreRequestBatchOption;

	public CoreRequestBatchOption()
	{
	}

	protected CoreRequestBatchOption(CoreRequestBatchOption source)
		: base((RequestBatchOptionBase<InputType, OutputType>)source)
	{
	}

	public override object Clone()
	{
		return new CoreRequestBatchOption(this);
	}
}
