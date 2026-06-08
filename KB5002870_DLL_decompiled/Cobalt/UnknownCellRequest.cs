using Cobalt.Serialization;
using Cobalt.SerializationElements.UnknownCellRequest.InputType;
using Cobalt.SerializationElements.UnknownCellRequest.OutputType;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;

namespace Cobalt;

[Request(RequestCategory.Cell)]
public class UnknownCellRequest : RequestBase<UnknownCellRequest, UnknownCellRequest.InputType, UnknownCellRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : InputData
	{
		public override object Clone()
		{
			return new InputType();
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new Cobalt.SerializationElements.UnknownCellRequest.InputType.RootElement(), idOfRootElement);
		}

		public static InputType Deserialize(Cobalt.SerializationElements.UnknownCellRequest.InputType.RootElement element)
		{
			return new InputType();
		}
	}

	[AutoRandomFromFields]
	[RequestOutput]
	public class OutputType : OutputData
	{
		public override object Clone()
		{
			return new OutputType();
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new Cobalt.SerializationElements.UnknownCellRequest.OutputType.RootElement(), idOfRootElement);
		}

		public static OutputType Deserialize(Cobalt.SerializationElements.UnknownCellRequest.OutputType.RootElement element)
		{
			return new OutputType();
		}
	}

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.Unknown;

	public override RequestKind Kind => RequestKind.UnknownCellRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		EnsureInputObject();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 131)
			{
				PartitionIdSO partitionIdSO = parser.Current<PartitionIdSO>();
				PartitionId = new FilePartitionId(partitionIdSO.PartitionId);
			}
		}
	}

	public void DeserializeResponseFromStreamObjects(StreamObjectParser parser)
	{
		parser.MoveToEnd();
		EnsureOutputObject();
	}
}
