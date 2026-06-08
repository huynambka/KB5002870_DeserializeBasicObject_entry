using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[FssHttpSerializable("EditorsTable", "JoinEditingSession")]
[Request(RequestCategory.EditorsTable)]
[RequestSupportsCProtocol]
public class JoinEditingSessionRequest : RequestBase<JoinEditingSessionRequest.InputType, JoinEditingSessionRequest.OutputType>, IRequestFssHttpSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 27u);

		public ArrayGuid ClientId { get; set; }

		public bool AsEditor { get; set; }

		public uint Timeout { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			JoinEditingSessionRequest joinEditingSessionRequest = requestBatch.CreateRequest<JoinEditingSessionRequest>();
			joinEditingSessionRequest.Input = this;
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
				b = (byte)(b | (AsEditor ? 1 : 0));
				ulong num = 0uL;
				num += ArrayGuid.GetBinarySerializedSize(ClientId);
				num += UInt32BinarySerializer.GetBinarySerializedSize(Timeout);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, ClientId);
				UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Timeout);
				binarySerializationWriter.BinaryWriter.Write(b);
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
					ClientId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						Timeout = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							byte b = binaryItemGroupReader.BinaryReader.ReadByte();
							AsEditor = (b & 1) > 0;
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			ClientId = source.ClientId;
			AsEditor = source.AsEditor;
			Timeout = source.Timeout;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 27u);

		public CoauthStatusType CoauthStatus { get; set; }

		public ArrayGuid TransitionId { get; set; }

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
			ulong num = 0uL;
			checked
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)CoauthStatus));
				num += ArrayGuid.GetBinarySerializedSize(TransitionId);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)CoauthStatus);
			ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, TransitionId);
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
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					CoauthStatus = (CoauthStatusType)checked((uint)num);
					if (binaryItemGroupReader.MoreItems)
					{
						TransitionId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			CoauthStatus = source.CoauthStatus;
			TransitionId = source.TransitionId;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.JoinEditingSessionRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("ClientID", base.Input.ClientId);
		xmlAttributeCache.SetAttribute("AsEditor", base.Input.AsEditor);
		xmlAttributeCache.SetAttribute("Timeout", base.Input.Timeout);
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("CoauthStatus", base.Output.CoauthStatus.ToString());
		xmlAttributeCache.SetAttribute("TransitionID", base.Output.TransitionId);
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Input = new InputType
		{
			ClientId = xmlAttributeCache.AttributeAsGuid("ClientID"),
			AsEditor = xmlAttributeCache.AttributeAsBool("AsEditor"),
			Timeout = xmlAttributeCache.AttributeAsUint("Timeout")
		};
	}

	public void DeserializeRequestInputFromFssHttp(XmlReader xmlReader)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Output = new OutputType
		{
			CoauthStatus = FssHttpProtocol.CoauthStatusTypeFromString(xmlAttributeCache.AttributeAsString("CoauthStatus", string.Empty)),
			TransitionId = xmlAttributeCache.AttributeAsGuid("TransitionID", ArrayGuid.Empty)
		};
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
	}
}
