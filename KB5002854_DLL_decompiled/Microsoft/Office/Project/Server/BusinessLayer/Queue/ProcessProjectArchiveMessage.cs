using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectArchive, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectArchiveRetentionDelete, QueueConstants.QueueID.ProjectQ)]
internal class ProcessProjectArchiveMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	private QLSArchive _qlsArchive;

	public ProcessProjectArchiveMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		try
		{
			switch (messageGroup.MessageType)
			{
			case QueueConstants.QueueMsgType.ProjectArchive:
				if (msg.MessageBody is ArchiveProjectMessage)
				{
					flag = ProcessArchiveProjectMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is DeleteArchivedProjectMessage)
				{
					flag = ProcessDeleteArchivedProjectMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is VerifyWorkingProjectExistsMessage)
				{
					flag = ProcessVerifyWorkingProjectExistsMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is UpdateArchiveDescriptionMessage)
				{
					flag = ProcessUpdateArchiveDescriptionMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is MakeArchivePermanentMessage)
				{
					flag = ProcessMakeArchivePermanentMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ArchiveRetentionDeleteMessage)
				{
					flag = ProcessArchiveRetentionDeleteMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ProjectArchiveParamsMessage)
				{
					flag = ProcessProjectArchiveParamsMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is CheckIsValidVersionUIDMessage)
				{
					flag = ProcessCheckIsValidVersionUIDMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947140149u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid ProjectArchive Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929527149u, ULSCat.msoulscat_PS_ProjectOperations, "", PSErrorID.ArchiveProjectFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.ProjectArchiveRetentionDelete:
				if (msg.MessageBody is ArchiveRetentionDeleteMessage)
				{
					flag = ProcessArchiveRetentionDeleteMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ProjectArchiveParamsMessage)
				{
					flag = ProcessProjectArchiveParamsMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947140150u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid ProjectArchiveRetentionDelete Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929527151u, ULSCat.msoulscat_PS_ProjectOperations, "", PSErrorID.ProjectArchiveRetentionDeleteFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			default:
				_context.Error.SendTraceTag(947140151u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140152u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_qlsArchive = new QLSArchive(mContext.GetQueueLocalStorage());
		switch (messageGroup.MessageType)
		{
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		if (complete)
		{
			mContext.SetQueueLocalStorage(null);
		}
		switch (messageGroup.MessageType)
		{
		}
	}

	private bool ProcessArchiveProjectMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		ArchiveProjectMessage archiveProjectMessage = null;
		try
		{
			archiveProjectMessage = msg.MessageBody as ArchiveProjectMessage;
			int retVal = 0;
			ULS.SendTraceTag(8194248u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Using ProjectArchiver to archive project '{0}' with version '{1}'", _qlsArchive.ProjectUID, _qlsArchive.ArchiveUID);
			ProjectArchiver instance = ProjectArchiver.GetInstance(_context, _qlsArchive.ProjectUID, _qlsArchive.ArchiveUID);
			instance.ExecuteRequest(delegate
			{
				retVal = -1;
			});
			mContext.StageName = string.Empty;
			flag = retVal == 0;
			_context.Error.SendTraceTag(947140153u, ULSCat.msoulscat_PS_ProjectOperations, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "ArchiveProjectMessage: Project: " + _qlsArchive.ProjectUID.ToString(string.Empty, CultureInfo.InvariantCulture) + " Stage " + archiveProjectMessage.Stage + " : " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140193u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140194u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Failed with unexpected exception: ArchiveProjectMessage: Project: " + _qlsArchive.ProjectUID.ToString(string.Empty, CultureInfo.InvariantCulture) + " Stage " + archiveProjectMessage.Stage + " : " + mContext.StageName);
		}
		return flag;
	}

	private bool ProcessUpdateArchiveDescriptionMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		UpdateArchiveDescriptionMessage updateArchiveDescriptionMessage = null;
		try
		{
			_context.Error.SendTraceTag(947140195u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "UpdateArchiveDescriptionMessage");
			updateArchiveDescriptionMessage = msg.MessageBody as UpdateArchiveDescriptionMessage;
			_context.Dal.BeginTransaction();
			_context.Dal.Versions.Project.UpdateProjectVersionDescription(_qlsArchive.ArchiveUID, updateArchiveDescriptionMessage.Description);
			_context.Dal.CommitTransaction();
			result = true;
		}
		catch (Exception ex)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.SendTraceTag(947140196u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140197u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] UpdateArchiveDescriptionMessage failed on archive {0}", _qlsArchive.ArchiveUID);
		}
		return result;
	}

	private bool ProcessMakeArchivePermanentMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947140198u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "MakeArchivePermanentMessage");
			_context.Dal.BeginTransaction();
			_context.Dal.Versions.Project.MakeArchivePermanent(_qlsArchive.ArchiveUID, isPermanent: true);
			_context.Dal.CommitTransaction();
			result = true;
		}
		catch (Exception ex)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.SendTraceTag(947140199u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140200u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] MakeArchivePermanentMessage failed on archive {0}", _qlsArchive.ArchiveUID);
		}
		return result;
	}

	public bool ProcessArchiveRetentionDeleteMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		ArchiveRetentionDeleteMessage archiveRetentionDeleteMessage = null;
		try
		{
			archiveRetentionDeleteMessage = msg.MessageBody as ArchiveRetentionDeleteMessage;
			int retVal = 0;
			ULS.SendTraceTag(8194249u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Using ProjectArchiveRetentionCleaner to delete old versions for project '{0}'", _qlsArchive.ProjectUID);
			ProjectArchiveRetentionCleaner instance = ProjectArchiveRetentionCleaner.GetInstance(_context, _qlsArchive.ProjectUID, _qlsArchive.RetentionPolicy);
			instance.ExecuteRequest(delegate
			{
				retVal = -1;
			});
			mContext.StageName = string.Empty;
			flag = retVal == 0;
			_context.Error.SendTraceTag(947140201u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "ArchiveRetentionDeleteMessage: Project: " + _qlsArchive.ProjectUID.ToString(string.Empty, CultureInfo.InvariantCulture) + " Stage " + archiveRetentionDeleteMessage.Stage + " : " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140202u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140203u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: ArchiveRetentionDeleteMessage: Project: {0} Stage {1} : {2}", _qlsArchive.ProjectUID, archiveRetentionDeleteMessage.Stage.ToString(), mContext.StageName);
		}
		return flag;
	}

	public bool ProcessVerifyWorkingProjectExistsMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		VerifyWorkingProjectExistsMessage verifyWorkingProjectExistsMessage = null;
		try
		{
			_context.Error.SendTraceTag(947140204u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "VerifyWorkingProjectExistsMessage");
			verifyWorkingProjectExistsMessage = msg.MessageBody as VerifyWorkingProjectExistsMessage;
			flag = _context.Dal.Working.Project.CheckProjectExists(verifyWorkingProjectExistsMessage.ProjectUID);
			if (!flag)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				_context.Error.SendTraceTag(947140205u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Project {0} does not exist in working store", verifyWorkingProjectExistsMessage.ProjectUID);
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140206u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140207u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] VerifyWorkingProjectExistsMessage failed on project {0}", verifyWorkingProjectExistsMessage.ProjectUID);
		}
		return flag;
	}

	private bool ProcessDeleteArchivedProjectMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		try
		{
			_ = msg.MessageBody;
			int retVal = 0;
			ULS.SendTraceTag(8194250u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Using ProjectCleaner to delete archived project '{0}' with version '{1}'", _qlsArchive.ProjectUID, _qlsArchive.ArchiveUID);
			ProjectCleaner instance = ProjectCleaner.GetInstance(_context, DataStoreEnum.VersionsStore, _qlsArchive.ArchiveUID);
			instance.ExecuteRequest(delegate
			{
				retVal = -1;
			});
			mContext.StageName = string.Empty;
			flag = retVal == 0;
			_context.Error.SendTraceTag(947140214u, ULSCat.msoulscat_PS_ProjectOperations, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "DeleteArchivedProjectMessage: Project: " + _qlsArchive.ProjectUID.ToString(string.Empty, CultureInfo.InvariantCulture) + " Stage " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140215u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140216u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: DeleteArchivedProjectMessage: Project: {0} Stage {1}", _qlsArchive.ProjectUID, mContext.StageName);
		}
		return flag;
	}

	private bool ProcessProjectArchiveParamsMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		ProjectArchiveParamsMessage projectArchiveParamsMessage = null;
		try
		{
			_context.Error.SendTraceTag(947140217u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectArchiveParamsMessage");
			projectArchiveParamsMessage = msg.MessageBody as ProjectArchiveParamsMessage;
			_qlsArchive.ProjectUID = projectArchiveParamsMessage.ProjectUID;
			_qlsArchive.ArchiveUID = projectArchiveParamsMessage.ArchiveUID;
			_qlsArchive.RetentionPolicy = projectArchiveParamsMessage.RetentionPolicy;
			mContext.SetQueueLocalStorage(_qlsArchive.QLSBlob);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140218u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140400u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ProjectArchiveParamsMessage failed on project {0}", projectArchiveParamsMessage.ProjectUID);
		}
		return result;
	}

	public bool ProcessCheckIsValidVersionUIDMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		try
		{
			_context.Error.SendTraceTag(947140401u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "CheckIsValidVersionUIDMessage");
			_context.Dal.Versions.Project.GetProjectUIDForVersionUID(out var projectUid, _qlsArchive.ArchiveUID);
			flag = projectUid == Guid.Empty || projectUid == _qlsArchive.ProjectUID;
			if (!flag)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				_context.Error.SendTraceTag(947140402u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0} is not a valid UID for Project {1}", _qlsArchive.ArchiveUID, _qlsArchive.ProjectUID);
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140403u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140404u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] CheckIsValidVersionUIDMessage failed on project {0}", _qlsArchive.ProjectUID);
		}
		return flag;
	}
}
