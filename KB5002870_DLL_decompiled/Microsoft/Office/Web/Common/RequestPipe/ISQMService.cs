using System.ServiceModel;

namespace Microsoft.Office.Web.Common.RequestPipe;

[ServiceContract]
[ServiceKnownType("GetKnownTypes", typeof(MessageList))]
public interface ISQMService
{
	[OperationContract(IsOneWay = true)]
	void SetDatapointValue(uint datapoint, uint value);

	[OperationContract(IsOneWay = true)]
	void SetDatapointIfMax(uint datapoint, uint value);

	[OperationContract]
	bool SetStreamParameters(uint datapoint, uint maxElements, bool preAllocateMax, ushort width, Sqm.StreamType streamType);

	[OperationContract(IsOneWay = true)]
	void AddTo1WideStream(uint datapoint, uint value);

	[OperationContract(IsOneWay = true)]
	void AddTo2WideStream(uint datapoint, uint value1, uint value2);

	[OperationContract(IsOneWay = true)]
	void AddTo3WideStream(uint datapoint, uint value1, uint value2, uint value3);
}
