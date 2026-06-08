using System.ServiceModel;

namespace Microsoft.Office.Web.Common.RequestPipe;

[ServiceContract]
[ServiceKnownType("GetKnownTypes", typeof(MessageList))]
public interface ILoggingService
{
	[OperationContract(IsOneWay = true)]
	void TraceTag(uint tag, LogCategory category, Log.Level level, string message);

	[OperationContract(IsOneWay = true)]
	void DebugAssertTag(uint tag, string message);

	[OperationContract]
	void ShipAssertTag(uint tag, LogCategory category, uint nativeThreadId, string message);

	[OperationContract]
	void ReportUnhandledExceptionTag(uint tag, LogCategory category, uint nativeThreadId, WacBucketParameters bucketParameters);

	[OperationContract(IsOneWay = true)]
	void WriteEventTag(uint tag, EventId id, params string[] insertionData);

	[OperationContract(IsOneWay = true)]
	void BatchTrace(TraceRecord[] traceRecords, int count);
}
