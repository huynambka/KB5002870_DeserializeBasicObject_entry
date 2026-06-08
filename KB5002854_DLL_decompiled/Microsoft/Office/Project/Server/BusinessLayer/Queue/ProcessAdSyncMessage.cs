using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.AdSyncERP, QueueConstants.QueueID.TimesheetQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.AdSyncGroup, QueueConstants.QueueID.TimesheetQ)]
internal class ProcessAdSyncMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessAdSyncMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		try
		{
			switch (messageGroup.MessageType)
			{
			case QueueConstants.QueueMsgType.AdSyncERP:
				mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
				mContext.MessageRetryLimitOverride = 0;
				if (msg.MessageBody is AdSyncERPMessage)
				{
					AdSync adSync2 = new AdSync(_context);
					if (adSync2.ExecuteERPSync(mContext))
					{
						mContext.ReturnValue = QueueProcReturnType.Success;
					}
				}
				else
				{
					_context.Error.SendTraceTag(947139383u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid ADSyncERP Message Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.AdSyncGroup:
				mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
				mContext.MessageRetryLimitOverride = 0;
				if (msg.MessageBody is AdSyncGroupMessage)
				{
					AdSync adSync = new AdSync(_context);
					if (adSync.ExecuteGroupsSync(mContext))
					{
						mContext.ReturnValue = QueueProcReturnType.Success;
					}
				}
				else
				{
					_context.Error.SendTraceTag(947139384u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid ADSyncGroup Message Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			default:
				_context.Error.SendTraceTag(947139385u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139425u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		switch (messageGroup.MessageType)
		{
		case QueueConstants.QueueMsgType.AdSyncERP:
			if (messageGroup.DuplicatesExist)
			{
				_context.Error.SendTraceTag(947139426u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate ADSyncERP message");
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
			}
			break;
		case QueueConstants.QueueMsgType.AdSyncGroup:
			if (messageGroup.DuplicatesExist)
			{
				_context.Error.SendTraceTag(947139427u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate ADSyncGroup message");
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
			}
			break;
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		switch (messageGroup.MessageType)
		{
		}
	}
}
