namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

internal interface IQueueMessageTraceLogger
{
	string GetTraceMessage(string message);
}
