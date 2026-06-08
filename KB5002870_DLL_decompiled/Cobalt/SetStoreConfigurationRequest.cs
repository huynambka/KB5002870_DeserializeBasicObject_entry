using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[Request(RequestCategory.Cell)]
[RequestSupportsCProtocol]
public class SetStoreConfigurationRequest : RequestBase<SetStoreConfigurationRequest.InputType, SetStoreConfigurationRequest.OutputType>
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 51u);

		public StoreConfiguration StoreConfiguration { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			SetStoreConfigurationRequest setStoreConfigurationRequest = requestBatch.CreateRequest<SetStoreConfigurationRequest>();
			setStoreConfigurationRequest.Input = this;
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
			if (StoreConfiguration != null)
			{
				StoreConfiguration.Serialize(writer, 2, 0);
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
					StoreConfiguration = StoreConfiguration.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			StoreConfiguration = ((source.StoreConfiguration != null) ? ((StoreConfiguration)source.StoreConfiguration.Clone()) : null);
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	[RequestOutput]
	public class OutputType : RequestOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 51u);

		public OutputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			Request request = requestBatch.GetRequest(requestId);
			request.OutputObject = this;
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

	public override RequestKind Kind => RequestKind.SetStoreConfigurationRequest;

	public override bool FailOnFileNotFound => true;

	public override bool TargetsSpecificPartition => true;
}
