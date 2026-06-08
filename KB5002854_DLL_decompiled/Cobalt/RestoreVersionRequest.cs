using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[FssHttpSerializable("Versioning", "RestoreVersion")]
[Request(RequestCategory.Versioning)]
[RequestSupportsCProtocol]
public class RestoreVersionRequest : RequestBase<RestoreVersionRequest.InputType, RestoreVersionRequest.OutputType>, IRequestFssHttpSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 49u);

		public VersionToken VersionNumber { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			RestoreVersionRequest restoreVersionRequest = requestBatch.CreateRequest<RestoreVersionRequest>();
			restoreVersionRequest.Input = this;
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
			if (VersionNumber != null)
			{
				VersionNumber.Serialize(writer, 2);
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
					VersionNumber = VersionToken.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			VersionNumber = ((source.VersionNumber != null) ? ((VersionToken)source.VersionNumber.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 49u);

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

	public override RequestKind Kind => RequestKind.RestoreVersionRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		VersionToken versionNumber = base.Input.VersionNumber;
		if (!(versionNumber == null))
		{
			xmlAttributeCache.SetAttribute("VersionTokenData", versionNumber.Serialize().ToBase64());
			string value = ((versionNumber as MajorMinorVersionToken != null) ? versionNumber.ToString() : "0");
			xmlAttributeCache.SetAttribute("Version", value);
		}
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		VersionToken versionToken = null;
		string text = xmlAttributeCache.AttributeAsString("VersionTokenData", null, nullIfNotFound: true);
		string value = xmlAttributeCache.AttributeAsString("Version", "0");
		versionToken = ((text == null) ? MajorMinorVersionToken.Parse(value) : VersionToken.Deserialize(Atom.CreateFromBase64(text)));
		base.Input = new InputType
		{
			VersionNumber = versionToken
		};
	}

	public void DeserializeRequestInputFromFssHttp(XmlReader xmlReader)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Output = new OutputType();
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
	}
}
