using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectCheckIn, QueueConstants.QueueID.ProjectQ)]
internal class ProcessProjectCheckinMessage : ProcessMessageBase
{
	private const int WriteLockSleepBeforeRetry = 2;

	private QLSProjectCheckin _qlsProjectCheckin;

	private IPlatformContext _context;

	public ProcessProjectCheckinMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		try
		{
			_context.Error.ClearAllErrors();
			mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
			if (msg.MessageBody == null)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(947140405u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Null Project Checkin Message Body");
				}
				_context.Error.AddGeneralErrorTag(930112366u, ULSCat.msoulscat_PS_ProjectOperations, "Null Project Checkin Message Body", PSErrorID.ProjectCheckinFailure, jobTicket.JobInfoUID, jobTicket.JobUID, msg.MessageId, "Null Project Checkin Message Body");
				return;
			}
			if (QueueConstants.QueueMsgType.ProjectCheckIn != messageGroup.MessageType)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(947140406u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid Project Checkin Message Group Type " + messageGroup.MessageType);
				}
				_context.Error.AddGeneralErrorTag(930112368u, ULSCat.msoulscat_PS_ProjectOperations, "Invalid Project Checkin Message Group Type " + messageGroup.MessageType, PSErrorID.ProjectCheckinFailure, jobTicket.JobInfoUID, jobTicket.JobUID, msg.MessageId, "Invalid Project Checkin Message Group Type " + messageGroup.MessageType);
				return;
			}
			if (msg.MessageBody is ProjectCheckinParamsMessage)
			{
				flag = ProcessProjectCheckinParamsMessage(msg, messageGroup, jobTicket, mContext);
			}
			else if (msg.MessageBody is FailIfNotCheckedOutMessage)
			{
				flag = ProcessFailIfNotCheckedOutMessage(msg, messageGroup, jobTicket, mContext);
			}
			else if (msg.MessageBody is ProjectCheckinAcquireProjectWriteLockMessage)
			{
				flag = ProcessProjectCheckinAcquireProjectWriteLockMessage(msg, messageGroup, jobTicket, mContext);
			}
			else if (msg.MessageBody is ProjectCheckinReleaseProjectWriteLockMessage)
			{
				flag = ProcessProjectCheckinReleaseProjectWriteLockMessage(msg, messageGroup, jobTicket, mContext);
			}
			else if (msg.MessageBody is ProjectCheckinApplyStatusUpdatesMessage)
			{
				flag = ProcessProjectCheckinApplyStatusUpdatesMessage(msg, messageGroup, jobTicket, mContext);
			}
			else if (msg.MessageBody is ProjectCheckinCleanupDeletedCustomFieldValuessAndLookupTableValuesMessage)
			{
				_context.Error.SendTraceTag(862940216u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "[QUEUE] Handling obsolete message ProjectCheckinCleanupDeletedCustomFieldValuessAndLookupTableValuesMessage");
				flag = ProcessProjectCheckinCleanupProjectDataMessage(msg, messageGroup, jobTicket, mContext);
			}
			else if (msg.MessageBody is ProjectCheckinCleanupProjectDataMessage)
			{
				flag = ProcessProjectCheckinCleanupProjectDataMessage(msg, messageGroup, jobTicket, mContext);
			}
			else if (msg.MessageBody is ProjectCheckinMessage)
			{
				flag = HandleProjectCheckinMessage(msg, messageGroup, jobTicket, mContext);
			}
			else if (msg.MessageBody is ProjectCheckinFireCheckinPostEventMessage)
			{
				flag = ProcessProjectCheckinFireCheckinPostEventMessage(msg, messageGroup, jobTicket, mContext);
			}
			else
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(947140407u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid Project Checkin Message Body Type " + msg.MessageBody.ToString());
				}
				_context.Error.AddGeneralErrorTag(930112370u, ULSCat.msoulscat_PS_ProjectOperations, "Invalid Project Checkin Message Body Type " + msg.MessageBody.ToString(), PSErrorID.ProjectCheckinFailure, jobTicket.JobInfoUID, jobTicket.JobUID, msg.MessageId, "Invalid Project Checkin Message Body Type " + msg.MessageBody.ToString());
				flag = false;
			}
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947140408u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, ex.GetStringForULS());
			}
			_context.Error.AddGeneralErrorTag(930112372u, ULSCat.msoulscat_PS_ProjectOperations, ex.Message, PSErrorID.ProjectCheckinFailure, jobTicket.JobInfoUID, jobTicket.JobUID, msg.MessageId, ex);
			return;
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_qlsProjectCheckin = new QLSProjectCheckin(mContext.GetQueueLocalStorage());
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		if (_qlsProjectCheckin.WriteLockAcquired)
		{
			Project project = new Project(_context);
			project.ReleaseWriteLock(_qlsProjectCheckin.ProjectGuid, _qlsProjectCheckin.UserGuid, _qlsProjectCheckin.SessionGuid, DataStoreEnum.WorkingStore, _qlsProjectCheckin.Force);
			_qlsProjectCheckin.WriteLockAcquired = false;
			mContext.SetQueueLocalStorage(_qlsProjectCheckin.QLSBlob);
		}
		if (complete)
		{
			mContext.SetQueueLocalStorage(null);
		}
	}

	private bool ProcessProjectCheckinParamsMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		ProjectCheckinParamsMessage projectCheckinParamsMessage = null;
		try
		{
			_context.Error.SendTraceTag(947140409u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectCheckinParamsMessage");
			projectCheckinParamsMessage = msg.MessageBody as ProjectCheckinParamsMessage;
			_qlsProjectCheckin.ProjectGuid = projectCheckinParamsMessage.ProjectGuid;
			_qlsProjectCheckin.UserGuid = projectCheckinParamsMessage.UserGuid;
			_qlsProjectCheckin.SessionGuid = projectCheckinParamsMessage.SessionGuid;
			_qlsProjectCheckin.Force = projectCheckinParamsMessage.Force;
			_qlsProjectCheckin.OAuthToken = projectCheckinParamsMessage.OAuthToken;
			_qlsProjectCheckin.WriteLockAcquired = false;
			mContext.SetQueueLocalStorage(_qlsProjectCheckin.QLSBlob);
			return true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140449u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140450u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] ProjectCheckinParamsMessage failed on project {0}", projectCheckinParamsMessage.ProjectGuid);
			throw;
		}
	}

	private bool ProcessFailIfNotCheckedOutMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		FailIfNotCheckedOutMessage failIfNotCheckedOutMessage = null;
		try
		{
			_context.Error.SendTraceTag(947140451u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "FailIfNotCheckedOutMessage");
			failIfNotCheckedOutMessage = msg.MessageBody as FailIfNotCheckedOutMessage;
			MessageUtils messageUtils = new MessageUtils(_context);
			return messageUtils.FailIfNotCheckedOut(msg, messageGroup, jobTicket, mContext, failIfNotCheckedOutMessage.ProjectUID, failIfNotCheckedOutMessage.ResourceUID, failIfNotCheckedOutMessage.SessionUID, failIfNotCheckedOutMessage.IgnoreUser, failIfNotCheckedOutMessage.IgnoreSession);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140452u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140453u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] FailIfNotCheckedOutMessage failed on project {0}", _qlsProjectCheckin.ProjectGuid);
			throw;
		}
	}

	private bool ProcessProjectCheckinAcquireProjectWriteLockMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		try
		{
			_context.Error.SendTraceTag(947140454u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectCheckinAcquireProjectWriteLockMessage");
			Project project = new Project(_context);
			if (_qlsProjectCheckin.Force)
			{
				project.EnsureProjectIsNotLoadedInPcs(_qlsProjectCheckin.ProjectGuid);
			}
			project.AcquireWriteLock(_qlsProjectCheckin.ProjectGuid, _qlsProjectCheckin.UserGuid, _qlsProjectCheckin.SessionGuid, getPendingLock: true, DataStoreEnum.WorkingStore, _qlsProjectCheckin.Force);
			if (_context.Error.HasErrors && _context.Error.HasGeneralError(PSErrorID.ProjectHasReadLock.ToString()))
			{
				mContext.WakeupTime = new TimeSpan(0, 0, 2);
			}
			if (!_context.Error.HasErrors)
			{
				_qlsProjectCheckin.WriteLockAcquired = true;
				mContext.SetQueueLocalStorage(_qlsProjectCheckin.QLSBlob);
			}
			flag = !_context.Error.HasErrors;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140455u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140456u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] ProjectCheckinAcquireProjectWriteLockMessage failed on project {0}", _qlsProjectCheckin.ProjectGuid);
			throw;
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
		return flag;
	}

	private bool ProcessProjectCheckinReleaseProjectWriteLockMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		try
		{
			_context.Error.SendTraceTag(947140457u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectCheckinReleaseProjectWriteLockMessage");
			Project project = new Project(_context);
			project.ReleaseWriteLock(_qlsProjectCheckin.ProjectGuid, _qlsProjectCheckin.UserGuid, _qlsProjectCheckin.SessionGuid, DataStoreEnum.WorkingStore, _qlsProjectCheckin.Force);
			if (!_context.Error.HasErrors)
			{
				_qlsProjectCheckin.WriteLockAcquired = false;
				mContext.SetQueueLocalStorage(_qlsProjectCheckin.QLSBlob);
			}
			return !_context.Error.HasErrors;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140458u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140459u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] ProjectCheckinReleaseProjectWriteLockMessage failed on project {0}", _qlsProjectCheckin.ProjectGuid);
			throw;
		}
	}

	private bool ProcessProjectCheckinApplyStatusUpdatesMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		try
		{
			_context.Error.SendTraceTag(947140460u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectCheckinApplyStatusUpdatesMessage");
			using StatusApprovalMessageHandler statusApprovalMessageHandler = new StatusApprovalMessageHandler(_context);
			statusApprovalMessageHandler.ApplyInProcessStatusApprovalsForProject(_qlsProjectCheckin.ProjectGuid);
			return true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140461u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140462u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] ProjectCheckinApplyStatusUpdatesMessage failed on project {0}", _qlsProjectCheckin.ProjectGuid);
			throw;
		}
	}

	private bool HandleProjectCheckinMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		try
		{
			_context.Error.SendTraceTag(947140463u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectCheckinMessage");
			ProjectMain.CheckinProject(_context, _qlsProjectCheckin.UserGuid, _qlsProjectCheckin.ProjectGuid, _qlsProjectCheckin.SessionGuid, _qlsProjectCheckin.Force, DataStoreEnum.WorkingStore);
			if (_context.Error.HasGeneralError(PSErrorID.CICONotCheckedOut.ToString()) && 1 == _context.Error.Count)
			{
				mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
			}
			flag = !_context.Error.HasErrors;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140464u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140465u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] ProjectCheckinMessage failed on project {0}", _qlsProjectCheckin.ProjectGuid);
			throw;
		}
		if (flag)
		{
			try
			{
				ProjectCheckInNotifyWorkflow(_qlsProjectCheckin.ProjectGuid, jobTicket.JobUID, Workflow.SaveServiceCredentials());
			}
			catch (Exception ex2)
			{
				_context.Error.SendTraceTag(7612553u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[QUEUE] ProjectCheckinNotifyWorkflowMessage failed on project {0}, Exception: {1}", _qlsProjectCheckin.ProjectGuid, ex2.ToString());
			}
		}
		return flag;
	}

	private void ProjectCheckInNotifyWorkflow(Guid projectUid, Guid jobId, byte[] oAuthToken)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		_context.Error.SendTraceTag(7612554u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessProjectCheckinNotifyWorkflowMessage");
		Workflow workflow = new Workflow(_context);
		using (new Workflow.ServiceScope(workflow, oAuthToken))
		{
			if (!workflow.CanRaiseEvent(projectUid, "OnProjectCheckIn", projectUid, out var isWorkflow, out var instanceUid))
			{
				return;
			}
			if (isWorkflow)
			{
				if (workflow.TryGetWorkflowServicesMessagingProvider(out var spwfMessagingProvider))
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("JobId", jobId.ToString());
					spwfMessagingProvider.PublishEvent(projectUid, "OnProjectCheckin", (IDictionary<string, object>)dictionary);
				}
				return;
			}
			SPSite val = new SPSite(_context.Site.ID, _context.UrlZone);
			try
			{
				SPWeb val2 = val.OpenWeb(_context.PWAWebId);
				try
				{
					if (val2 != null)
					{
						SPWorkflowExternalDataExchangeService.RaiseEvent(val2, ((SPMember)val2.CurrentUser).ID, instanceUid, typeof(IPSWorkflowServiceEvents), "OnProjectCheckIn", new object[1] { projectUid }, (SPWorkflowRunOptions)3);
					}
					else
					{
						_context.Error.SendTraceTag(7612555u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[QUEUE] ProjectCheckinNotifyWorkflowMessage could not open PWA web to Raise OnProjectCheckin event.");
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private bool ProcessProjectCheckinFireCheckinPostEventMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947140466u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectCheckinFireCheckinPostEventMessage");
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			if (serverEventManager == null)
			{
				_context.Error.SendTraceTag(947140467u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "ServerEventManager not found");
			}
			else
			{
				ProjectPostEventArgs e = new ProjectPostEventArgs();
				e.ProjectName = _context.Dal.Working.Project.GetProjectName(_qlsProjectCheckin.ProjectGuid);
				e.ProjectGuid = _qlsProjectCheckin.ProjectGuid;
				serverEventManager.Project.FireCheckIn(_context, e);
				result = true;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140468u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140469u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] ProjectCheckinFireCheckinPostEventMessage failed on project {0}", _qlsProjectCheckin.ProjectGuid);
			throw;
		}
		return result;
	}

	private bool ProcessProjectCheckinCleanupProjectDataMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		try
		{
			_context.Error.SendTraceTag(947140470u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessProjectCheckinCleanupProjectDataMessage");
			ProjectDal project = _context.Dal.Working.Project;
			int revRank = 0;
			int revCount = 0;
			int revRank2 = 0;
			int revSeed = 0;
			bool flag2 = false;
			bool valuesDeleted = false;
			project.GetLatestRevisionCounter(_qlsProjectCheckin.ProjectGuid, out revSeed, out revRank2);
			project.AcquireNextRevisionCounter(_qlsProjectCheckin.ProjectGuid, out revRank, out revCount);
			DateTime utcNow = DateTime.UtcNow;
			project.DeleteCustomFieldValuesForDeletedTaskCustomFields(_qlsProjectCheckin.ProjectGuid, revCount, utcNow, out valuesDeleted);
			flag2 = flag2 || valuesDeleted;
			project.DeleteCustomFieldValuesForDeletedResourceCustomFields(_qlsProjectCheckin.ProjectGuid, revCount, utcNow, out valuesDeleted);
			flag2 = flag2 || valuesDeleted;
			project.DeleteCustomFieldValuesForDeletedAssignmentCustomFields(_qlsProjectCheckin.ProjectGuid, revCount, utcNow, out valuesDeleted);
			flag2 = flag2 || valuesDeleted;
			project.DeleteCustomFieldValuesForDeletedProjectCustomFields(_qlsProjectCheckin.ProjectGuid, revCount, utcNow, out valuesDeleted);
			flag2 = flag2 || valuesDeleted;
			project.CleanupTaskLookupTableCustomFieldValues(_qlsProjectCheckin.ProjectGuid, revCount, utcNow, out valuesDeleted);
			flag2 = flag2 || valuesDeleted;
			project.CleanupResourceLookupTableCustomFieldValues(_qlsProjectCheckin.ProjectGuid, revCount, utcNow, out valuesDeleted);
			flag2 = flag2 || valuesDeleted;
			project.CleanupAssignmentLookupTableCustomFieldValues(_qlsProjectCheckin.ProjectGuid, revCount, utcNow, out valuesDeleted);
			flag2 = flag2 || valuesDeleted;
			project.CleanupProjectLookupTableCustomFieldValues(_qlsProjectCheckin.ProjectGuid, revCount, utcNow, out valuesDeleted);
			flag2 = flag2 || valuesDeleted;
			project.DeleteOrphanedAssignments(_qlsProjectCheckin.ProjectGuid, revCount, utcNow, out valuesDeleted);
			if (flag2 || valuesDeleted)
			{
				project.SetCurrentProjectRevisionCounter(_qlsProjectCheckin.ProjectGuid, revCount, revRank);
				project.SetProjectEditedFlag(_qlsProjectCheckin.ProjectGuid);
			}
			else if (revCount == revSeed + 1)
			{
				project.SetNextRevisionCounterSeed(_qlsProjectCheckin.ProjectGuid, revSeed + 1);
			}
			return !_context.Error.HasErrors;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140471u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140472u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] ProcessProjectCheckinCleanupProjectDataMessage failed on project {0}", _qlsProjectCheckin.ProjectGuid);
			throw;
		}
	}
}
