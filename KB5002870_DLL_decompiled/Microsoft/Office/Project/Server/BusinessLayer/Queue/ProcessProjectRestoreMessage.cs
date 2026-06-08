using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectRestore, QueueConstants.QueueID.ProjectQ)]
internal class ProcessProjectRestoreMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	private QLSRestore _qlsRestore;

	public ProcessProjectRestoreMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		try
		{
			QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
			if (messageType == QueueConstants.QueueMsgType.ProjectRestore)
			{
				if (msg.MessageBody is RestoreProjectMessage)
				{
					flag = ProcessRestoreProjectMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is RestoreProjectParamsMessage)
				{
					flag = ProcessRestoreProjectParamsMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is GetRevCountersForProjUIDMessage)
				{
					flag = ProcessGetRevCountersForProjUIDMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ValidateVersionMessage || msg.MessageBody is ValidateProjectRestoreMessage)
				{
					flag = ProcessValidateProjectRestoreMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is DeleteWorkingProjectMessage)
				{
					flag = ProcessDeleteWorkingProjectMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is DeleteProjectWorkflowMessage)
				{
					flag = ProcessDeleteProjectWorkflowMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947140965u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid ProjectRestore Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929527862u, ULSCat.msoulscat_PS_ProjectOperations, "", PSErrorID.RestoreProjectFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
			}
			else
			{
				_context.Error.SendTraceTag(947140966u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140967u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_qlsRestore = new QLSRestore(mContext.GetQueueLocalStorage());
		QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
		_ = 26;
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		if (complete)
		{
			mContext.SetQueueLocalStorage(null);
		}
		QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
		if (messageType == QueueConstants.QueueMsgType.ProjectRestore)
		{
			_context.Dal.Queue.CleanupBookkeeping(messageGroup.GroupId);
		}
	}

	private bool ProcessRestoreProjectMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		RestoreProjectMessage restoreProjectMessage = null;
		try
		{
			restoreProjectMessage = msg.MessageBody as RestoreProjectMessage;
			int retVal = 0;
			ULS.SendTraceTag(8194254u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Using ProjectRestorer to restore project '{0}' with version '{1}'", _qlsRestore.ProjectUID, _qlsRestore.VersionUID);
			ProjectRestorer instance = ProjectRestorer.GetInstance(_context, _qlsRestore.ProjectUID, _qlsRestore.VersionUID, _qlsRestore.RevNextSeed, _qlsRestore.RevRank);
			instance.ExecuteRequest(delegate
			{
				retVal = -1;
			});
			mContext.StageName = string.Empty;
			flag = retVal == 0;
			_context.Error.SendTraceTag(947140968u, ULSCat.msoulscat_PS_ProjectOperations, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0} RestoreProjectMessage: Project: {1} Version: {2} Stage {3} : {4}", flag ? "" : "Failed: ", _qlsRestore.ProjectUID, _qlsRestore.VersionUID, restoreProjectMessage.Stage.ToString(), mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140969u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140970u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: RestoreProjectMessage: Project: {0} Version: {1} Stage {2} : {3}", _qlsRestore.ProjectUID, _qlsRestore.VersionUID, restoreProjectMessage.Stage.ToString(), mContext.StageName);
		}
		return flag;
	}

	private bool ProcessRestoreProjectParamsMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		RestoreProjectParamsMessage restoreProjectParamsMessage = null;
		try
		{
			_context.Error.SendTraceTag(947140971u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "RestoreProjectParamsMessage");
			restoreProjectParamsMessage = msg.MessageBody as RestoreProjectParamsMessage;
			_qlsRestore.ProjectUID = restoreProjectParamsMessage.ProjectUID;
			_qlsRestore.VersionUID = restoreProjectParamsMessage.VersionUID;
			mContext.SetQueueLocalStorage(_qlsRestore.QLSBlob);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140972u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140973u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] RestoreProjectParamsMessage failed on project {0}", restoreProjectParamsMessage.ProjectUID);
		}
		return result;
	}

	private bool ProcessGetRevCountersForProjUIDMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947140974u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "GetRevCountersForProjUIDMessage");
			_context.Dal.Working.Project.GetRevCountersForProjectRestore(_qlsRestore.ProjectUID, out var revNextSeed, out var revRank);
			_qlsRestore.RevNextSeed = revNextSeed;
			_qlsRestore.RevRank = revRank;
			mContext.SetQueueLocalStorage(_qlsRestore.QLSBlob);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140975u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140976u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] GetRevCountersForProjUIDMessage failed on project {0}", _qlsRestore.ProjectUID);
		}
		return result;
	}

	private bool ProcessValidateProjectRestoreMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		try
		{
			_context.Error.SendTraceTag(947140977u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ValidateProjectRestoreMessage");
			flag = _context.Dal.Versions.Project.ValidateVersion(_qlsRestore.ProjectUID, _qlsRestore.VersionUID);
			if (flag)
			{
				string text = _context.Dal.Versions.Project.ReadProjectVersionName(_qlsRestore.ProjectUID, _qlsRestore.VersionUID);
				if (!string.IsNullOrEmpty(text) && _context.Dal.Working.Project.CheckProjectNameExists(text, _qlsRestore.ProjectUID))
				{
					flag = false;
					_context.Error.SendTraceTag(842496111u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "Project name already exists: {0}", text);
					_context.Error.AddGeneralErrorTag(842496113u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectNameAlreadyExists.ToString(), PSErrorID.ProjectNameAlreadyExists, text);
				}
			}
			else
			{
				_context.Error.SendTraceTag(842496114u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "Project version does not exist: projectUID {0} versionUID {1}", _qlsRestore.ProjectUID, _qlsRestore.VersionUID);
				_context.Error.AddGeneralErrorTag(842496116u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.ProjectVersionMissing.ToString(), PSErrorID.ProjectVersionMissing);
			}
			if (!flag)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140978u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140979u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ValidateProjectRestoreMessage failed on project {0}", _qlsRestore.ProjectUID);
		}
		return flag;
	}

	private bool ProcessDeleteWorkingProjectMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		try
		{
			_ = msg.MessageBody;
			int retVal = 0;
			ULS.SendTraceTag(8194255u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Using ProjectCleaner to delete draft project '{0}'", _qlsRestore.ProjectUID);
			ProjectCleaner instance = ProjectCleaner.GetInstance(_context, DataStoreEnum.WorkingStore, _qlsRestore.ProjectUID, republishing: false, restoring: true);
			instance.ExecuteRequest(delegate
			{
				retVal = -1;
			});
			mContext.StageName = string.Empty;
			flag = retVal == 0;
			_context.Error.SendTraceTag(947140980u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}DeleteWorkingProjectMessage: Project: {1} Stage {2}", flag ? "" : "Failed: ", _qlsRestore.ProjectUID, mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140981u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140982u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: DeleteWorkingProjectMessage: Project: {0} Stage {1}", _qlsRestore.ProjectUID, mContext.StageName);
		}
		return flag;
	}

	private bool ProcessDeleteProjectWorkflowMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		DeleteProjectWorkflowMessage deleteProjectWorkflowMessage = null;
		try
		{
			_context.Error.SendTraceTag(942761075u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "DeleteProjectWorkflowMessage");
			deleteProjectWorkflowMessage = msg.MessageBody as DeleteProjectWorkflowMessage;
			Workflow workflow = new Workflow(_context);
			using (new Workflow.ServiceScope(workflow, deleteProjectWorkflowMessage.OAuthToken))
			{
				workflow.ResetProjectWorkflowInstance(deleteProjectWorkflowMessage.ProjectUid, deleteInstance: false);
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(942761076u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(942761077u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] DeleteProjectWorkflowMessage failed on project {0}", deleteProjectWorkflowMessage.ProjectUid);
		}
		return result;
	}
}
