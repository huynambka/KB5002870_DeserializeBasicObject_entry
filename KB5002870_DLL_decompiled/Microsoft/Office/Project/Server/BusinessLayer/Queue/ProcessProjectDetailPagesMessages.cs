using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.PDPUpdateProjectImpacts, QueueConstants.QueueID.ProjectQ)]
internal class ProcessProjectDetailPagesMessages : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessProjectDetailPagesMessages(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		try
		{
			QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
			if (messageType == QueueConstants.QueueMsgType.PDPUpdateProjectImpacts)
			{
				if (msg.MessageBody is UpdateProjectImpactValuesMessage)
				{
					mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
					if (msg.MessageBody is UpdateProjectImpactValuesMessage updateProjectImpactValuesMessage)
					{
						Project project = new Project(_context);
						project.HandleUpdateProjectImpactValues(updateProjectImpactValuesMessage.ProjectUid, updateProjectImpactValuesMessage.ProjImpactDS);
						flag = true;
					}
					else
					{
						_context.Error.SendTraceTag(862663285u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid message body for " + messageGroup.MessageType);
						mContext.ReturnValue = QueueProcReturnType.AbortGroup;
					}
				}
				else
				{
					_context.Error.SendTraceTag(862663286u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Message Type");
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
			}
			else
			{
				_context.Error.SendTraceTag(862663287u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(862663289u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
		if (messageType == QueueConstants.QueueMsgType.PDPUpdateProjectImpacts && messageGroup.DuplicatesExist)
		{
			_context.Error.SendTraceTag(862663473u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate UpgradeLWPToRealProjectMessage message");
			mContext.ReturnValue = QueueProcReturnType.SkipGroup;
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
		_ = 100;
	}
}
