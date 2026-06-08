using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class GenericPropertiesRequestBatchOption : RequestBatchOptionBase<GenericPropertiesRequestBatchOption.InputType, GenericPropertiesRequestBatchOption.OutputType>
{
	[AutoRandomFromFields]
	public class InputType : RequestBatchOptionInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 5u);

		public PropertyBag Properties { get; set; }

		public InputType()
		{
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<GenericPropertiesRequestBatchOption>().Input = this;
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
			if (Properties != null)
			{
				Properties.Serialize(writer, 2, 0);
			}
			writer.Finish();
		}

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId == 2)
				{
					Properties = PropertyBag.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			Properties = ((source.Properties != null) ? ((PropertyBag)source.Properties.Clone()) : null);
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	public class OutputType : RequestBatchOptionOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 5u);

		public OutputType()
		{
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<GenericPropertiesRequestBatchOption>().Output = this;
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

	public override RequestBatchOptionKind Kind => RequestBatchOptionKind.GenericPropertiesRequestBatchOption;

	public GenericPropertiesRequestBatchOption()
	{
	}

	protected GenericPropertiesRequestBatchOption(GenericPropertiesRequestBatchOption source)
		: base((RequestBatchOptionBase<InputType, OutputType>)source)
	{
	}

	public override object Clone()
	{
		return new GenericPropertiesRequestBatchOption(this);
	}
}
