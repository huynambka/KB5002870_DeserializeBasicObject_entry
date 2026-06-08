using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using Cil;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.GlobalEnums;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ManagedModeTaskSynchronization, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectPublish, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectPublishSummary, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.PublishNotifications, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ResourcePlanPublish, QueueConstants.QueueID.ProjectQ)]
internal class ProcessPublishMessage : ProcessMessageBase
{
	private const int MaxLockWait = 100;

	private const int LockWaitSleepTime = 5;

	private IPlatformContext _context;

	private QLSPublish _qlsPublish;

	public ProcessPublishMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		bool exceptionThrown = false;
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			switch (messageGroup.MessageType)
			{
			case QueueConstants.QueueMsgType.ProjectPublish:
				if (msg.MessageBody is PublishProjectMessage)
				{
					flag = ProcessPublishProjectMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is FullPublishDeleteMessage)
				{
					if (_qlsPublish.FullPublish)
					{
						flag = ProcessFullPublishDeleteMessage(msg, messageGroup, jobTicket, mContext);
					}
					else
					{
						mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
						flag = true;
					}
				}
				else if (msg.MessageBody is SetLastPublishedMessage)
				{
					flag = ProcessSetLastPublishedMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is UpdateSRAMessage)
				{
					flag = ProcessUpdateSRAMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is VerifyWorkingProjectExistsMessage)
				{
					flag = ProcessVerifyWorkingProjectExistsMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is VerifyPublishedProjectExistsMessage)
				{
					flag = ProcessVerifyPublishedProjectExistsMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is CheckValidWssUrlMessage)
				{
					flag = ProcessCheckValidWssUrlMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ConflictResolutionMessage)
				{
					flag = ProcessConflictResolutionMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is BuildTaskHierarchyMessage)
				{
					flag = ProcessBuildTaskHierarchyMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is SpawnRDSMessage)
				{
					flag = ProcessSpawnRDSMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is SpawnCreateWssSiteMessage)
				{
					flag = ProcessSpawnCreateWssSiteMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is SpawnUpdateTaskListMessage)
				{
					flag = ProcessSpawnUpdateTaskListMessage(msg, mContext);
				}
				else if (msg.MessageBody is ExchangeSyncPublishingMessage)
				{
					flag = ProcessExchangeSyncPublishingMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is GetProjectTypeMessage)
				{
					flag = ProcessGetProjectTypeMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is SetAssignmentsSavedConflictFlagMessage)
				{
					if (_qlsPublish.FullPublish)
					{
						flag = ProcessSetAssignmentsSavedConflictFlagMessage(msg, messageGroup, jobTicket, mContext);
					}
					else
					{
						mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
						flag = true;
					}
				}
				else if (msg.MessageBody is SetPublishStatusMessage)
				{
					flag = ProcessSetPublishStatusMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ProjectPublishParamsMessage)
				{
					flag = ProcessProjectPublishParamsMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is UpdatePublishStaleFlagMessage)
				{
					flag = ProcessUpdatePublishStaleFlagMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is GetPublishRevCounterProjectPublishMessage)
				{
					flag = ProcessGetPublishRevCounterProjectPublishMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is AcquireWriteLockMessage)
				{
					if (_qlsPublish.ExistsInPublishedStore && _qlsPublish.InitialPublishStatus == 0)
					{
						flag = ProcessAcquireWriteLockMessage(msg, messageGroup, jobTicket, mContext);
					}
					else
					{
						mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
						flag = true;
					}
				}
				else if (msg.MessageBody is ReleaseWriteLockMessage)
				{
					if (_qlsPublish.GotWriteLock)
					{
						flag = ProcessReleaseWriteLockMessage(msg, messageGroup, jobTicket, mContext);
					}
					else
					{
						mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
						flag = true;
					}
				}
				else if (msg.MessageBody is CheckWssSiteExistsMessage)
				{
					flag = ProcessCheckWssSiteExistsMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is UpdateWSSCountersMessage)
				{
					if (_qlsPublish.WssSiteExists)
					{
						flag = ProcessUpdateWSSCountersMessage(msg, messageGroup, jobTicket, mContext);
					}
					else
					{
						mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
						flag = true;
					}
				}
				else if (msg.MessageBody is ProjectPrePublishEventMessage)
				{
					flag = ProcessProjectPrePublishEventMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ProjectPostPublishEventMessage)
				{
					flag = ProcessProjectPostPublishEventMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is CheckProjectCurrencyPolicyMessage)
				{
					flag = ProcessCheckProjectCurrencyPolicyMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is MiscellaneousPublishMessage)
				{
					flag = ProcessMiscellaneousPublishMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is SubwebFixupMessage)
				{
					flag = ProcessSubwebFixupMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is FixupOlpDataMessage)
				{
					if (_qlsPublish.WssSiteExists)
					{
						flag = ProcessFixupOlpDataMessage(msg, messageGroup, jobTicket, mContext);
					}
					else
					{
						mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
						flag = true;
					}
				}
				else if (msg.MessageBody is FixupLinksFieldMessage)
				{
					if (_qlsPublish.WssSiteExists)
					{
						flag = ProcessFixupLinksFieldMessage(msg, messageGroup, jobTicket, mContext);
					}
					else
					{
						mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
						flag = true;
					}
				}
				else if (msg.MessageBody is AddIdeaListLinkMessage)
				{
					flag = ProcessAddIdeaListLinkMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947140983u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid Publish Message Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929527920u, ULSCat.msoulscat_PS_ProjectOperations, msg.ToString(), PSErrorID.ProjectPublishFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.PublishNotifications:
				if (msg.MessageBody is ProjectPublishSendNotificationMessage)
				{
					flag = ProcessProjectPublishSendNotificationMessage(msg, messageGroup, jobTicket, mContext);
					break;
				}
				mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
				_context.Error.SendTraceTag(947140984u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid PublishNotifications Message Type: " + msg.MessageBody.ToString());
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			case QueueConstants.QueueMsgType.ResourcePlanPublish:
				if (msg.MessageBody is ResourcePlanPublishMessage)
				{
					flag = ProcessResourcePlanPublishMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is UpdateSRAMessage)
				{
					flag = ProcessUpdateSRAMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is GetPublishRevCounterResourcePlanMessage)
				{
					flag = ProcessGetPublishRevCounterResourcePlanMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is SpawnRDSMessage)
				{
					flag = ProcessSpawnRDSMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ResourcePlanPrePublishEventMessage)
				{
					flag = ProcessResourcePlanPrePublishEventMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ResourcePlanPostPublishEventMessage)
				{
					flag = ProcessResourcePlanPostPublishEventMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(947140985u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid PublishNotifications Message Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if (!flag && (mContext.MessageRetryCount == mContext.MessageRetryLimitOverride || mContext.ReturnValue == QueueProcReturnType.AbortGroup))
				{
					_context.Error.AddGeneralErrorTag(929527923u, ULSCat.msoulscat_PS_ProjectOperations, "", PSErrorID.ResourcePlanPublishFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.ProjectPublishSummary:
				if (msg.MessageBody is PublishProjectSummaryMessage)
				{
					flag = ProcessPublishProjectSummaryMessage(msg, messageGroup, jobTicket, mContext);
					break;
				}
				_context.Error.SendTraceTag(946564978u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid Publish Summary Message Type: " + msg.MessageBody.GetType().ToString());
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			case QueueConstants.QueueMsgType.ManagedModeTaskSynchronization:
				if (msg.MessageBody is SynchronizeTaskListInManagedModeMessage)
				{
					flag = ProcessSynchronizeTaskListInManagedModeMessage(msg, messageGroup, jobTicket, mContext);
					break;
				}
				_context.Error.SendTraceTag(6559955u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid Managed Mode Task Synchronization Message Type: " + msg.MessageBody.GetType().ToString());
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			default:
				_context.Error.SendTraceTag(947140986u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
		}
		catch (Exception ex)
		{
			exceptionThrown = true;
			_context.Error.SendTraceTag(947151152u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", ex);
		}
		finally
		{
			QueueProcReturnType returnType = (mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue));
			if (messageGroup.MessageType == QueueConstants.QueueMsgType.ProjectPublish)
			{
				Guid ulsCorrelationUid = messageGroup.ContextInfo.UlsCorrelationUid;
				LogPublishMessageLatency(msg.MessageBody, messageGroup.MessageType.ToString(), stopwatch.ElapsedMilliseconds, exceptionThrown, returnType, ulsCorrelationUid);
			}
		}
	}

	private void LogPublishMessageLatency(object messageBody, string messageType, long latencyMs, bool exceptionThrown, QueueProcReturnType returnType, Guid correlationId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!KillSwitch.LogProjectPublishMessagesKillSwitch_IsActivated && messageBody != null)
		{
			QosErrorType errorType = (exceptionThrown ? ((QosErrorType)2) : ((returnType != QueueProcReturnType.Success) ? ((QosErrorType)1) : ((QosErrorType)0)));
			string operationIdSuffix = $"{messageType}_{messageBody.GetType().Name}";
			GenevaLogger.LogGenevaEvent(_context, SPFeatureId.Project_Queue, operationIdSuffix, (int)latencyMs, errorType, returnType.ToString(), correlationId);
		}
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		switch (messageGroup.MessageType)
		{
		case QueueConstants.QueueMsgType.ProjectPublish:
			_qlsPublish = new QLSPublish(mContext.GetQueueLocalStorage());
			break;
		case QueueConstants.QueueMsgType.ProjectPublishSummary:
			_qlsPublish = new QLSPublish(mContext.GetQueueLocalStorage());
			break;
		case QueueConstants.QueueMsgType.ResourcePlanPublish:
			_qlsPublish = new QLSPublish(mContext.GetQueueLocalStorage());
			if (messageGroup.DuplicatesExist)
			{
				_context.Error.SendTraceTag(947151153u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate ResourcePlanPublish message");
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
			}
			break;
		case QueueConstants.QueueMsgType.PublishNotifications:
			if (messageGroup.DuplicatesExist)
			{
				_context.Error.SendTraceTag(947151154u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate PublishNotification message");
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
			}
			break;
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		if (complete)
		{
			mContext.SetQueueLocalStorage(null);
		}
		QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
		if (messageType <= QueueConstants.QueueMsgType.PublishNotifications)
		{
			switch (messageType)
			{
			}
		}
		else if (messageType != QueueConstants.QueueMsgType.ResourcePlanPublish)
		{
			_ = 107;
		}
	}

	private bool ProcessPublishProjectMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		PublishProjectMessage publishProjectMessage = null;
		try
		{
			publishProjectMessage = msg.MessageBody as PublishProjectMessage;
			ULS.ShipAssertTag(2103065u, ULSCat.msoulscat_PS_ProjectOperations, _qlsPublish.ProjectUID != Guid.Empty, "ProcessPublishProjectMessage: cannot publish project with empty Guid ProjectUid");
			if (_qlsPublish.ProjectUID == Guid.Empty)
			{
				throw new ArgumentException($"PublishProject stage'{publishProjectMessage.Stage}' has empty projectUid");
			}
			int retVal = 0;
			ULS.SendTraceTag(8194256u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Using ProjectPublisher to publish project '{0}'", _qlsPublish.ProjectUID);
			bool instrumentBatchRequest = !KillSwitch.LogProjectPublishBatchRequestsKillSwitch_IsActivated;
			ProjectPublisher instance = ProjectPublisher.GetInstance(_context, _qlsPublish.ProjectUID, _qlsPublish.LastPubRev, _qlsPublish.LastPubSum);
			instance.ExecuteRequest(delegate
			{
				retVal = -1;
			}, instrumentBatchRequest);
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)215, (ProjectEntity)13);
			mContext.StageName = string.Empty;
			flag = retVal == 0;
			_context.Error.SendTraceTag(947151155u, ULSCat.msoulscat_PS_ProjectOperations, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}PublishProjectMessage: Project: {1} Stage {2} : {3}", flag ? "" : "Failed: ", _qlsPublish.ProjectUID, publishProjectMessage.Stage.ToString(), mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151156u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151157u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: PublishProjectMessage: Project: {0} Stage {1} : {2}", _qlsPublish.ProjectUID, publishProjectMessage.Stage.ToString(), mContext.StageName);
		}
		return flag;
	}

	private bool ProcessPublishProjectSummaryMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		PublishProjectSummaryMessage publishProjectSummaryMessage = msg.MessageBody as PublishProjectSummaryMessage;
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		string text = string.Empty;
		try
		{
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			_qlsPublish.ProjectUID = publishProjectSummaryMessage.ProjectUid;
			ISet<Guid> projUids = new Guid[1] { publishProjectSummaryMessage.ProjectUid }.ToSet();
			if (messageGroup.DuplicatesExist)
			{
				_context.Error.SendTraceTag(6619463u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate ProjectPublish message for project {0}", publishProjectSummaryMessage.ProjectUid);
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
				return false;
			}
			text = "Read Basic Project Information From Database";
			ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Read Basic Project Information");
			ProjectDalBase.CheckProjectsExist_BatchResult checkProjectsExist_BatchResult = _context.Dal.Working.Project.CheckProjectsExist(sqlBatchRequest, projUids);
			ProjectDalBase.CheckProjectsExist_BatchResult checkProjectsExist_BatchResult2 = _context.Dal.Operational.Project.CheckProjectsExist(sqlBatchRequest, projUids);
			ProjectDalBase.GetLatestRevisionCounter_BatchResult latestRevisionCounter = _context.Dal.Working.Project.GetLatestRevisionCounter(sqlBatchRequest, publishProjectSummaryMessage.ProjectUid);
			ProjectDalBase.GetLatestSummaryRevisionCounter_BatchResult latestSummaryRevisionCounter = _context.Dal.Operational.Project.GetLatestSummaryRevisionCounter(sqlBatchRequest, publishProjectSummaryMessage.ProjectUid);
			BatchResultForQuery<ProjectDataSet> projectInfo = _context.Dal.Working.Project.GetProjectInfo(sqlBatchRequest, publishProjectSummaryMessage.ProjectUid);
			AdminDalBase.GetProjectCurrency_BatchResult projectCurrency = _context.Dal.Working.Admin.GetProjectCurrency(sqlBatchRequest, publishProjectSummaryMessage.ProjectUid);
			sqlBatchRequest.ProcessRequests();
			text = "Verify Working Project Exists";
			if (!checkProjectsExist_BatchResult.ProjsExist)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				_context.Error.SendTraceTag(6619464u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Project {0} does not exist in working store", publishProjectSummaryMessage.ProjectUid);
				return false;
			}
			text = "Get Revision Counters";
			_ = latestRevisionCounter.RevSeed;
			int revRank = latestRevisionCounter.RevRank;
			int num = -1;
			int lastPubSum = -1;
			if (checkProjectsExist_BatchResult2.ProjsExist)
			{
				lastPubSum = latestSummaryRevisionCounter.SumSeed;
				num = latestSummaryRevisionCounter.RevRank;
			}
			_qlsPublish.LastPubSum = lastPubSum;
			_qlsPublish.FullPublish = _qlsPublish.FullPublish || revRank > num;
			_context.Error.SendTraceTag(6619465u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "LastPubSum = " + _qlsPublish.LastPubSum);
			text = "Get Project Type";
			int projectType = _context.Dal.Working.Project.GetProjectType(projectInfo.DataSet);
			if (!IsProjectTypeValidForPublishing((Microsoft.Office.Project.Server.Library.Project.ProjectType)projectType))
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				_context.Error.SendTraceTag(6619466u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] Project {0} is not a publishable project. PROJ_TYPE = {1}", publishProjectSummaryMessage.ProjectUid, projectType.ToString());
				return false;
			}
			text = "Get Server and Project Currency";
			if (_context.Dal.Operational.Admin.GetSingleCurrencyEnforced())
			{
				string serverCurrency = _context.Dal.Operational.Admin.GetServerCurrency();
				string serverCurrency2 = projectCurrency.ServerCurrency;
				if (serverCurrency != serverCurrency2)
				{
					_context.Error.SendTraceTag(6619467u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Currency Policy Conflict: Aborting publish of project {0}", publishProjectSummaryMessage.ProjectUid);
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
					_context.Error.AddGeneralErrorTag(6619468u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectCurrencyConflict);
					return false;
				}
			}
			text = "Fire Summary Publish Pre-Event";
			bool cancelPublish = false;
			string projectName = projectInfo.DataSet.Project[0].Field<string>("PROJ_NAME");
			ProjectPreSummaryPublishEvent(jobTicket, publishProjectSummaryMessage.ProjectUid, projectName, mContext, serverEventManager, out cancelPublish);
			if (cancelPublish)
			{
				_context.Error.SendTraceTag(6619469u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[Queue] Summary Publish canceled by pre-event handler on project {0}", publishProjectSummaryMessage.ProjectUid);
				return false;
			}
			text = "Acquire Write Lock";
			if (!AcquireWriteLockInternal(publishProjectSummaryMessage.ProjectUid, mContext, publishProjectSummaryMessage.ResourceUid, publishProjectSummaryMessage.SessionUid))
			{
				_context.Error.SendTraceTag(6619470u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Summary Publish failed to acquire write lock for project {0}", publishProjectSummaryMessage.ProjectUid);
				return false;
			}
			text = "Publish Project Summary";
			if (!PublishProjectSummaryInternal(publishProjectSummaryMessage.ProjectUid, _qlsPublish.LastPubSum))
			{
				_context.Error.SendTraceTag(6619471u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Summary Publish failed in main Publish method for project {0}", publishProjectSummaryMessage.ProjectUid);
				return false;
			}
			text = "Release Write Lock";
			if (!ReleaseLockInternal(publishProjectSummaryMessage.ProjectUid, publishProjectSummaryMessage.ResourceUid, publishProjectSummaryMessage.SessionUid))
			{
				_context.Error.SendTraceTag(6619472u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Summary Publish failed to release write lock for project {0}", publishProjectSummaryMessage.ProjectUid);
				return false;
			}
			text = "Fire Summary Publish Post-Event";
			ProjectPostSummaryPublish(publishProjectSummaryMessage.ProjectUid, projectName, jobTicket, serverEventManager);
			try
			{
				ProjectPublishSummaryNotifyWorkflow(_qlsPublish.ProjectUID, jobTicket.JobUID, Workflow.SaveServiceCredentials());
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(7612550u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[QUEUE] ProcessProjectPublishSummaryNotifyWorkflow failed on project {0}, Exception: {1}", _qlsPublish.ProjectUID, ex);
			}
			text = "Create Reporting (Project Publish) Job";
			QueueSystem.SendReportingProjectPublish(_context, publishProjectSummaryMessage.ProjectUid, jobTicket, ReportingProjectPublishType.ProjectPublish);
		}
		catch (Exception ex2)
		{
			_context.Error.SendTraceTag(6619473u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex2);
			_context.Error.SendTraceTag(6619474u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: PublishProjectSummary: Project: {0}, Stage {1}", publishProjectSummaryMessage.ProjectUid, text);
			return false;
		}
		return true;
	}

	private bool PublishProjectSummaryInternal(Guid projectUid, int lastPubSum)
	{
		bool flag = false;
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("Publish Project Summary and Set Publish Status");
		ProjectDalBase.PublishProjectSummary_BatchResult publishProjectSummary_BatchResult = _context.Dal.Operational.Project.PublishProjectSummary(sqlBatchRequest, projectUid, lastPubSum);
		_context.Dal.Operational.Project.SetPublishStatus(sqlBatchRequest, projectUid, 0);
		try
		{
			sqlBatchRequest.ProcessRequests();
			flag = publishProjectSummary_BatchResult.Value == 0;
			_context.Error.SendTraceTag(6619475u, ULSCat.msoulscat_PS_ProjectOperations, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}PublishProjectSummaryMessage: Project: {1} {2}", flag ? "" : "Failed: ", projectUid, publishProjectSummary_BatchResult.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(6619476u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(6619477u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: PublishProjectSummaryMessage: Project: {0} {2}", projectUid, publishProjectSummary_BatchResult.StageName);
		}
		return flag;
	}

	private bool ProcessFullPublishDeleteMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		FullPublishDeleteMessage fullPublishDeleteMessage = null;
		try
		{
			fullPublishDeleteMessage = msg.MessageBody as FullPublishDeleteMessage;
			int retVal = 0;
			ULS.SendTraceTag(8194257u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Using ProjectCleaner to delete archived project '{0}'", _qlsPublish.ProjectUID);
			ProjectCleaner instance = ProjectCleaner.GetInstance(_context, DataStoreEnum.PublishedStore, _qlsPublish.ProjectUID, republishing: true);
			instance.ExecuteRequest(delegate
			{
				retVal = -1;
			});
			mContext.StageName = string.Empty;
			flag = retVal == 0;
			_context.Error.SendTraceTag(947151158u, ULSCat.msoulscat_PS_ProjectOperations, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}FullPublishDeleteMessage: Project: {1} Stage {2} : {3}", flag ? "" : "Failed: ", _qlsPublish.ProjectUID, fullPublishDeleteMessage.Stage.ToString(), mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151159u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151160u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: FullPublishDeleteMessage: Project: {0} Stage {1} : {2}", _qlsPublish.ProjectUID, fullPublishDeleteMessage.Stage.ToString(), mContext.StageName);
		}
		return flag;
	}

	private bool ProcessSetLastPublishedMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947151161u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "SetLastPublishedMessage");
			int num = _context.Dal.Operational.Project.SetProjectPublishedDate(_qlsPublish.ProjectUID);
			if (num == 1)
			{
				num = _context.Dal.Working.Project.SetProjectPublishedDate(_qlsPublish.ProjectUID);
			}
			result = num == 1;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151201u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151202u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] SetLastPublishedMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private bool ProcessUpdateSRAMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		try
		{
			SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.PublishedStore);
			_qlsPublish.ProjectUID = ((UpdateSRAMessage)msg.MessageBody).ProjectUID;
			flag = svrDataEditSRA.ExecuteUpdateSRA(_qlsPublish.ProjectUID, fDelete: false);
			_context.Error.SendTraceTag(2371796u, ULSCat.msoulscat_PS_ProjectOperations, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0} UpdateSRAMessage: Project: {1}", flag ? "Success:" : "Failed: ", _qlsPublish.ProjectUID);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151204u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151205u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] UpdateSummaryResourceAssignments failed on project {0}", _qlsPublish.ProjectUID);
		}
		return flag;
	}

	private bool ProcessResourcePlanPublishMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		ResourcePlanPublishMessage resourcePlanPublishMessage = null;
		try
		{
			string stageName = string.Empty;
			resourcePlanPublishMessage = msg.MessageBody as ResourcePlanPublishMessage;
			int value = 0;
			int num = _context.Dal.Operational.ResourcePlan.PublishResourcePlan(_qlsPublish.ProjectUID, _qlsPublish.LastPubRev, resourcePlanPublishMessage.Stage, 0, ref value, out stageName);
			mContext.StageName = stageName;
			flag = num == 0;
			_context.Error.SendTraceTag(947151206u, ULSCat.msoulscat_PS_ProjectOperations, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}ResourcePlanPublishMessage: Project: {1} Stage {2} : {3}", flag ? "" : "Failed: ", _qlsPublish.ProjectUID, resourcePlanPublishMessage.Stage.ToString(), mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151207u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151208u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: ResourcePlanPublishMessage: Project: {0} Stage {1} : {2}", _qlsPublish.ProjectUID, resourcePlanPublishMessage.Stage.ToString(), mContext.StageName);
		}
		return flag;
	}

	private bool ProcessProjectPublishSendNotificationMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		ProjectPublishSendNotificationMessage projectPublishSendNotificationMessage = null;
		try
		{
			_context.Error.SendTraceTag(947151209u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectPublishSendNotificationMessage");
			projectPublishSendNotificationMessage = msg.MessageBody as ProjectPublishSendNotificationMessage;
			GenerateProjectPublishNotification(projectPublishSendNotificationMessage.ProjectUID);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151210u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151211u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ProjectPublishSendNotificationMessage failed on project {0}", projectPublishSendNotificationMessage.ProjectUID);
		}
		return result;
	}

	private void GenerateProjectPublishNotification(Guid projectUid)
	{
		Notifications notifications = new Notifications(_context);
		if (Notifications.TestMode == NotificationTestMode.TestQT || notifications.SmtpServerSet() || notifications.SendingEventHandlerExists())
		{
			DataSet projectNameFromProjectUid = _context.Dal.Working.Project.GetProjectNameFromProjectUid(projectUid);
			string projectName = (string)projectNameFromProjectUid.Tables[0].Rows[0]["PROJ_NAME"];
			CompositeNotificationBuilder compositeNotificationBuilder = new CompositeNotificationBuilder();
			RecordAddedAssignmentsInNotificationObject(compositeNotificationBuilder, projectUid, projectName);
			RecordUpdatedAssignmentsInNotificationObject(compositeNotificationBuilder, projectUid, projectName);
			RecordDeletedAssignmentsInNotificationObject(compositeNotificationBuilder, projectUid, projectName);
			notifications.SendNotifications(compositeNotificationBuilder, applySubscriptionMatching: true);
		}
	}

	private void RecordAddedAssignmentsInNotificationObject(CompositeNotificationBuilder compositeNotificationBuilder, Guid projectUid, string projectName)
	{
		NotificationPublishAssignmentsDataset addedAssignments = _context.Dal.Working.Project.GetAddedAssignments(projectUid);
		for (int i = 0; i < addedAssignments.NotificationPublishAssignments.Rows.Count; i++)
		{
			NotificationPublishAssignmentsDataset.NotificationPublishAssignmentsRow notificationPublishAssignmentsRow = addedAssignments.NotificationPublishAssignments[i];
			if (!notificationPublishAssignmentsRow.IsOwnerUIDNull())
			{
				if (notificationPublishAssignmentsRow.OwnerUID == notificationPublishAssignmentsRow.ResourceUID)
				{
					compositeNotificationBuilder.AddNotificationComponent(_context, new NewAssignmentNotificationData(_context, null, projectUid, projectName, notificationPublishAssignmentsRow.ResourceUID, notificationPublishAssignmentsRow.ResourceName, notificationPublishAssignmentsRow.TaskUID, notificationPublishAssignmentsRow.TaskName, notificationPublishAssignmentsRow.AssignmentUID, (double)notificationPublishAssignmentsRow.AssignmentWork / 60000.0, (double)notificationPublishAssignmentsRow.AssignmentRemainingWork / 60000.0, notificationPublishAssignmentsRow.AssignmentStartDate, notificationPublishAssignmentsRow.AssignmentFinishDate, notificationPublishAssignmentsRow.OwnerUID, notificationPublishAssignmentsRow.OwnerName, AssignmentResourceRelationship.ResourceIsAssigned));
				}
				else
				{
					compositeNotificationBuilder.AddNotificationComponent(_context, new NewAssignmentNotificationData(_context, null, projectUid, projectName, notificationPublishAssignmentsRow.ResourceUID, notificationPublishAssignmentsRow.ResourceName, notificationPublishAssignmentsRow.TaskUID, notificationPublishAssignmentsRow.TaskName, notificationPublishAssignmentsRow.AssignmentUID, (double)notificationPublishAssignmentsRow.AssignmentWork / 60000.0, (double)notificationPublishAssignmentsRow.AssignmentRemainingWork / 60000.0, notificationPublishAssignmentsRow.AssignmentStartDate, notificationPublishAssignmentsRow.AssignmentFinishDate, notificationPublishAssignmentsRow.OwnerUID, notificationPublishAssignmentsRow.OwnerName, AssignmentResourceRelationship.ResourceIsOwner));
				}
			}
		}
	}

	private void RecordUpdatedAssignmentsInNotificationObject(CompositeNotificationBuilder compositeNotificationBuilder, Guid projectUid, string projectName)
	{
		NotificationPublishAssignmentsDataset updatedAssignments = _context.Dal.Working.Project.GetUpdatedAssignments(projectUid);
		for (int i = 0; i < updatedAssignments.NotificationPublishAssignments.Rows.Count; i++)
		{
			NotificationPublishAssignmentsDataset.NotificationPublishAssignmentsRow notificationPublishAssignmentsRow = updatedAssignments.NotificationPublishAssignments[i];
			if (!notificationPublishAssignmentsRow.IsOwnerUIDNull())
			{
				if (notificationPublishAssignmentsRow.OwnerUID == notificationPublishAssignmentsRow.ResourceUID)
				{
					compositeNotificationBuilder.AddNotificationComponent(_context, new AssignmentModifiedNotificationData(_context, null, projectUid, projectName, notificationPublishAssignmentsRow.ResourceUID, notificationPublishAssignmentsRow.ResourceName, notificationPublishAssignmentsRow.TaskUID, notificationPublishAssignmentsRow.TaskName, notificationPublishAssignmentsRow.AssignmentUID, (double)notificationPublishAssignmentsRow.AssignmentWork / 60000.0, (double)notificationPublishAssignmentsRow.AssignmentRemainingWork / 60000.0, notificationPublishAssignmentsRow.AssignmentStartDate, notificationPublishAssignmentsRow.AssignmentFinishDate, notificationPublishAssignmentsRow.OwnerUID, notificationPublishAssignmentsRow.OwnerName, AssignmentResourceRelationship.ResourceIsAssigned));
				}
				else
				{
					compositeNotificationBuilder.AddNotificationComponent(_context, new AssignmentModifiedNotificationData(_context, null, projectUid, projectName, notificationPublishAssignmentsRow.ResourceUID, notificationPublishAssignmentsRow.ResourceName, notificationPublishAssignmentsRow.TaskUID, notificationPublishAssignmentsRow.TaskName, notificationPublishAssignmentsRow.AssignmentUID, (double)notificationPublishAssignmentsRow.AssignmentWork / 60000.0, (double)notificationPublishAssignmentsRow.AssignmentRemainingWork / 60000.0, notificationPublishAssignmentsRow.AssignmentStartDate, notificationPublishAssignmentsRow.AssignmentFinishDate, notificationPublishAssignmentsRow.OwnerUID, notificationPublishAssignmentsRow.OwnerName, AssignmentResourceRelationship.ResourceIsOwner));
				}
			}
		}
	}

	private void RecordDeletedAssignmentsInNotificationObject(CompositeNotificationBuilder compositeNotificationBuilder, Guid projectUid, string projectName)
	{
		NotificationPublishAssignmentsDataset deletedAssignments = _context.Dal.Working.Project.GetDeletedAssignments(projectUid);
		for (int i = 0; i < deletedAssignments.NotificationPublishAssignments.Rows.Count; i++)
		{
			NotificationPublishAssignmentsDataset.NotificationPublishAssignmentsRow notificationPublishAssignmentsRow = deletedAssignments.NotificationPublishAssignments[i];
			if (!notificationPublishAssignmentsRow.IsOwnerUIDNull())
			{
				if (notificationPublishAssignmentsRow.OwnerUID == notificationPublishAssignmentsRow.ResourceUID)
				{
					compositeNotificationBuilder.AddNotificationComponent(_context, new AssignmentDeletedNotificationData(_context, null, projectUid, projectName, notificationPublishAssignmentsRow.ResourceUID, notificationPublishAssignmentsRow.ResourceName, notificationPublishAssignmentsRow.TaskUID, notificationPublishAssignmentsRow.TaskName, notificationPublishAssignmentsRow.AssignmentUID, (double)notificationPublishAssignmentsRow.AssignmentWork / 60000.0, (double)notificationPublishAssignmentsRow.AssignmentRemainingWork / 60000.0, notificationPublishAssignmentsRow.AssignmentStartDate, notificationPublishAssignmentsRow.AssignmentFinishDate, notificationPublishAssignmentsRow.OwnerUID, notificationPublishAssignmentsRow.OwnerName, AssignmentResourceRelationship.ResourceIsAssigned));
				}
				else
				{
					compositeNotificationBuilder.AddNotificationComponent(_context, new AssignmentDeletedNotificationData(_context, null, projectUid, projectName, notificationPublishAssignmentsRow.ResourceUID, notificationPublishAssignmentsRow.ResourceName, notificationPublishAssignmentsRow.TaskUID, notificationPublishAssignmentsRow.TaskName, notificationPublishAssignmentsRow.AssignmentUID, (double)notificationPublishAssignmentsRow.AssignmentWork / 60000.0, (double)notificationPublishAssignmentsRow.AssignmentRemainingWork / 60000.0, notificationPublishAssignmentsRow.AssignmentStartDate, notificationPublishAssignmentsRow.AssignmentFinishDate, notificationPublishAssignmentsRow.OwnerUID, notificationPublishAssignmentsRow.OwnerName, AssignmentResourceRelationship.ResourceIsOwner));
				}
			}
		}
	}

	private bool ProcessVerifyWorkingProjectExistsMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		VerifyWorkingProjectExistsMessage verifyWorkingProjectExistsMessage = null;
		try
		{
			_context.Error.SendTraceTag(947151212u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "VerifyWorkingProjectExistsMessage");
			verifyWorkingProjectExistsMessage = msg.MessageBody as VerifyWorkingProjectExistsMessage;
			flag = _context.Dal.Working.Project.CheckProjectExists(verifyWorkingProjectExistsMessage.ProjectUID);
			if (!flag)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				_context.Error.SendTraceTag(947151213u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Project {0} does not exist in working store", verifyWorkingProjectExistsMessage.ProjectUID);
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151214u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151215u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] VerifyWorkingProjectExists failed on project {0}", verifyWorkingProjectExistsMessage.ProjectUID);
		}
		return flag;
	}

	private bool ProcessVerifyPublishedProjectExistsMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		VerifyPublishedProjectExistsMessage verifyPublishedProjectExistsMessage = null;
		try
		{
			_context.Error.SendTraceTag(947151216u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "VerifyPublishedProjectExistsMessage");
			verifyPublishedProjectExistsMessage = msg.MessageBody as VerifyPublishedProjectExistsMessage;
			_qlsPublish.ExistsInPublishedStore = _context.Dal.Operational.Project.CheckProjectExists(verifyPublishedProjectExistsMessage.ProjectUID);
			if (_qlsPublish.ExistsInPublishedStore)
			{
				_qlsPublish.InitialPublishStatus = _context.Dal.Operational.Project.GetPublishStatus(verifyPublishedProjectExistsMessage.ProjectUID);
				if (_qlsPublish.InitialPublishStatus != 0)
				{
					_qlsPublish.FullPublish = true;
				}
			}
			mContext.SetQueueLocalStorage(_qlsPublish.QLSBlob);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151217u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151218u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] VerifyWorkingProjectExists failed on project {0}", verifyPublishedProjectExistsMessage.ProjectUID);
		}
		return result;
	}

	private bool ProcessConflictResolutionMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947151219u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ConflictResolutionMessage");
			Statusing statusing = new Statusing(_context);
			statusing.RebuildStatusingInformation(_qlsPublish.ProjectUID, _qlsPublish.FullPublish);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151220u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151221u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ConflictResolutionMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private bool ProcessBuildTaskHierarchyMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(1681288313u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "BuildTaskHierarchyMessage");
			_context.Dal.Operational.Statusing.BuildTaskHierarchy(_qlsPublish.ProjectUID, Guid.Empty);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1681288314u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1681288496u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] BuildTaskHierarchyMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private bool ProcessSpawnRDSMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		SpawnRDSMessage spawnRDSMessage = null;
		try
		{
			_context.Error.SendTraceTag(947151222u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "SpawnRDSMessage");
			spawnRDSMessage = msg.MessageBody as SpawnRDSMessage;
			QueueSystem.SendReportingProjectPublish(_context, _qlsPublish.ProjectUID, spawnRDSMessage.MsgJobTicket, spawnRDSMessage.ProjectPublishType);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151223u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151224u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] SpawnRDSMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private bool ProcessSpawnSummaryRDSMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		SpawnRDSMessage spawnRDSMessage = null;
		try
		{
			_context.Error.SendTraceTag(946564982u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "SpawnSummaryRDSMessage");
			spawnRDSMessage = msg.MessageBody as SpawnRDSMessage;
			QueueSystem.SendReportingProjectSummaryPublish(_context, _qlsPublish.ProjectUID, spawnRDSMessage.MsgJobTicket, isFullSummaryPublish: false);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(946564983u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(946564984u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] SpawnSummaryRDSMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private bool ProcessSpawnCreateWssSiteMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		SpawnCreateWssSiteMessage spawnCreateWssSiteMessage = null;
		try
		{
			bool flag = true;
			if (!_qlsPublish.ExistsInPublishedStore)
			{
				DataSet parentsOfProject = _context.Dal.Working.Project.GetParentsOfProject(_qlsPublish.ProjectUID);
				DataTable dataTable = parentsOfProject.Tables["projects"];
				if (dataTable.Rows.Count > 0)
				{
					flag = false;
				}
			}
			if (flag)
			{
				_context.Error.SendTraceTag(947151225u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "SpawnCreateWssSiteMessage");
				spawnCreateWssSiteMessage = msg.MessageBody as SpawnCreateWssSiteMessage;
				QueueSystem.SendCreateWssSiteMessage(_context, _qlsPublish.ProjectUID, _qlsPublish.WssURL, _qlsPublish.ProjectSiteModeFeatureUID, _qlsPublish.FullPublish, _qlsPublish.LastPubRev, spawnCreateWssSiteMessage.MsgJobTicket);
				_qlsPublish.WSSSiteCreationQueued = true;
			}
			else
			{
				_context.Error.SendTraceTag(959656550u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Initial publish of child project. Not creating WssSite");
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151226u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151408u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] SpawnCreateWssSiteMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private bool ProcessSpawnUpdateTaskListMessage(Message msg, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		try
		{
			_context.Error.SendTraceTag(6940162u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] SpawnUpdateTaskList Message (Project {0})", _qlsPublish.ProjectUID);
			if (_qlsPublish.WssSiteExists || _qlsPublish.WSSSiteCreationQueued)
			{
				_context.Error.SendTraceTag(6940163u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] Triggering task list sync for {0}; WSS Site Exists:{1} WSS Site creation queued:{2}", _qlsPublish.ProjectUID, _qlsPublish.WssSiteExists, _qlsPublish.WSSSiteCreationQueued);
				QueueSystem queueSystem = new QueueSystem(_context);
				Sender queueSender = queueSystem.GetQueueSender();
				queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.ManagedModeTaskSynchronization, QueueConstants.QueueMsgPriority.LastPriority, _qlsPublish.ProjectUID, Guid.NewGuid(), useDerivedCorrelation: true);
				queueSender.Send(new SynchronizeTaskListInManagedModeMessage(_qlsPublish.ProjectUID));
				queueSender.EndMessageGroup();
				_context.Error.SendTraceTag(6940164u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] Triggered task list sync for {0}.", _qlsPublish.ProjectUID);
			}
			else
			{
				_context.Error.SendTraceTag(6940165u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] Task list update not triggered for {0} because it has no WSS site.", _qlsPublish.ProjectUID);
			}
			return true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(6940166u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(6940167u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] SpawnUpdateTaskListMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return false;
	}

	private bool ProcessExchangeSyncPublishingMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		return true;
	}

	private bool ProcessGetProjectTypeMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			int num = -1;
			_context.Error.SendTraceTag(947151409u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "GetProjectTypeMessage");
			num = _context.Dal.Working.Project.GetProjectType(_qlsPublish.ProjectUID);
			if (!IsProjectTypeValidForPublishing((Microsoft.Office.Project.Server.Library.Project.ProjectType)num))
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				_context.Error.SendTraceTag(947151410u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] Project {0} is not a publishable project. PROJ_TYPE = {1}", _qlsPublish.ProjectUID, num.ToString());
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151411u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151412u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] GetProjectTypeMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private bool ProcessSetAssignmentsSavedConflictFlagMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool result = false;
		try
		{
			mContext.StageName = "MSP_PUBLISH_ASSIGNMENTS_SAVED_CONFLICT_FLAG";
			_context.Error.SendTraceTag(947151413u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "SetAssignmentsSavedConflictFlagMessage");
			_context.Dal.BeginTransaction();
			_context.Dal.Operational.Project.SetAssignmentsSavedConflictFlag(_qlsPublish.ProjectUID);
			_context.Dal.CommitTransaction();
			result = true;
		}
		catch (Exception ex)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.SendTraceTag(947151414u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151415u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] SetAssignmentsSavedConflictFlagMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private bool ProcessSetPublishStatusMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		SetPublishStatusMessage msgObj = null;
		try
		{
			mContext.StageName = "MSP_PUBLISH_STAGE_STATUS_UPDATE";
			_context.Error.SendTraceTag(947151416u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "SetPublishStatusMessage");
			msgObj = msg.MessageBody as SetPublishStatusMessage;
			_context.Dal.RetryableTransact(delegate
			{
				_context.Dal.Operational.Project.SetPublishStatus(_qlsPublish.ProjectUID, msgObj.Status);
			});
			flag = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151417u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151457u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] SetPublishStatusMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		if (flag)
		{
			try
			{
				ProjectPublishNotifyWorkflow(_qlsPublish.ProjectUID, jobTicket.JobUID, Workflow.SaveServiceCredentials());
			}
			catch (Exception ex2)
			{
				_context.Error.SendTraceTag(7377676u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[QUEUE] ProcessProjectPublishNotifyWorkflowMessage failed on project {0}, Exception: {1}", _qlsPublish.ProjectUID, ex2);
			}
		}
		return flag;
	}

	private void ProjectPublishNotifyWorkflow(Guid projectUid, Guid jobId, byte[] oAuthToken)
	{
		_context.Error.SendTraceTag(7377677u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessProjectPublishNotifyWorkflowMessage");
		Workflow workflow = new Workflow(_context);
		if (!workflow.CanRaiseEvent(projectUid, "OnProjectPublish", projectUid, out var _, out var _))
		{
			return;
		}
		using (new Workflow.ServiceScope(workflow, oAuthToken))
		{
			if (workflow.TryGetWorkflowServicesMessagingProvider(out var spwfMessagingProvider))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("JobId", jobId.ToString());
				spwfMessagingProvider.PublishEvent(projectUid, "OnProjectPublish", (IDictionary<string, object>)dictionary);
			}
		}
	}

	private bool ProcessProjectPublishParamsMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		ProjectPublishParamsMessage projectPublishParamsMessage = null;
		try
		{
			projectPublishParamsMessage = msg.MessageBody as ProjectPublishParamsMessage;
			_qlsPublish.ProjectUID = projectPublishParamsMessage.ProjectUID;
			_qlsPublish.FullPublish = _qlsPublish.FullPublish || projectPublishParamsMessage.FullPublish;
			_qlsPublish.WssURL = projectPublishParamsMessage.WssURL;
			_context.Error.SendTraceTag(947151458u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0} projUid {1} WssUrl {2}", "ProjectPublishParamsMessage", _qlsPublish.ProjectUID, _qlsPublish.WssURL);
			_qlsPublish.ProjectSiteModeFeatureUID = projectPublishParamsMessage.ProjectModeFeatureUID;
			mContext.SetQueueLocalStorage(_qlsPublish.QLSBlob);
			result = true;
			if (messageGroup.DuplicatesExist && string.IsNullOrEmpty(projectPublishParamsMessage.WssURL))
			{
				_context.Error.SendTraceTag(947151459u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate ProjectPublish message");
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151460u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151461u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ProjectPublishParamsMessage failed on project {0}", projectPublishParamsMessage.ProjectUID);
		}
		return result;
	}

	private bool ProcessGetPublishRevCounterProjectPublishMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		GetPublishRevCounterProjectPublishMessage getPublishRevCounterProjectPublishMessage = null;
		try
		{
			_context.Error.SendTraceTag(947151462u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "GetPublishRevCounterProjectPublishMessage");
			getPublishRevCounterProjectPublishMessage = msg.MessageBody as GetPublishRevCounterProjectPublishMessage;
			int revRank = -1;
			int revSeed = -1;
			int revRank2 = -1;
			int revSeed2 = -1;
			int revRank3 = -1;
			int sumSeed = -1;
			_context.Dal.Working.Project.GetLatestRevisionCounter(getPublishRevCounterProjectPublishMessage.ProjectUID, out revSeed, out revRank);
			if (_context.Dal.Operational.Project.CheckProjectExists(getPublishRevCounterProjectPublishMessage.ProjectUID))
			{
				_context.Dal.Operational.Project.GetLatestRevisionCounter(getPublishRevCounterProjectPublishMessage.ProjectUID, out revSeed2, out revRank2);
				_context.Dal.Operational.Project.GetLatestSummaryRevisionCounter(getPublishRevCounterProjectPublishMessage.ProjectUID, out sumSeed, out revRank3);
			}
			_qlsPublish.LastPubRev = revSeed2;
			_qlsPublish.LastPubSum = sumSeed;
			_qlsPublish.FullPublish = _qlsPublish.FullPublish || revRank > revRank2;
			_qlsPublish.ProjectUID = getPublishRevCounterProjectPublishMessage.ProjectUID;
			mContext.SetQueueLocalStorage(_qlsPublish.QLSBlob);
			result = true;
			_context.Error.SendTraceTag(947151463u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "LastPubRev = " + _qlsPublish.LastPubRev);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151464u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151465u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] GetPublishRevCounterProjectPublishMessage failed on project {0}", getPublishRevCounterProjectPublishMessage.ProjectUID);
		}
		return result;
	}

	private bool ProcessGetPublishRevCounterResourcePlanMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		GetPublishRevCounterResourcePlanMessage getPublishRevCounterResourcePlanMessage = null;
		try
		{
			_context.Error.SendTraceTag(947151466u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "GetPublishRevCounterMessage");
			getPublishRevCounterResourcePlanMessage = msg.MessageBody as GetPublishRevCounterResourcePlanMessage;
			int revRank = -1;
			int revCount = -1;
			int revRank2 = -1;
			int revCount2 = -1;
			_context.Dal.Working.ResourcePlan.GetLatestRevisionCounter(getPublishRevCounterResourcePlanMessage.ProjectUID, out revRank, out revCount);
			_context.Dal.Operational.ResourcePlan.GetLatestRevisionCounter(getPublishRevCounterResourcePlanMessage.ProjectUID, out revRank2, out revCount2);
			_qlsPublish.LastPubRev = revCount2;
			_qlsPublish.FullPublish = _qlsPublish.FullPublish || revRank > revRank2;
			_qlsPublish.ProjectUID = getPublishRevCounterResourcePlanMessage.ProjectUID;
			mContext.SetQueueLocalStorage(_qlsPublish.QLSBlob);
			result = true;
			_context.Error.SendTraceTag(947151467u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "LastPubRev = " + _qlsPublish.LastPubRev);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151468u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151469u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] GetPublishRevCounterResourcePlanMessage failed on project {0}", getPublishRevCounterResourcePlanMessage.ProjectUID);
		}
		return result;
	}

	private bool ProcessAcquireWriteLockMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		AcquireWriteLockMessage acquireWriteLockMessage = null;
		try
		{
			_context.Error.SendTraceTag(947151470u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "AcquireWriteLockMessage");
			acquireWriteLockMessage = msg.MessageBody as AcquireWriteLockMessage;
			result = AcquireWriteLockInternal(acquireWriteLockMessage.ProjectUID, mContext, acquireWriteLockMessage.ResUID, acquireWriteLockMessage.SessionUID);
			mContext.SetQueueLocalStorage(_qlsPublish.QLSBlob);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151473u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151474u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] AcquireWriteLockMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private bool AcquireWriteLockInternal(Guid projectUid, MessageContext mContext, Guid resourceUid, Guid sessionUid)
	{
		bool flag = false;
		bool projectHasReadLock = false;
		flag = AcquireLock(projectUid, resourceUid, sessionUid, out projectHasReadLock);
		if (!flag)
		{
			if (!projectHasReadLock || _qlsPublish.LockWaitCount > 100)
			{
				_context.Error.SendTraceTag(947151471u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Unable to get a write lock for project {0}", _qlsPublish.ProjectUID);
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
			else
			{
				_qlsPublish.LockWaitCount++;
				mContext.SetQueueLocalStorage(_qlsPublish.QLSBlob);
				mContext.WakeupTime = new TimeSpan(0, 0, 5);
				_context.Error.SendTraceTag(947151472u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] Waiting for a write lock for project {0}", _qlsPublish.ProjectUID);
			}
		}
		else
		{
			_qlsPublish.GotWriteLock = true;
		}
		return flag;
	}

	private bool AcquireLock(Guid projectUid, Guid resourceUid, Guid sessionUid, out bool projectHasReadLock)
	{
		bool result = false;
		projectHasReadLock = false;
		IPSError error = _context.Error;
		_context.Error = new PSError();
		try
		{
			Project project = new Project(_context);
			project.AcquireWriteLock(projectUid, resourceUid, sessionUid, getPendingLock: true, DataStoreEnum.PublishedStore, ignoreCheckout: true);
			if (!_context.Error.HasErrors)
			{
				result = true;
			}
			else if (_context.Error.HasGeneralError(PSErrorID.ProjectHasReadLock.ToString()))
			{
				projectHasReadLock = true;
			}
		}
		finally
		{
			_context.Error = error;
		}
		return result;
	}

	private bool ProcessReleaseWriteLockMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool result = false;
		ReleaseWriteLockMessage releaseWriteLockMessage = null;
		try
		{
			_context.Error.SendTraceTag(947151475u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ReleaseWriteLockMessage");
			releaseWriteLockMessage = msg.MessageBody as ReleaseWriteLockMessage;
			result = ReleaseLock(releaseWriteLockMessage);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151476u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151477u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ReleaseWriteLockMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private bool ReleaseLock(ReleaseWriteLockMessage msgObj)
	{
		bool flag = false;
		IPSError error = _context.Error;
		_context.Error = new PSError();
		try
		{
			return ReleaseLockInternal(msgObj.ProjectUID, msgObj.ResUID, msgObj.SessionUID);
		}
		finally
		{
			_context.Error = error;
		}
	}

	private bool ReleaseLockInternal(Guid projectUid, Guid resourceUid, Guid sessionUid)
	{
		bool result = false;
		Project project = new Project(_context);
		project.ReleaseWriteLock(projectUid, resourceUid, sessionUid, DataStoreEnum.PublishedStore, ignoreCheckout: true);
		if (!_context.Error.HasErrors)
		{
			result = true;
		}
		return result;
	}

	private bool ProcessUpdatePublishStaleFlagMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool result = false;
		try
		{
			mContext.StageName = "MSP_UPDATE_PUBLISH_STALE_FLAGS";
			_context.Error.SendTraceTag(947151478u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "UpdatePublishStaleFlagMessage");
			_context.Dal.BeginTransaction();
			_context.Dal.Operational.Project.UpdatePublishStaleFlags(_qlsPublish.ProjectUID);
			_context.Dal.CommitTransaction();
			result = true;
		}
		catch (Exception ex)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.SendTraceTag(947151479u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151480u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] UpdatePublishStaleFlagMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private bool ProcessFixupOlpDataMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(918940u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "FixupOlpDataMessage");
			ProjectOlpDataTransform projectOlpDataTransform = new ProjectOlpDataTransform(_context);
			projectOlpDataTransform.FixupOlpData(_qlsPublish.ProjectUID);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(918941u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(918942u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] FixupOlpDataMessage failed on project {0}", _qlsPublish.ProjectUID);
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		return result;
	}

	private bool ProcessFixupLinksFieldMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(840460u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "LinksFieldFixupMessage");
			Project project = new Project(_context);
			project.FixupLinksField(_qlsPublish.ProjectUID);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(840461u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(840462u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] LinksFieldFixupMessage failed on project {0}", _qlsPublish.ProjectUID);
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		return result;
	}

	private bool ProcessAddIdeaListLinkMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(2425115u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "AddIdeaListLinkMessage");
			WorkflowActivities.AddIdeaListLink(_context, _qlsPublish.ProjectUID);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(2425116u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(2425117u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] AddIdeaListLinkMessage failed on project {0}", _qlsPublish.ProjectUID);
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		return result;
	}

	private bool ProcessCheckWssSiteExistsMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947151481u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "CheckWssSiteExistsMessage");
			_qlsPublish.WssSiteExists = CheckWssSiteExists(_context, _qlsPublish.ProjectUID);
			mContext.SetQueueLocalStorage(_qlsPublish.QLSBlob);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151482u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151664u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] CheckWssSiteExistsMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private static bool CheckWssSiteExists(IPlatformContext context, Guid projectUID)
	{
		bool result = false;
		if (context.Dal.Operational.Project.CheckProjectExists(projectUID))
		{
			Admin admin = new Admin(context);
			ProjectWSSInfoDataSet projectWSSInfoDataSet = admin.ReadWssData(projectUID);
			if (projectWSSInfoDataSet != null && projectWSSInfoDataSet.ProjWssInfo.Count > 0)
			{
				ProjectWSSInfoDataSet.ProjWssInfoDataTable projWssInfo = projectWSSInfoDataSet.ProjWssInfo;
				if (projectWSSInfoDataSet.ProjWssInfo.Rows.Count > 0)
				{
					string pROJECT_WORKSPACE_URL = ((ProjectWSSInfoDataSet.ProjWssInfoRow)projWssInfo.Rows[0]).PROJECT_WORKSPACE_URL;
					result = admin.WSSWebExists(pROJECT_WORKSPACE_URL);
				}
			}
		}
		return result;
	}

	private bool ProcessUpdateWSSCountersMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947151665u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "UpdateWSSCountersMessage");
			Project project = new Project(_context);
			project.UpdateProjectWorkspaceCounters(_qlsPublish.ProjectUID);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151666u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151667u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] UpdateWSSCountersMessage failed on project {0}", _qlsPublish.ProjectUID);
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		return result;
	}

	private bool ProcessCheckProjectCurrencyPolicyMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947151668u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "CheckProjectCurrencyPolicyMessage");
			bool flag = false;
			if (_context.Dal.Operational.Admin.GetSingleCurrencyEnforced())
			{
				string serverCurrency = _context.Dal.Operational.Admin.GetServerCurrency();
				string projectCurrency = _context.Dal.Working.Admin.GetProjectCurrency(_qlsPublish.ProjectUID);
				if (serverCurrency != projectCurrency)
				{
					flag = true;
				}
			}
			if (flag)
			{
				_context.Error.SendTraceTag(947151669u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Currency Policy Conflict: Aborting publish of project {0}", _qlsPublish.ProjectUID);
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				_context.Error.AddGeneralErrorTag(929574960u, ULSCat.msoulscat_PS_ProjectOperations, "Project", PSErrorID.ProjectCurrencyConflict);
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151670u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151671u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] CheckProjectCurrencyPolicyMessage failed on project {0}", _qlsPublish.ProjectUID);
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		return result;
	}

	private bool ProcessProjectPrePublishEventMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			bool flag = false;
			bool cancelPublish = false;
			string wssUrl = _qlsPublish.WssURL;
			_context.Error.SendTraceTag(947151672u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectPrePublishEventMessage");
			if (!FirePrePublishEvent(_context, _qlsPublish.ProjectUID, jobTicket.JobUID, _qlsPublish.FullPublish, ref wssUrl, out cancelPublish))
			{
				_context.Error.SendTraceTag(947151673u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] FirePrePublishEvent failed on project {0}", _qlsPublish.ProjectUID);
			}
			else if (cancelPublish)
			{
				_context.Error.SendTraceTag(947151713u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] Publish canceled by event handler: projectUID {0}", _qlsPublish.ProjectUID);
				mContext.ReturnValue = QueueProcReturnType.CancelGroup;
				mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
			}
			else
			{
				_qlsPublish.WssURL = wssUrl;
				mContext.SetQueueLocalStorage(_qlsPublish.QLSBlob);
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151714u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151715u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ProjectPrePublishEventMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private static bool FirePrePublishEvent(IPlatformContext context, Guid projectUID, Guid jobUID, bool fullPublish, ref string wssUrl, out bool cancelPublish)
	{
		cancelPublish = false;
		bool flag = false;
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(context);
		string projectName = context.Dal.Working.Project.GetProjectName(projectUID);
		ProjectPrePublishEventArgs e = new ProjectPrePublishEventArgs();
		e.ProjectName = projectName;
		e.ProjectGuid = projectUID;
		e.JobGuid = jobUID;
		e.FullPublish = fullPublish;
		e.WssUrl = wssUrl;
		e = serverEventManager.Project.FirePublishing(context, e);
		if (e != null && e.Cancel)
		{
			cancelPublish = true;
		}
		else
		{
			wssUrl = e.WssUrl;
		}
		return true;
	}

	private bool ProcessResourcePlanPrePublishEventMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(1701345591u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ResourcePlanPrePublishEventMessage");
			bool cancelPublish = false;
			if (!FireResourcePlanPublishingEvent(_context, ((ResourcePlanPrePublishEventMessage)msg.MessageBody).projectUid, jobTicket.JobUID, out cancelPublish))
			{
				_context.Error.SendTraceTag(1701345592u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] FireResourcePlanPublishingEvent failed on project {0}", _qlsPublish.ProjectUID);
			}
			else if (cancelPublish)
			{
				_context.Error.SendTraceTag(1701345593u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] Publish canceled by event handler: projectUID {0}", _qlsPublish.ProjectUID);
				mContext.ReturnValue = QueueProcReturnType.CancelGroup;
				mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1701345840u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1701345841u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ResourcePlanPrePublishEventMessage failed on resource plan {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private static bool FireResourcePlanPublishingEvent(IPlatformContext context, Guid projectUID, Guid jobUID, out bool cancelPublish)
	{
		cancelPublish = false;
		bool flag = false;
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(context);
		ResourcePlanPublishingEventArgs e = new ResourcePlanPublishingEventArgs(projectUID);
		e = serverEventManager.ResourcePlan.FireResourcePlanPublishing(context, e);
		if (e != null && e.Cancel)
		{
			cancelPublish = true;
		}
		return true;
	}

	private bool ProcessResourcePlanPostPublishEventMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			bool flag = false;
			_context.Error.SendTraceTag(1701345842u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ResourcePlanPostPublishEventMessage");
			if (!FireResourcePlanPublishedEvent(_context, ((ResourcePlanPostPublishEventMessage)msg.MessageBody).projectUid, jobTicket.JobUID))
			{
				_context.Error.SendTraceTag(1701345843u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] FireResourcePlanPublishedEvent failed on project {0}", _qlsPublish.ProjectUID);
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1701345844u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1701345845u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ResourcePlanPostPublishEventMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private static bool FireResourcePlanPublishedEvent(IPlatformContext context, Guid projectUID, Guid jobUID)
	{
		bool flag = false;
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(context);
		ResourcePlanPublishedEventArgs e = new ResourcePlanPublishedEventArgs(projectUID);
		serverEventManager.ResourcePlan.FireResourcePlanPublished(context, e);
		return true;
	}

	private bool ProjectPreSummaryPublishEvent(JobTicket jobTicket, Guid projectUid, string projectName, MessageContext mContext, ServerEventManager sem, out bool cancelPublish)
	{
		bool flag = false;
		cancelPublish = false;
		_context.Error.SendTraceTag(963262829u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectPreSummaryPublishEventMessage");
		if (!FirePreSummaryPublishEvent(_context, projectUid, projectName, jobTicket.JobUID, out cancelPublish, sem))
		{
			_context.Error.SendTraceTag(946565220u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] FirePreSummaryPublishEvent failed on project {0}", _qlsPublish.ProjectUID);
		}
		else if (cancelPublish)
		{
			_context.Error.SendTraceTag(946565221u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] Publish canceled by event handler: projectUID {0}", _qlsPublish.ProjectUID);
			mContext.ReturnValue = QueueProcReturnType.CancelGroup;
			mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
		}
		return true;
	}

	private static bool FirePreSummaryPublishEvent(IPlatformContext context, Guid projectUID, string projectName, Guid jobUID, out bool cancelPublish, ServerEventManager sem)
	{
		cancelPublish = false;
		bool flag = false;
		ProjectPreSummaryPublishEventArgs e = new ProjectPreSummaryPublishEventArgs(projectName, projectUID, jobUID);
		e = sem.Project.FireSummaryPublishing(context, e);
		if (e != null && e.Cancel)
		{
			cancelPublish = true;
		}
		return true;
	}

	private bool ProcessProjectPostPublishEventMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			bool flag = false;
			_context.Error.SendTraceTag(947151716u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectPostPublishEventMessage");
			if (!FirePostPublishEvent(_context, _qlsPublish.ProjectUID, jobTicket.JobUID, _qlsPublish.FullPublish, _qlsPublish.WssURL))
			{
				_context.Error.SendTraceTag(947151717u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] FirePostPublishEvent failed on project {0}", _qlsPublish.ProjectUID);
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151718u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151719u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ProjectPostPublishEventMessage failed on project {0}", _qlsPublish.ProjectUID);
		}
		return result;
	}

	private static bool FirePostPublishEvent(IPlatformContext context, Guid projectUID, Guid jobUID, bool fullPublish, string WssUrl)
	{
		bool flag = false;
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(context);
		string projectName = context.Dal.Working.Project.GetProjectName(projectUID);
		ProjectPostPublishEventArgs e = new ProjectPostPublishEventArgs();
		e.ProjectName = projectName;
		e.ProjectGuid = projectUID;
		e.JobGuid = jobUID;
		e.FullPublish = fullPublish;
		e.WssUrl = WssUrl;
		serverEventManager.Project.FirePublished(context, e);
		return true;
	}

	private bool ProjectPostSummaryPublish(Guid projectUid, string projectName, JobTicket jobTicket, ServerEventManager sem)
	{
		bool flag = false;
		_context.Error.SendTraceTag(963262830u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectPostSummaryPublishEventMessage");
		if (!FirePostSummaryPublishEvent(_context, projectUid, projectName, jobTicket.JobUID, sem))
		{
			_context.Error.SendTraceTag(946565225u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] FirePostSummaryPublishEvent failed on project {0}", projectUid);
		}
		return true;
	}

	private static bool FirePostSummaryPublishEvent(IPlatformContext context, Guid projectUID, string projectName, Guid jobUID, ServerEventManager sem)
	{
		bool flag = false;
		ProjectPostSummaryPublishEventArgs e = new ProjectPostSummaryPublishEventArgs(projectName, projectUID, jobUID);
		sem.Project.FireSummaryPublished(context, e);
		return true;
	}

	private void ProjectPublishSummaryNotifyWorkflow(Guid projectUid, Guid jobId, byte[] oAuthToken)
	{
		_context.Error.SendTraceTag(7612551u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessProjectPublishSummaryNotifyWorkflowMessage");
		Workflow workflow = new Workflow(_context);
		if (!workflow.CanRaiseEvent(projectUid, "OnProjectPublishSummary", projectUid, out var _, out var _))
		{
			return;
		}
		using (new Workflow.ServiceScope(workflow, oAuthToken))
		{
			if (workflow.TryGetWorkflowServicesMessagingProvider(out var spwfMessagingProvider))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("JobId", jobId.ToString());
				spwfMessagingProvider.PublishEvent(projectUid, "OnProjectPublishSummary", (IDictionary<string, object>)dictionary);
			}
		}
	}

	private static bool IsProjectTypeValidForPublishing(Microsoft.Office.Project.Server.Library.Project.ProjectType projType)
	{
		for (int i = 0; i < Microsoft.Office.Project.Server.Library.Project.PublishableProjects().Length; i++)
		{
			if (Microsoft.Office.Project.Server.Library.Project.PublishableProjects()[i] == projType)
			{
				return true;
			}
		}
		return false;
	}

	private bool ProcessMiscellaneousPublishMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		try
		{
			_context.Error.SendTraceTag(947151720u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "MiscellaneousPublishMessage");
			Project project = new Project(_context);
			project.SetPwsProperties(_qlsPublish.ProjectUID);
			if (_context.Error.HasErrors)
			{
				_context.Error.ClearAllErrors();
			}
			DataSet dataSet = _context.Dal.Operational.Timesheet.ReadTSLinesToAutoApproveForProject(_qlsPublish.ProjectUID);
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				new TimeSheet(_context).ApproveProjectTimesheetLines(new Guid[0], (from dr in dataSet.Tables[0].Rows.OfType<DataRow>()
					select dr.GetValue<Guid>("TS_LINE_UID")).ToArray(), PSResourceManager.PSI.GetString("TIMESHEET_REJECT_LINE_FROM_DELETED_OR_REASSIGNED_ASSIGNEMENT_COMMENT"));
				if (_context.Error.HasErrors)
				{
					_context.Error.ClearAllErrors();
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151721u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151722u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] MiscellaneousPublishMessage failed on project {0}", _qlsPublish.ProjectUID);
			return true;
		}
	}

	private bool ProcessSubwebFixupMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		try
		{
			_context.Error.SendTraceTag(947151723u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "SubwebFixupMessage");
			Project project = new Project(_context);
			int revCounter = (_qlsPublish.FullPublish ? (-1) : _qlsPublish.LastPubRev);
			project.FixupSubweb(_qlsPublish.ProjectUID, revCounter);
			return true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947151724u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947151725u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] SubwebFixupMessage failed on project {0}", _qlsPublish.ProjectUID);
			return true;
		}
	}

	private bool ProcessSynchronizeTaskListInManagedModeMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool result = false;
		SynchronizeTaskListInManagedModeMessage synchronizeTaskListInManagedModeMessage = null;
		try
		{
			synchronizeTaskListInManagedModeMessage = msg.MessageBody as SynchronizeTaskListInManagedModeMessage;
			_context.Error.SendTraceTag(845446u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "SynchronizeTaskListInManagedModeMessage");
			ProjectModeManaged projectModeManaged = new ProjectModeManaged(_context);
			projectModeManaged.SynchronizeTaskListInManagedMode(synchronizeTaskListInManagedModeMessage.ProjectUid);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(845447u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] SynchronizeTaskListInManagedModeMessage failed on project {0}. Exception: {1}", synchronizeTaskListInManagedModeMessage.ProjectUid, ex);
		}
		return result;
	}

	private static bool CheckWssURL(string WssURL)
	{
		string text = WssURL.Substring(WssURL.LastIndexOf('/') + 1);
		string text2 = "/\\<>?*|\":~#%&}{+'";
		string text3 = text;
		foreach (char value in text3)
		{
			if (text2.IndexOf(value) >= 0)
			{
				return false;
			}
		}
		return true;
	}

	private bool ProcessCheckValidWssUrlMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		CheckValidWssUrlMessage checkValidWssUrlMessage = null;
		try
		{
			_context.Error.SendTraceTag(913598004u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "CheckValidWssUrlMessage");
			if (_qlsPublish.WssSiteExists)
			{
				return true;
			}
			checkValidWssUrlMessage = msg.MessageBody as CheckValidWssUrlMessage;
			Guid projectUID = checkValidWssUrlMessage.ProjectUID;
			string text = checkValidWssUrlMessage.WssURL;
			byte autoCreateSubweb = _context.Dal.Project.GetAutoCreateSubweb(projectUID);
			bool flag2 = autoCreateSubweb == 1;
			if (text == null)
			{
				text = "";
			}
			string text2 = text.Substring(text.LastIndexOf('/') + 1);
			if (string.IsNullOrEmpty(text2) && flag2)
			{
				text2 = _context.Dal.Working.Project.GetProjectName(projectUID);
			}
			while (text2.StartsWith("_", StringComparison.Ordinal))
			{
				text2 = text2.Remove(0, 1);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				flag = CheckWssURL(text2);
			}
			if (!flag)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				_context.Error.SendTraceTag(913598005u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Project {0} is being published to an invalid URL", checkValidWssUrlMessage.ProjectUID);
				_context.Error.AddGeneralErrorTag(913598006u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "", PSErrorID.WSSURIInvalidFormat);
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(913598007u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(913598008u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] CheckValidWssUrlMessage failed on project {0}", checkValidWssUrlMessage.ProjectUID);
		}
		return flag;
	}
}
