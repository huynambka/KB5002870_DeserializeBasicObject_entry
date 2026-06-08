using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Administration.CrossFarm;

internal interface ICrossFarmMessageHandler
{
	string MessageType { get; }

	SPOperationId MessageOperationId { get; }

	SPOperationId MessageLatencyOperationId { get; }

	bool ProcessMessage(string messageId, byte[] messageBody);
}
