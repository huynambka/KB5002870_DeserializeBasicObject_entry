using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectQueueSender
{
	private static void HandleMessageGroup(Sender sender, Guid projectUid, QueueConstants.QueueMsgType msgType, object message, JobTicket jobTicket, bool higherPriority = false)
	{
		sender.BeginMessageGroup(msgType, higherPriority ? QueueConstants.QueueMsgPriority.MediumHighPriority : QueueConstants.QueueMsgPriority.StandardPriority, projectUid, jobTicket);
		sender.Send(message);
		sender.EndMessageGroup();
	}

	internal static void ProcessMessage(IPlatformContext context, Guid projectUid, QueueConstants.QueueMsgType msgType, object message, JobTicket jobTicket, bool higherPriority = false)
	{
		QueueSystem queueSystem = new QueueSystem(context);
		Sender queueSender = queueSystem.GetQueueSender();
		try
		{
			HandleMessageGroup(queueSender, projectUid, msgType, message, jobTicket, higherPriority);
		}
		catch (Exception ex)
		{
			if (ex is CorrelationBlockedException)
			{
				context.Error.SendTraceTag(3547654u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Failed to process message due to blocked correlation : {0}", ex);
			}
			else
			{
				GeneralExceptionHandler.SendTraceTag(947091834u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, ex, "Exception during processing message.");
				context.Error.AddGeneralErrorTag(896825955u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.GeneralQueueException, ex);
			}
		}
	}
}
