using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingSyncGlobalData, QueueConstants.QueueID.ProjectQ)]
internal class SyncGlobalDataMessageProcessor : RDSBaseMessageProcessor
{
	public SyncGlobalDataMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		try
		{
			mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
			ReportSynchronizeGlobalDataWithRDBEx msg2;
			if (msg.MessageBody == null)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High))
				{
					m_context.Error.SendTraceTag(1635085426u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[QUEUE] {0}", "Null ReportSynchronizeGlobalDataWithRDB Message Body");
				}
				m_context.Error.AddGeneralErrorTag(1635085427u, ULSCat.msoulscat_PS_ProjectReporting, "Null ReportSynchronizeGlobalDataWithRDB Message Body", PSErrorID.ReportingSyncGlobalDataMessageFailed, jobTicket.JobUID, msg.MessageId, "Null ReportSynchronizeGlobalDataWithRDB Message Body");
			}
			else if (QueueConstants.QueueMsgType.ReportingSyncGlobalData != messageGroup.MessageType)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High))
				{
					m_context.Error.SendTraceTag(1635085430u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid ReportSynchronizeGlobalDataWithRDB Message Group Type " + messageGroup.MessageType);
				}
				m_context.Error.AddGeneralErrorTag(1635085665u, ULSCat.msoulscat_PS_ProjectReporting, "Invalid ReportSynchronizeGlobalDataWithRDB Message Group Type " + messageGroup.MessageType, PSErrorID.ReportingSyncGlobalDataMessageFailed, jobTicket.JobUID, msg.MessageId, "Invalid ReportSynchronizeGlobalDataWithRDB Message Group Type " + messageGroup.MessageType);
			}
			else if (GetMessage(msg.MessageBody, out msg2))
			{
				if (CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket) && SynchronizeGlobalDataWithRDB(msg2, messageGroup, jobTicket, mContext))
				{
					mContext.ReturnValue = QueueProcReturnType.Success;
				}
			}
			else
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High))
				{
					m_context.Error.SendTraceTag(1635085666u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid ReportSynchronizeGlobalDataWithRDB Message Body Type " + msg.MessageBody.ToString());
				}
				m_context.Error.AddGeneralErrorTag(1635085667u, ULSCat.msoulscat_PS_ProjectReporting, "Invalid ReportSynchronizeGlobalDataWithRDB Message Body Type " + msg.MessageBody.ToString(), PSErrorID.ReportingSyncGlobalDataMessageFailed, jobTicket.JobUID, msg.MessageId, "Invalid ReportSynchronizeGlobalDataWithRDB Message Body Type " + msg.MessageBody.ToString());
			}
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High))
			{
				m_context.Error.SendTraceTag(1635085668u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "{0}", ex);
			}
			m_context.Error.AddGeneralErrorTag(1635085669u, ULSCat.msoulscat_PS_ProjectReporting, ex.Message, PSErrorID.ReportingSyncGlobalDataMessageFailed, jobTicket.JobUID, msg.MessageId, GetSafeExceptionMessage(ex));
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	private bool SynchronizeGlobalDataWithRDB(ReportSynchronizeGlobalDataWithRDBEx msgObj, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		m_context.Error.SendTraceTag(1635085670u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[QUEUE] {0}", "ReportSynchronizeGlobalDataWithRDB");
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		WinProj winProj = new WinProj(m_context);
		winProj.SyncReportingDBWithGlobalDataHelper(msgObj.SynchronizationPhase);
		return !m_context.Error.HasErrors;
	}

	private static bool GetMessage(object msgBody, out ReportSynchronizeGlobalDataWithRDBEx msg)
	{
		msg = msgBody as ReportSynchronizeGlobalDataWithRDBEx;
		return msg != null;
	}
}
