using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.StatusApproval, QueueConstants.QueueID.ProjectQ)]
internal class ProcessStatusApprovalMessage : ProcessMessageBase
{
	private const string StatusApprovalSessionDescription = "StatusApproval";

	private const int WriteLockSleepBeforeRetry = 2;

	private IPlatformContext _context;

	public ProcessStatusApprovalMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		try
		{
			_context.Error.ClearAllErrors();
			mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
			if (msg.MessageBody == null)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(947151989u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "[QUEUE] {0}", "Null Status Approval Message Body");
				}
				_context.Error.AddGeneralErrorTag(929575289u, ULSCat.msoulscat_PS_ProjectStatus, "Null Status Approval Message Body", PSErrorID.StatusingApplyUpdatesFailure, jobTicket.JobInfoUID, jobTicket.JobUID, msg.MessageId, "Null Status Approval Message Body");
			}
			else if (QueueConstants.QueueMsgType.StatusApproval != messageGroup.MessageType)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(947151990u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid Status Approval Message Group Type " + messageGroup.MessageType);
				}
				_context.Error.AddGeneralErrorTag(929575290u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid Status Approval Message Group Type " + messageGroup.MessageType, PSErrorID.StatusingApplyUpdatesFailure, jobTicket.JobInfoUID, jobTicket.JobUID, msg.MessageId, "Invalid Status Approval Message Group Type " + messageGroup.MessageType);
			}
			else if (msg.MessageBody is StatusApprovalMessage)
			{
				if (ApplyStatusUpdates(msg, messageGroup, jobTicket, mContext))
				{
					mContext.ReturnValue = ((mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
				}
			}
			else if (msg.MessageBody is StatusApprovalCheckOutProjectMessage)
			{
				if (CheckOutProject(msg, messageGroup, jobTicket, mContext))
				{
					mContext.ReturnValue = ((mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
				}
			}
			else if (msg.MessageBody is StatusApprovalCheckInProjectMessage)
			{
				if (CheckInProject(msg, messageGroup, jobTicket, mContext))
				{
					mContext.ReturnValue = ((mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
				}
			}
			else if (msg.MessageBody is StatusApprovalAcquireProjectWriteLockMessage)
			{
				if (AcquireWriteLock(msg, messageGroup, jobTicket, mContext))
				{
					mContext.ReturnValue = ((mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
				}
			}
			else if (msg.MessageBody is StatusApprovalReleaseProjectWriteLockMessage)
			{
				if (ReleaseWriteLock(msg, messageGroup, jobTicket, mContext))
				{
					mContext.ReturnValue = ((mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
				}
			}
			else if (msg.MessageBody is StatusApprovalAutoPublishProjectMessage)
			{
				if (AutoPublishProject(msg, messageGroup, jobTicket, mContext))
				{
					mContext.ReturnValue = ((mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
				}
			}
			else
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(947151991u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid Status Approval Message Body Type " + msg.MessageBody.ToString());
				}
				_context.Error.AddGeneralErrorTag(929575472u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid Status Approval Message Body Type " + msg.MessageBody.ToString(), PSErrorID.StatusingApplyUpdatesFailure, jobTicket.JobInfoUID, jobTicket.JobUID, msg.MessageId, "Invalid Status Approval Message Body Type " + msg.MessageBody.ToString());
			}
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(929575473u, ULSCat.msoulscat_PS_ProjectStatus, ex.Message, PSErrorID.StatusingApplyUpdatesFailure, jobTicket.JobInfoUID, jobTicket.JobUID, msg.MessageId, ex);
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		QLSStatusApproval qLSStatusApproval = new QLSStatusApproval(mContext.GetQueueLocalStorage());
		if (qLSStatusApproval.WriteLockAcquired)
		{
			Project project = new Project(_context);
			project.ReleaseWriteLock(qLSStatusApproval.ProjectGuid, qLSStatusApproval.UserGuid, qLSStatusApproval.SessionGuid, qLSStatusApproval.Store, qLSStatusApproval.IgnoreCheckOutSession);
		}
		mContext.SetQueueLocalStorage(null);
	}

	private bool ApplyStatusUpdates(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		StatusApprovalMessage statusApprovalMessage = msg.MessageBody as StatusApprovalMessage;
		_context.Error.SendTraceTag(947151993u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "[QUEUE] ApplyStatusUpdates:: project = {0}, job = {1}", statusApprovalMessage.ProjectID, statusApprovalMessage.JobID);
		using StatusApprovalMessageHandler statusApprovalMessageHandler = new StatusApprovalMessageHandler(_context);
		StatusApprovalMessageHandlerResult statusApprovalMessageHandlerResult = statusApprovalMessageHandler.Process(statusApprovalMessage);
		if (statusApprovalMessageHandlerResult == StatusApprovalMessageHandlerResult.CanceledByEventHandler)
		{
			mContext.ReturnValue = QueueProcReturnType.CancelGroup;
			mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
		}
		return statusApprovalMessageHandlerResult != StatusApprovalMessageHandlerResult.InternalError;
	}

	private bool CheckOutProject(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_context.Error.SendTraceTag(947151994u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "[QUEUE] {0}", "StatusApprovalCheckOutProjectMessage");
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		StatusApprovalCheckOutProjectMessage statusApprovalCheckOutProjectMessage = msg.MessageBody as StatusApprovalCheckOutProjectMessage;
		Project project = new Project(_context);
		project.CheckOutProject(statusApprovalCheckOutProjectMessage.ProjectID, statusApprovalCheckOutProjectMessage.SessionID, "StatusApproval", bypassOwnerValidation: true, ignoreDocLibMpps: false, ignoreExistence: false, Microsoft.Office.Project.Server.Library.Project.ProjectType.Void);
		if (_context.Error.HasErrors && PSErrorID.CICOAlreadyCheckedOutInSameSession == _context.Error.LastError)
		{
			_context.Error.ClearAllErrors();
		}
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(947152176u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "[QUEUE] {0}", string.Concat("Skipping status approval job ", jobTicket.JobUID, " for project ", jobTicket.JobInfoUID, " due to project checkout error: ", _context.Error.LastError));
			_context.Error.ClearAllErrors();
			mContext.ReturnValue = QueueProcReturnType.SkipGroup;
		}
		return !_context.Error.HasErrors;
	}

	private bool CheckInProject(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_context.Error.SendTraceTag(947152177u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "[QUEUE] {0}", "StatusApprovalCheckInProjectMessage");
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		StatusApprovalCheckInProjectMessage statusApprovalCheckInProjectMessage = msg.MessageBody as StatusApprovalCheckInProjectMessage;
		Project project = new Project(_context);
		project.QueueCheckInProject(PSUtility.NewSequentialUid(), statusApprovalCheckInProjectMessage.ProjectID, force: false, statusApprovalCheckInProjectMessage.SessionID, "StatusApproval");
		return !_context.Error.HasErrors;
	}

	private bool AcquireWriteLock(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_context.Error.SendTraceTag(947152178u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "[QUEUE] {0}", "StatusApprovalAcquireProjectWriteLockMessage");
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		StatusApprovalAcquireProjectWriteLockMessage statusApprovalAcquireProjectWriteLockMessage = msg.MessageBody as StatusApprovalAcquireProjectWriteLockMessage;
		Project project = new Project(_context);
		project.AcquireWriteLock(statusApprovalAcquireProjectWriteLockMessage.ProjectID, _context.ResId, statusApprovalAcquireProjectWriteLockMessage.SessionID, getPendingLock: true, DataStoreEnum.WorkingStore, statusApprovalAcquireProjectWriteLockMessage.IgnoreCheckOutSession);
		if (_context.Error.HasErrors && _context.Error.HasGeneralError(PSErrorID.ProjectHasReadLock.ToString()))
		{
			mContext.WakeupTime = new TimeSpan(0, 0, 2);
		}
		if (!_context.Error.HasErrors)
		{
			QLSStatusApproval qLSStatusApproval = new QLSStatusApproval(mContext.GetQueueLocalStorage());
			qLSStatusApproval.WriteLockAcquired = true;
			qLSStatusApproval.IgnoreCheckOutSession = statusApprovalAcquireProjectWriteLockMessage.IgnoreCheckOutSession;
			qLSStatusApproval.ProjectGuid = statusApprovalAcquireProjectWriteLockMessage.ProjectID;
			qLSStatusApproval.UserGuid = statusApprovalAcquireProjectWriteLockMessage.UserID;
			qLSStatusApproval.SessionGuid = statusApprovalAcquireProjectWriteLockMessage.SessionID;
			mContext.SetQueueLocalStorage(qLSStatusApproval.QLSBlob);
		}
		return !_context.Error.HasErrors;
	}

	private bool ReleaseWriteLock(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_context.Error.SendTraceTag(947152179u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "[QUEUE] {0}", "StatusApprovalReleaseProjectWriteLockMessage");
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		StatusApprovalReleaseProjectWriteLockMessage statusApprovalReleaseProjectWriteLockMessage = msg.MessageBody as StatusApprovalReleaseProjectWriteLockMessage;
		Project project = new Project(_context);
		project.ReleaseWriteLock(statusApprovalReleaseProjectWriteLockMessage.ProjectID, _context.ResId, statusApprovalReleaseProjectWriteLockMessage.SessionID, DataStoreEnum.WorkingStore, statusApprovalReleaseProjectWriteLockMessage.IgnoreCheckOutSession);
		if (!_context.Error.HasErrors)
		{
			QLSStatusApproval qLSStatusApproval = new QLSStatusApproval(mContext.GetQueueLocalStorage());
			qLSStatusApproval.WriteLockAcquired = false;
			mContext.SetQueueLocalStorage(qLSStatusApproval.QLSBlob);
		}
		return !_context.Error.HasErrors;
	}

	private bool AutoPublishProject(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_context.Error.SendTraceTag(2184005u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "[QUEUE] {0}", "StatusApprovalAutoPublishProjectMessage");
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		StatusApprovalAutoPublishProjectMessage statusApprovalAutoPublishProjectMessage = msg.MessageBody as StatusApprovalAutoPublishProjectMessage;
		Project project = new Project(_context);
		_context.Error.SendTraceTag(2184006u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "[QUEUE] Autopublish project: {0}", statusApprovalAutoPublishProjectMessage.ProjectID);
		project.QueuePublish(PSUtility.NewSequentialUid(), statusApprovalAutoPublishProjectMessage.ProjectID, fullPublish: false, null, PSSecurityCategoryPermission.PublishProject, bypassOwnerValidation: true);
		return !_context.Error.HasErrors;
	}
}
