using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;

internal class TimeSheetQueueSender
{
	public static void SendTimeSheetMessageGroup(IPlatformContext context, Guid correlationUid, Guid jobUid, QueueConstants.QueueMsgType msgType, params object[] queueMessages)
	{
		QueueSystem queueSystem = new QueueSystem(context);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(msgType, QueueConstants.QueueMsgPriority.StandardPriority, correlationUid, jobUid);
		foreach (object messageBody in queueMessages)
		{
			queueSender.Send(messageBody);
		}
		queueSender.EndMessageGroup();
	}
}
