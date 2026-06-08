using System;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.TimeSheets;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ProjectDelete, QueueConstants.QueueID.ProjectQ)]
internal class ProcessProjectDeleteMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	private QLSProjectDelete _qlsProjectDelete;

	public ProcessProjectDeleteMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		try
		{
			QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
			if (messageType == QueueConstants.QueueMsgType.ProjectDelete)
			{
				if (msg.MessageBody is DeletePublishedProjectMessage)
				{
					flag = ProcessDeletePublishedProjectMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is DeleteWorkingProjectMessage)
				{
					flag = ProcessDeleteWorkingProjectMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is DeleteArchivedProjectMessage)
				{
					flag = ProcessDeleteArchivedProjectMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ProjectDeleteParamsMessage)
				{
					flag = ProcessProjectDeleteParamsMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ProjectDeleteStatusingMessage)
				{
					flag = ProcessProjectDeleteStatusingMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ProjectDeleteOLPMessage)
				{
					flag = ProcessProjectDeleteOLPMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is CleanupProjectOwnersMessage)
				{
					flag = ProcessCleanupProjectOwnersMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is CleanupSecurityProjectCategoryMessage)
				{
					flag = ProcessCleanupSecurityProjectCategoryMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ProjectPreDeleteEventMessage)
				{
					flag = ProcessProjectPreDeleteEventMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is ProjectPostDeleteEventMessage)
				{
					flag = ProcessProjectPostDeleteEventMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is GetProjectNameMessage)
				{
					flag = ProcessGetProjectNameMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is DeleteSRAMessage)
				{
					flag = ProcessDeleteSRAMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is SpawnRDSProjectDeleteMessage)
				{
					flag = ProcessSpawnRDSProjectDeleteMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is SpawnDeleteWssSiteMessage)
				{
					flag = ProcessSpawnDeleteWssSiteMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is GetWssSiteInfoMessage)
				{
					flag = ProcessGetWssSiteInfoMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is DeleteProjectWorkflowMessage)
				{
					flag = ProcessDeleteProjectWorkflowMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is AdjustTimeSheetForDeletedProjectMessage)
				{
					flag = ProcessAdjustTimeSheetForDeletedProjectMessage(msg);
				}
				else if (msg.MessageBody is DeleteEngagmentsMessage)
				{
					flag = ProcessDeleteEngagmentsMessage(msg);
				}
				else if (msg.MessageBody is RemoveIdeaListLinkMessage)
				{
					flag = ProcessRemoveIdeaListLinkMessage(msg);
				}
				else
				{
					_context.Error.SendTraceTag(947140473u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid ProjectDelete Message Type: " + msg.BodyType.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
				{
					_context.Error.AddGeneralErrorTag(929527407u, ULSCat.msoulscat_PS_ProjectOperations, "", PSErrorID.ProjectDeleteFailure, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.StageName, mContext.BlockOnFailurePolicy.ToString());
				}
			}
			else
			{
				_context.Error.SendTraceTag(947140474u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140656u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		_qlsProjectDelete = new QLSProjectDelete(mContext.GetQueueLocalStorage());
		QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
		_ = 23;
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		if (complete)
		{
			mContext.SetQueueLocalStorage(null);
		}
		QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
		_ = 23;
	}

	private bool ProcessDeletePublishedProjectMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		try
		{
			_ = msg.MessageBody;
			CleanUpWorkspaceWeb();
			int retVal = 0;
			ULS.SendTraceTag(8194251u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Using ProjectCleaner to delete published project '{0}'", _qlsProjectDelete.ProjectUID);
			ProjectCleaner instance = ProjectCleaner.GetInstance(_context, DataStoreEnum.PublishedStore, _qlsProjectDelete.ProjectUID);
			instance.ExecuteRequest(delegate
			{
				retVal = -1;
			});
			mContext.StageName = string.Empty;
			flag = retVal == 0;
			_context.Error.SendTraceTag(947140657u, ULSCat.msoulscat_PS_ProjectOperations, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "DeletePublishedProjectMessage: Project: " + _qlsProjectDelete.ProjectUID.ToString(string.Empty, CultureInfo.InvariantCulture) + " Stage " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140658u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140659u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: DeletePublishedProjectMessage: Project: {0} Stage {1}", _qlsProjectDelete.ProjectUID, mContext.StageName);
		}
		return flag;
	}

	private void CleanUpWorkspaceWeb()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			Project.TryRunActionWithProjectWorkspaceWeb(_context, _qlsProjectDelete.ProjectUID, delegate(SPWeb web)
			{
				if (web.Features[WSS.PWSManagedFeatureUid] != null)
				{
					((StringDictionary)(object)web.Properties)["PWAMODE_BYPASS_VALIDATION"] = "1";
					web.Features.Remove(WSS.PWSManagedFeatureUid);
					((StringDictionary)(object)web.Properties).Remove("PWAMODE_BYPASS_VALIDATION");
				}
				if (web.Features[WSS.PWSVisibilityFeatureUid] != null)
				{
					((StringDictionary)(object)web.Properties)["PWAMODE_BYPASS_VALIDATION"] = "1";
					web.Features.Remove(WSS.PWSVisibilityFeatureUid);
					((StringDictionary)(object)web.Properties).Remove("PWAMODE_BYPASS_VALIDATION");
				}
				AdminProjectSiteAllocator.DisassociatedWorkspaceFromProjectServer(_context.Error, web);
			});
		});
	}

	private bool ProcessDeleteWorkingProjectMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		try
		{
			_ = msg.MessageBody;
			int retVal = 0;
			ULS.SendTraceTag(8194252u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Using ProjectCleaner to delete draft project '{0}'", _qlsProjectDelete.ProjectUID);
			ProjectCleaner instance = ProjectCleaner.GetInstance(_context, DataStoreEnum.WorkingStore, _qlsProjectDelete.ProjectUID);
			instance.ExecuteRequest(delegate
			{
				retVal = -1;
			});
			mContext.StageName = string.Empty;
			flag = retVal == 0;
			_context.Error.SendTraceTag(947140660u, ULSCat.msoulscat_PS_ProjectOperations, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "DeleteWorkingProjectMessage: Project: " + _qlsProjectDelete.ProjectUID.ToString(string.Empty, CultureInfo.InvariantCulture) + " Stage " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140661u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140662u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: DeleteWorkingProjectMessage: Project: {0} Stage {1}", _qlsProjectDelete.ProjectUID, mContext.StageName);
		}
		return flag;
	}

	private bool ProcessDeleteArchivedProjectMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		try
		{
			_ = msg.MessageBody;
			int retVal = 0;
			ULS.SendTraceTag(8194253u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Using ProjectCleaner to delete archived project '{0}'", _qlsProjectDelete.ProjectUID);
			ProjectCleaner instance = ProjectCleaner.GetInstance(_context, DataStoreEnum.VersionsStore, _qlsProjectDelete.ProjectUID);
			instance.ExecuteRequest(delegate
			{
				retVal = -1;
			});
			mContext.StageName = string.Empty;
			flag = retVal == 0;
			_context.Error.SendTraceTag(947140663u, ULSCat.msoulscat_PS_ProjectOperations, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Monitorable, "[QUEUE] {0}", (flag ? "" : "Failed: ") + "DeleteArchivedProjectMessage: Project: " + _qlsProjectDelete.ProjectUID.ToString(string.Empty, CultureInfo.InvariantCulture) + " Stage " + mContext.StageName);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140664u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140665u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Failed with unexpected exception: DeleteArchivedProjectMessage: Project: {0} Stage {1}", _qlsProjectDelete.ProjectUID, mContext.StageName);
		}
		return flag;
	}

	private bool ProcessProjectDeleteParamsMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		ProjectDeleteParamsMessage projectDeleteParamsMessage = null;
		try
		{
			_context.Error.SendTraceTag(947140705u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectDeleteParamsMessage");
			projectDeleteParamsMessage = msg.MessageBody as ProjectDeleteParamsMessage;
			_qlsProjectDelete.ProjectUID = projectDeleteParamsMessage.ProjectUID;
			_qlsProjectDelete.ProjectVersionUID = projectDeleteParamsMessage.ProjectVersionUID;
			mContext.SetQueueLocalStorage(_qlsProjectDelete.QLSBlob);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140706u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140707u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ProjectDeleteParamsMessage failed on project {0}", projectDeleteParamsMessage.ProjectUID);
		}
		return result;
	}

	private bool ProcessProjectDeleteStatusingMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947140708u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectDeleteStatusingMessage");
			Statusing.DeleteStatusingInformationForProject(_context, new Guid[1] { _qlsProjectDelete.ProjectUID }, deleteSaved: true, deleteTransactions: false, DateTime.MaxValue, DateTime.MinValue);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140709u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140710u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ProjectDeleteStatusingMessage failed on project {0}", _qlsProjectDelete.ProjectUID);
		}
		return result;
	}

	private bool ProcessProjectDeleteOLPMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947140711u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectDeleteOLPMessage");
			ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(_context);
			objectLinkProvider.DeleteProjectWebObjects(_qlsProjectDelete.ProjectUID);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140712u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140713u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ProjectDeleteOLPMessage failed on project {0}", _qlsProjectDelete.ProjectUID);
		}
		return result;
	}

	private bool ProcessCleanupProjectOwnersMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947140714u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "CleanupProjectOwnersMessage");
			bool flag = _context.Dal.Working.Project.CheckProjectExists(_qlsProjectDelete.ProjectVersionUID);
			if (!flag)
			{
				flag = _context.Dal.Operational.Project.CheckProjectExists(_qlsProjectDelete.ProjectVersionUID);
			}
			if (!flag)
			{
				flag = _context.Dal.Versions.Project.CheckProjectVersionExists(_qlsProjectDelete.ProjectVersionUID);
			}
			if (!flag)
			{
				_context.Dal.BeginTransaction();
				_context.Dal.Operational.Security.RemoveProjectFromOwnersTable(_qlsProjectDelete.ProjectVersionUID);
				_context.Dal.CommitTransaction();
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.SendTraceTag(947140715u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140716u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] CleanupProjectOwnersMessage failed on project {0}", _qlsProjectDelete.ProjectUID);
		}
		return result;
	}

	private bool ProcessCleanupSecurityProjectCategoryMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(1920493675u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessCleanupSecurityProjectCategoryMessage");
			if (_context.Security.PermissionMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer)
			{
				Security security = new Security(_context);
				security.DeleteProjectCategory(_qlsProjectDelete.ProjectUID, verifyExistence: false, firePreEvent: false);
			}
			else
			{
				_context.Error.SendTraceTag(6156831u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessCleanupSecurityProjectCategoryMessage: Did not delete Project category because this site is not in Project security mode.");
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1920493676u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1920493677u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", $"CleanupSecurityProjectCategoryMessage failed on project {_qlsProjectDelete.ProjectUID}.");
		}
		return result;
	}

	private bool ProcessGetProjectNameMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		GetProjectNameMessage getProjectNameMessage = null;
		try
		{
			_context.Error.SendTraceTag(947140717u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "GetProjectNameMessage");
			getProjectNameMessage = msg.MessageBody as GetProjectNameMessage;
			bool flag = false;
			switch (getProjectNameMessage.DataStore)
			{
			case DataStoreEnum.WorkingStore:
				flag = _context.Dal.Working.Project.CheckProjectExists(getProjectNameMessage.ProjectUID);
				if (flag)
				{
					_qlsProjectDelete.ProjectName = _context.Dal.Working.Project.GetProjectName(getProjectNameMessage.ProjectUID);
				}
				break;
			case DataStoreEnum.PublishedStore:
				flag = _context.Dal.Operational.Project.CheckProjectExists(getProjectNameMessage.ProjectUID);
				if (flag)
				{
					_qlsProjectDelete.ProjectName = _context.Dal.Operational.Project.GetProjectName(getProjectNameMessage.ProjectUID);
				}
				break;
			case DataStoreEnum.VersionsStore:
				flag = _context.Dal.Versions.Project.CheckProjectExists(getProjectNameMessage.ProjectUID);
				if (flag)
				{
					_qlsProjectDelete.ProjectName = _context.Dal.Versions.Project.GetProjectName(getProjectNameMessage.ProjectUID);
				}
				break;
			}
			if (!flag)
			{
				_context.Error.SendTraceTag(19194630u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] Project does not exist: {0}", _qlsProjectDelete.ProjectUID);
				_context.Error.SendEventTag(19194631u, ULSCat.msoulscat_PS_ProjectOperations, PSUlsEventID.PrjProjectDoesNotExist, getProjectNameMessage.ProjectUID.ToString(string.Empty, CultureInfo.InvariantCulture));
			}
			mContext.SetQueueLocalStorage(_qlsProjectDelete.QLSBlob);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140718u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140719u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] GetProjectNameMessage failed on project {0}", _qlsProjectDelete.ProjectUID);
		}
		return result;
	}

	private bool ProcessProjectPreDeleteEventMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		ProjectPreDeleteEventMessage projectPreDeleteEventMessage = null;
		try
		{
			bool flag = false;
			bool cancelDelete = false;
			_context.Error.SendTraceTag(947140724u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectPreDeleteEventMessage");
			projectPreDeleteEventMessage = msg.MessageBody as ProjectPreDeleteEventMessage;
			if (!FirePreDeleteEvent(_qlsProjectDelete.ProjectUID, _qlsProjectDelete.ProjectName, projectPreDeleteEventMessage.DataStore, out cancelDelete))
			{
				_context.Error.SendTraceTag(947140725u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] FirePreDeleteEvent failed on project {0}", _qlsProjectDelete.ProjectUID);
			}
			else if (cancelDelete)
			{
				_context.Error.SendTraceTag(947140726u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] Delete canceled by event handler: projectUID {0}", _qlsProjectDelete.ProjectUID);
				mContext.ReturnValue = QueueProcReturnType.CancelGroup;
				mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140727u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140728u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ProjectPreDeleteEventMessage failed on project {0}", _qlsProjectDelete.ProjectUID);
		}
		return result;
	}

	private bool FirePreDeleteEvent(Guid projectUID, string projectName, DataStoreEnum store, out bool cancelDelete)
	{
		cancelDelete = false;
		bool flag = false;
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		ProjectPreEventArgs e = new ProjectPreEventArgs();
		e.ProjectName = projectName;
		e.ProjectGuid = projectUID;
		e.IsWorkingStore = store == DataStoreEnum.WorkingStore;
		e = serverEventManager.Project.FireDeleting(_context, e);
		if (e != null && e.Cancel)
		{
			cancelDelete = true;
		}
		return true;
	}

	private bool ProcessProjectPostDeleteEventMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		ProjectPostDeleteEventMessage projectPostDeleteEventMessage = null;
		try
		{
			bool flag = false;
			_context.Error.SendTraceTag(947140729u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProjectPostDeleteEventMessage");
			projectPostDeleteEventMessage = msg.MessageBody as ProjectPostDeleteEventMessage;
			if (!FirePostDeleteEvent(_qlsProjectDelete.ProjectUID, _qlsProjectDelete.ProjectName, projectPostDeleteEventMessage.DataStore))
			{
				_context.Error.SendTraceTag(947140730u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] FirePostDeleteEvent failed on project {0}", _qlsProjectDelete.ProjectUID);
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140912u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140913u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] ProjectPostDeleteEventMessage failed on project {0}", _qlsProjectDelete.ProjectUID);
		}
		return result;
	}

	private bool FirePostDeleteEvent(Guid projectUID, string projectName, DataStoreEnum store)
	{
		bool flag = false;
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		ProjectPostEventArgs e = new ProjectPostEventArgs();
		e.ProjectName = projectName;
		e.ProjectGuid = projectUID;
		e.IsWorkingStore = store == DataStoreEnum.WorkingStore;
		serverEventManager.Project.FireDeleted(_context, e);
		return true;
	}

	private bool ProcessDeleteSRAMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947140914u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "DeleteSRAMessage");
			SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.PublishedStore);
			result = svrDataEditSRA.ExecuteUpdateSRA(_qlsProjectDelete.ProjectUID, fDelete: true);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140915u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140916u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] DeleteSRAMessage failed on project {0}", _qlsProjectDelete.ProjectUID);
		}
		return result;
	}

	private bool ProcessSpawnRDSProjectDeleteMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(947140917u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "SpawnRDSProjectDeleteMessage");
			QueueSystem.SendReportingProjectDelete(_context, _qlsProjectDelete.ProjectUID);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140918u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140919u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] SpawnRDSProjectDeleteMessage failed on project {0}", _qlsProjectDelete.ProjectUID);
		}
		return result;
	}

	private bool ProcessSpawnDeleteWssSiteMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		SpawnDeleteWssSiteMessage spawnDeleteWssSiteMessage = null;
		try
		{
			_context.Error.SendTraceTag(947140920u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "SpawnDeleteWssSiteMessage");
			spawnDeleteWssSiteMessage = msg.MessageBody as SpawnDeleteWssSiteMessage;
			QueueSystem.SendDeleteWssSiteMessage(_context, _qlsProjectDelete.ProjectUID, _qlsProjectDelete.WSTSServerUID, _qlsProjectDelete.WSTSSubwebName, spawnDeleteWssSiteMessage.MsgJobTicket);
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140921u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140961u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] SpawnDeleteWssSiteMessage failed on project {0}", _qlsProjectDelete.ProjectUID);
		}
		return result;
	}

	private bool ProcessGetWssSiteInfoMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		GetWssSiteInfoMessage getWssSiteInfoMessage = null;
		try
		{
			_context.Error.SendTraceTag(947140962u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "GetWssSiteInfoMessage");
			getWssSiteInfoMessage = msg.MessageBody as GetWssSiteInfoMessage;
			DataSet dataSet = _context.Dal.Operational.Project.ReadProjectWssSiteInfo(getWssSiteInfoMessage.ProjectUID);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				DataRow row = dataSet.Tables[0].Rows[0];
				_qlsProjectDelete.WSTSServerUID = PSDataTable.GetColumnAsGuid(row, "WSTS_SERVER_UID");
				_qlsProjectDelete.WSTSSubwebName = PSDataTable.GetColumnAsString(row, "WPROJ_STS_SUBWEB_NAME");
				mContext.SetQueueLocalStorage(_qlsProjectDelete.QLSBlob);
			}
			else
			{
				_context.Error.SendTraceTag(19194632u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] GetWssSiteInfoMessage found no WSS site info for project {0}", _qlsProjectDelete.ProjectUID);
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947140963u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947140964u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] GetWssSiteInfoMessage failed on project {0}", _qlsProjectDelete.ProjectUID);
		}
		return result;
	}

	private bool ProcessDeleteProjectWorkflowMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		DeleteProjectWorkflowMessage deleteProjectWorkflowMessage = null;
		try
		{
			_context.Error.SendTraceTag(942761072u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "DeleteProjectWorkflowMessage");
			deleteProjectWorkflowMessage = msg.MessageBody as DeleteProjectWorkflowMessage;
			Workflow workflow = new Workflow(_context);
			using (new Workflow.ServiceScope(workflow, deleteProjectWorkflowMessage.OAuthToken))
			{
				workflow.ResetProjectWorkflowInstance(deleteProjectWorkflowMessage.ProjectUid, deleteInstance: true);
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(942761073u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(942761074u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] DeleteProjectWorkflowMessage failed on project {0}", deleteProjectWorkflowMessage.ProjectUid);
		}
		return result;
	}

	private bool ProcessAdjustTimeSheetForDeletedProjectMessage(Message msg)
	{
		AdjustTimeSheetForDeletedProjectMessage adjustTimeSheetForDeletedProjectMessage = msg.MessageBody as AdjustTimeSheetForDeletedProjectMessage;
		try
		{
			_context.Error.SendTraceTag(1718186807u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "AdjustTimeSheetForDeletedProject");
			return TimeSheetProjectCleanup.RejectPendingTimesheetLinesForProject(_context, adjustTimeSheetForDeletedProjectMessage.DeletedProjectUid);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1718186808u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1718186809u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] AdjustTimeSheetForDeletedProject failed on project {0}", adjustTimeSheetForDeletedProjectMessage.DeletedProjectUid);
			return false;
		}
	}

	private bool ProcessDeleteEngagmentsMessage(Message msg)
	{
		bool success = true;
		_context.Dal.Transact(delegate
		{
			_context.Dal.Engagement.DeleteEngagementsForProject(_qlsProjectDelete.ProjectUID);
		}, delegate
		{
			_context.Error.SendTraceTag(5305952u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] DeleteEngagments failed on project {0}", _qlsProjectDelete.ProjectUID);
			success = false;
		});
		return success;
	}

	private bool ProcessRemoveIdeaListLinkMessage(Message msg)
	{
		try
		{
			WorkflowActivities.RemoveIdeaListLink(_context, _qlsProjectDelete.ProjectUID);
			return true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(2152605u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(2152606u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Monitorable, "[QUEUE] RemoveIdeatListLink failed on project {0}", _qlsProjectDelete.ProjectUID);
			return false;
		}
	}
}
