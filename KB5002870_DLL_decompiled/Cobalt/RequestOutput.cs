using System;
using Cobalt.Serialization;

namespace Cobalt;

public class RequestOutput : ICobaltSerializable
{
	public ulong Id { get; set; }

	public RequestKind Kind { get; set; }

	public Error ErrorIfFailed { get; set; }

	public RequestOutputData OutputData { get; set; }

	public RequestOptionCollectionOutput OptionCollectionOutput { get; set; }

	public RequestOutput()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(Id);
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)Kind));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Id);
		}
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)Kind);
		if (ErrorIfFailed != null)
		{
			ErrorIfFailed.Serialize(writer, 1);
		}
		if (OutputData != null)
		{
			OutputData.Serialize(writer, 2, 0);
		}
		if (OptionCollectionOutput != null)
		{
			OptionCollectionOutput.Serialize(writer, 3, 0);
		}
		writer.WriteEndElement();
	}

	public static RequestOutput Deserialize(SerializationReader reader)
	{
		return new RequestOutput(reader);
	}

	private RequestOutput(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Id = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Kind = (RequestKind)checked((uint)num);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 1:
				ErrorIfFailed = Error.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 2:
				OutputData = RequestOutputData.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 3:
				OptionCollectionOutput = RequestOptionCollectionOutput.Deserialize((BinarySerializationReader)serializationReader);
				break;
			}
		}
	}

	public RequestOutput(Request request)
	{
		Id = request.RequestId;
		Kind = request.Kind;
		ErrorIfFailed = request.Error;
		OutputData = (RequestOutputData)request.OutputObject;
		OptionCollectionOutput = new RequestOptionCollectionOutput(request.RequestOptions);
	}

	public void ApplyToRequestBatch(RequestBatch requestBatch)
	{
		checked
		{
			Request request = requestBatch.GetRequest((uint)Id);
			OptionCollectionOutput.ApplyOutput(request.RequestOptions);
			if (ErrorIfFailed == null)
			{
				OutputData.AddToRequestInRequestBatch(requestBatch, (uint)Id);
				request.SetCompletedSuccessfully();
			}
			else
			{
				request.ForceSetCompletedWithError(ErrorIfFailed);
			}
		}
	}
}
