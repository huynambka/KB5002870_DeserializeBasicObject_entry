using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[FssHttpSerializable("WhoAmI", null)]
[Request(RequestCategory.Coauth)]
[RequestSupportsCProtocol]
public class WhoAmIRequest : RequestBase<WhoAmIRequest.InputType, WhoAmIRequest.OutputType>, IRequestFssHttpSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 60u);

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			WhoAmIRequest whoAmIRequest = requestBatch.CreateRequest<WhoAmIRequest>();
			whoAmIRequest.Input = this;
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
	[RequestOutput]
	public class OutputType : RequestOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 60u);

		public string UserName { get; set; }

		public string UserLogin { get; set; }

		public string UserEmailAddress { get; set; }

		public string UserSipAddress { get; set; }

		public bool UserIsAnonymous { get; set; }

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
			byte b = 0;
			checked
			{
				b = (byte)(b | (UserIsAnonymous ? 1 : 0));
				ulong num = 0uL;
				num += StringBinarySerializer.GetBinarySerializedSize(UserName);
				num += StringBinarySerializer.GetBinarySerializedSize(UserLogin);
				num += StringBinarySerializer.GetBinarySerializedSize(UserEmailAddress);
				num += StringBinarySerializer.GetBinarySerializedSize(UserSipAddress);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, UserName);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, UserLogin);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, UserEmailAddress);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, UserSipAddress);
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
					UserName = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						UserLogin = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							UserEmailAddress = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								UserSipAddress = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									byte b = binaryItemGroupReader.BinaryReader.ReadByte();
									UserIsAnonymous = (b & 1) > 0;
								}
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			UserName = ((source.UserName != null) ? ((string)source.UserName.Clone()) : null);
			UserLogin = ((source.UserLogin != null) ? ((string)source.UserLogin.Clone()) : null);
			UserEmailAddress = ((source.UserEmailAddress != null) ? ((string)source.UserEmailAddress.Clone()) : null);
			UserSipAddress = ((source.UserSipAddress != null) ? ((string)source.UserSipAddress.Clone()) : null);
			UserIsAnonymous = source.UserIsAnonymous;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.WhoAmIRequest;

	public override bool FailOnFileNotFound => false;

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("UserName", base.Output.UserName);
		xmlAttributeCache.SetAttribute("UserLogin", base.Output.UserLogin);
		xmlAttributeCache.SetAttribute("UserEmailAddress", base.Output.UserEmailAddress);
		xmlAttributeCache.SetAttribute("UserSIPAddress", base.Output.UserSipAddress);
		if (base.Output.UserIsAnonymous)
		{
			xmlAttributeCache.SetAttribute("UserIsAnonymous", base.Output.UserIsAnonymous);
		}
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Input = new InputType();
	}

	public void DeserializeRequestInputFromFssHttp(XmlReader xmlReader)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Output = new OutputType
		{
			UserName = xmlAttributeCache.AttributeAsString("UserName", ""),
			UserLogin = xmlAttributeCache.AttributeAsString("UserLogin", ""),
			UserEmailAddress = xmlAttributeCache.AttributeAsString("UserEmailAddress", ""),
			UserSipAddress = xmlAttributeCache.AttributeAsString("UserSIPAddress", ""),
			UserIsAnonymous = xmlAttributeCache.AttributeAsBool("UserIsAnonymous", false)
		};
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
	}
}
