using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Errors;

internal class QErrorRouter : IErrorRouter
{
	private MessageProcessorContext _messageProcessorContext;

	public QErrorRouter(MessageProcessorContext messageProcessorContext)
	{
		_messageProcessorContext = messageProcessorContext;
	}

	public ErrorRouterInfo GetErrorRouterInfo(ULSEvent evtId)
	{
		ErrorRouterInfo errorRouterInfo = new ErrorRouterInfo();
		errorRouterInfo.SendEvent = false;
		errorRouterInfo.SendTrace = true;
		if (evtId != null)
		{
			if (_messageProcessorContext.MessageRetryCount == _messageProcessorContext.MessageRetryLimitOverride || _messageProcessorContext.ReturnValue == QueueProcReturnType.AbortGroup)
			{
				errorRouterInfo.ULSTraceLevel = ULSTraceLevel.Medium;
			}
			else
			{
				errorRouterInfo.ULSTraceLevel = ULSTraceLevel.Verbose;
			}
		}
		else
		{
			errorRouterInfo.ULSTraceLevel = ULSTraceLevel.Medium;
		}
		return errorRouterInfo;
	}
}
