using System;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectQueueDispatch
{
	private static void CheckForSaveError(ProjectMain project, ServerEventManager sem, ProjectDataSet dataset)
	{
		if (project.Context.Error.HasErrors)
		{
			GetProjectNameAndGuid(dataset, out var projectName, out var projectGuid);
			FireSaveFailedEvent(project.Context, sem, projectName, projectGuid);
		}
	}

	private static void DontBlockOnErrorID(MessageContext mContext, IPSError error, PSErrorID errorID)
	{
		if (error.Count == 1 && error.LastError == errorID)
		{
			mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		}
	}

	private void HandleProjectCreateMessage(MessageContext mContext, ProjectMain project, ServerEventManager sem, object messageBody)
	{
		ProjectCreateMessage projectCreateMessage = (ProjectCreateMessage)messageBody;
		ProjectDataSet projectDataSet = projectCreateMessage.ProjectDataSet;
		GetProjectNameAndGuid(projectDataSet, out var projectName, out var projectGuid);
		if (Guid.Empty == projectGuid)
		{
			projectGuid = projectCreateMessage.projectUid;
		}
		if (Flighting.IsFlightEnabled(project.Context, ExpFeatureId.ProjectServer_ScheduleWithPCS))
		{
			string formatStr = string.Format(CultureInfo.InvariantCulture, "ProjectCreateMessage is not expected when ProjectServer_ScheduleWithPCS is turned. ProjectUid={0}", new object[1] { projectGuid });
			project.Context.SendTraceTag(17077144u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, formatStr);
		}
		if (FireCreatingEvent(project.Context, mContext, sem, projectName, projectGuid, projectDataSet))
		{
			ProjectMain.QuickDeleteProject(project.Context, projectCreateMessage.projectUid);
			project.Context.Error.SendTraceTag(947091826u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "FireCreatingEvent failure; ProjectCreate aborted");
			return;
		}
		HandleProject(mContext, project, sem, projectDataSet, projectCreateMessage.projectUid, ProjectMain.SSPCalcMode.FullCalc, projectCreateMessage.userUid, projectCreateMessage.UserName, isNew: true, addColumns: true, projectCreateMessage.allowEnterpriseResources, projectCreateMessage.TemplateUid, ProjectMain.ProjectLocks.New, Guid.Empty);
		if (!project.Context.Error.HasErrors)
		{
			FireCreatedEvent(project.Context, sem, projectName, projectGuid);
		}
	}

	private void HandleProjectAddToMessage(MessageContext mContext, ProjectMain project, ServerEventManager sem, ProjectAddToMessage projectAddToMessage, QueueConstants.QueueMsgType msgType)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HandleProjectAddToMessage", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			Guid sessionUid = Guid.Empty;
			ProjectDataSet projectDataSet = projectAddToMessage.ProjectDataSet;
			ProjectDataSet projectDataSetForEvent = projectAddToMessage.ProjectDataSetForEvent;
			ProjectMain.ProjectLocks projectLock = ProjectMain.ProjectLocks.None;
			GetProjectNameAndGuid(projectDataSet, out var projectName, out var projectGuid);
			ProjectMain.SSPCalcMode calcMode = ProjectMain.SSPCalcMode.FullCalc;
			if (Guid.Empty == projectGuid)
			{
				projectGuid = projectAddToMessage.ProjectUid;
			}
			if (string.IsNullOrEmpty(projectName))
			{
				projectName = projectAddToMessage.ProjectName;
			}
			if (projectAddToMessage.DeleteOnError)
			{
				projectLock = ProjectMain.ProjectLocks.StubCreated;
			}
			if (projectAddToMessage is ProjectAddToWithPCSMessage)
			{
				sessionUid = ((ProjectAddToWithPCSMessage)projectAddToMessage).SessionUid;
			}
			else if (projectAddToMessage is ProjectAddToForTemplateMessage)
			{
				calcMode = ProjectMain.SSPCalcMode.NoCalc;
			}
			else if (Flighting.IsFlightEnabled(project.Context, ExpFeatureId.ProjectServer_ScheduleWithPCS))
			{
				project.Context.SendTraceTag(17077145u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "ProjectServer_ScheduleWithPCS is turned on but ProjectAddToMessage is used. ProjectUid={0}", projectGuid);
			}
			if (projectAddToMessage.DeleteOnError)
			{
				bool flag = false;
				if ((msgType != QueueConstants.QueueMsgType.ProjectCreate) ? FireAddingEvent(project.Context, mContext, sem, projectName, projectGuid, projectDataSet) : FireCreatingEvent(project.Context, mContext, sem, projectName, projectGuid, projectDataSetForEvent))
				{
					ProjectMain.QuickDeleteProject(project.Context, projectAddToMessage.ProjectUid);
					return;
				}
			}
			else if (FireUpdatingEvent(project.Context, mContext, sem, projectName, projectGuid, projectDataSetForEvent))
			{
				return;
			}
			HandleProject(mContext, project, sem, projectDataSet, projectAddToMessage.ProjectUid, calcMode, Guid.Empty, string.Empty, isNew: true, addColumns: true, projectAddToMessage.AllowEnterpriseResources, projectAddToMessage.TemplateUid, projectLock, sessionUid);
			if (project.Context.Error.HasErrors)
			{
				if (projectAddToMessage.DeleteOnError)
				{
					ProjectMain.QuickDeleteProject(project.Context, projectAddToMessage.ProjectUid);
				}
			}
			else if (projectAddToMessage.DeleteOnError)
			{
				if (msgType == QueueConstants.QueueMsgType.ProjectCreate)
				{
					FireCreatedEvent(project.Context, sem, projectName, projectGuid);
				}
				else
				{
					FireAddedEvent(project.Context, sem, projectName, projectGuid, projectDataSet);
				}
			}
			else
			{
				FireUpdatedEvent(project.Context, sem, projectName, projectGuid, projectDataSetForEvent);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void HandleProjectUpdateMessage(MessageContext mContext, ProjectMain project, ServerEventManager sem, ProjectUpdateMessage projectUpdateMessage)
	{
		Guid sessionUid = Guid.Empty;
		ProjectDataSet projectDataSet = projectUpdateMessage.ProjectDataSet;
		GetProjectNameAndGuid(projectDataSet, out var projectName, out var projectGuid);
		if (Guid.Empty == projectGuid)
		{
			projectGuid = projectUpdateMessage.ProjectUid;
		}
		if (projectUpdateMessage is ProjectUpdateWithPCSMessage)
		{
			sessionUid = ((ProjectUpdateWithPCSMessage)projectUpdateMessage).SessionUid;
		}
		if (!FireUpdatingEvent(project.Context, mContext, sem, projectName, projectGuid, projectDataSet))
		{
			ProjectMain.SSPCalcMode calcMode = projectUpdateMessage.CalcMode;
			HandleProject(mContext, project, sem, projectDataSet, projectUpdateMessage.ProjectUid, calcMode, Guid.Empty, string.Empty, isNew: false, addColumns: true, bAllowNewEnterpriseResources: false, Guid.Empty, ProjectMain.ProjectLocks.None, sessionUid);
			if (!project.Context.Error.HasErrors)
			{
				FireUpdatedEvent(project.Context, sem, projectName, projectGuid, projectDataSet);
			}
		}
	}

	internal void HandleProject(MessageContext mContext, ProjectMain project, ServerEventManager sem, ProjectDataSet dataset, Guid projectUid, ProjectMain.SSPCalcMode calcMode, Guid userUid, string userName, bool isNew, bool addColumns, bool bAllowNewEnterpriseResources, Guid templateUid, ProjectMain.ProjectLocks projectLock, Guid sessionUid)
	{
		if (!project.HandleProject(dataset, projectUid, calcMode, userUid, userName, isNew, addColumns, projectLock, fCheckReadOnly: true, fCheckProtectedActuals: true, bAllowNewEnterpriseResources, fOptIndexRecalced: false, templateUid, sessionUid) && isNew && projectUid != Guid.Empty && !project.Context.Dal.Working.Project.CheckProjectExists(projectUid))
		{
			project.Context.Dal.Operational.Security.RemoveProjectFromOwnersTable(projectUid);
		}
		CheckForSaveError(project, sem, dataset);
		if (project.Context.Error.HasErrors)
		{
			DontBlockOnErrorID(mContext, project.Context.Error, PSErrorID.CICONotCheckedOut);
		}
	}

	internal void HandleProject2(MessageContext mContext, ProjectMain project, ServerEventManager sem, ProjectDataSet dataset, Guid projectUid, Guid sessionUid)
	{
		project.HandleProject2(mContext, dataset, projectUid, sessionUid);
		CheckForSaveError(project, sem, dataset);
		if (project.Context.Error.HasErrors)
		{
			DontBlockOnErrorID(mContext, project.Context.Error, PSErrorID.CICONotCheckedOut);
		}
	}

	internal void InternalDispatchMessage(IPlatformContext context, Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		using ProjectMain projectMain = new ProjectMain(context);
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(projectMain.Context);
		if (serverEventManager == null)
		{
			context.Error.SendTraceTag(947091824u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "ServerEventManager not found");
		}
		if (mContext == null)
		{
			projectMain.Context.Error.SendTraceTag(947091825u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "MessageContext not found");
		}
		object messageBody = msg.MessageBody;
		if (mContext != null)
		{
			mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		}
		if (msg.MessageBody is FailIfNotCheckedOutMessage)
		{
			FailIfNotCheckedOutMessage failIfNotCheckedOutMessage = msg.MessageBody as FailIfNotCheckedOutMessage;
			MessageUtils messageUtils = new MessageUtils(context);
			messageUtils.FailIfNotCheckedOut(msg, messageGroup, jobTicket, mContext, failIfNotCheckedOutMessage.ProjectUID, failIfNotCheckedOutMessage.ResourceUID, failIfNotCheckedOutMessage.SessionUID, failIfNotCheckedOutMessage.IgnoreUser, failIfNotCheckedOutMessage.IgnoreSession);
			return;
		}
		try
		{
			switch (messageGroup.MessageType)
			{
			case QueueConstants.QueueMsgType.ProjectCreate:
				if (messageBody is ProjectCreateMessage)
				{
					HandleProjectCreateMessage(mContext, projectMain, serverEventManager, messageBody);
					break;
				}
				if (messageBody is ProjectAddToMessage)
				{
					HandleProjectAddToMessage(mContext, projectMain, serverEventManager, (ProjectAddToMessage)messageBody, messageGroup.MessageType);
					break;
				}
				projectMain.Context.Error.SendTraceTag(947091827u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Invalid ProjectCreate Message Type: " + msg.BodyType.ToString());
				if (mContext != null)
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.ProjectUpdate:
				if (messageBody is ProjectAddToMessage)
				{
					HandleProjectAddToMessage(mContext, projectMain, serverEventManager, (ProjectAddToMessage)messageBody, messageGroup.MessageType);
				}
				else if (messageBody is ProjectUpdateMessage)
				{
					HandleProjectUpdateMessage(mContext, projectMain, serverEventManager, (ProjectUpdateMessage)messageBody);
				}
				else if (messageBody is ProjectUpdate2Message)
				{
					ProjectUpdate2Message projectUpdate2Message = (ProjectUpdate2Message)messageBody;
					HandleProject2(mContext, projectMain, serverEventManager, projectUpdate2Message.ProjectDataSet, projectUpdate2Message.ProjectUid, projectUpdate2Message.SessionUid);
				}
				else if (messageBody is ProjectDeleteFromMessage)
				{
					ProjectDeleteFromMessage projectDeleteFromMessage = (ProjectDeleteFromMessage)messageBody;
					string empty = string.Empty;
					Guid projectUid2 = projectDeleteFromMessage.projectUid;
					Guid[] projectEntityIDs = projectDeleteFromMessage.ProjectEntityIDs;
					if (!FireEntitiesDeleting(projectMain.Context, mContext, serverEventManager, empty, projectUid2, projectEntityIDs))
					{
						projectMain.HandleDeleteFromProject(projectUid2, projectEntityIDs);
						if (!projectMain.Context.Error.HasErrors)
						{
							FireEntitiesDeleted(projectMain.Context, serverEventManager, empty, projectUid2, projectEntityIDs);
						}
						else
						{
							DontBlockOnErrorID(mContext, projectMain.Context.Error, PSErrorID.ProjectCannotDelete);
						}
					}
				}
				else
				{
					projectMain.Context.Error.SendTraceTag(947091828u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Invalid ProjectUpdate Message Type: " + msg.BodyType.ToString());
					if (mContext != null)
					{
						mContext.ReturnValue = QueueProcReturnType.AbortGroup;
					}
				}
				break;
			case QueueConstants.QueueMsgType.ProjectRename:
				if (messageBody is ProjectRenameMessage)
				{
					ProjectRenameMessage projectRenameMessage = (ProjectRenameMessage)messageBody;
					projectMain.HandleRenameProject(projectRenameMessage.ProjectDataSet, projectRenameMessage.sessionUid, projectRenameMessage.projectUid);
					if (projectMain.Context.Error.HasErrors)
					{
						DontBlockOnErrorID(mContext, projectMain.Context.Error, PSErrorID.CICONotCheckedOut);
					}
				}
				else
				{
					projectMain.Context.Error.SendTraceTag(947091829u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Invalid ProjectRename Message Type: " + msg.BodyType.ToString());
					if (mContext != null)
					{
						mContext.ReturnValue = QueueProcReturnType.AbortGroup;
					}
				}
				break;
			case QueueConstants.QueueMsgType.ProjectUpdateTeam:
				if (messageBody is ProjectUpdateTeamMessage)
				{
					Guid sessionUid = Guid.Empty;
					ProjectUpdateTeamMessage projectUpdateTeamMessage = (ProjectUpdateTeamMessage)messageBody;
					if (messageBody is ProjectUpdateTeamWithPCSMessage)
					{
						sessionUid = ((ProjectUpdateTeamWithPCSMessage)messageBody).SessionUid;
					}
					using ProjectTeam projectTeam = new ProjectTeam(projectMain);
					projectTeam.HandleUpdateProjectTeam(projectUpdateTeamMessage.projectUid, sessionUid, projectUpdateTeamMessage.ProjectTeamDataSet);
					if (projectMain.Context.Error.HasErrors)
					{
						DontBlockOnErrorID(mContext, projectMain.Context.Error, PSErrorID.CICONotCheckedOut);
					}
					break;
				}
				projectMain.Context.Error.SendTraceTag(947091830u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Invalid ProjectUpdateTeam Message Type: " + msg.BodyType.ToString());
				if (mContext != null)
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.ProjectDelete:
				if (messageBody is ProjectDeleteMessage)
				{
					ProjectDeleteMessage projectDeleteMessage = (ProjectDeleteMessage)messageBody;
					DAL dal = context.Dal;
					Guid projectUid = projectDeleteMessage.projectUid;
					DataSet projectNameFromProjectUid = dal.Working.Project.GetProjectNameFromProjectUid(projectUid);
					if (serverEventManager != null)
					{
						ProjectPreEventArgs e = new ProjectPreEventArgs();
						e.ProjectGuid = projectUid;
						e.IsWorkingStore = true;
						if (projectNameFromProjectUid != null && projectNameFromProjectUid.Tables[0].Rows.Count > 0)
						{
							e.ProjectName = (string)projectNameFromProjectUid.Tables[0].Rows[0]["PROJ_NAME"];
						}
						e = serverEventManager.Project.FireDeleting(projectMain.Context, e);
						if (e != null && e.Cancel)
						{
							if (mContext != null)
							{
								mContext.ReturnValue = QueueProcReturnType.CancelGroup;
								mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
							}
							break;
						}
						if (projectMain.Context.Error.HasErrors)
						{
							break;
						}
					}
					projectMain.HandleDeleteProject(projectUid);
					if (serverEventManager != null)
					{
						ProjectPostEventArgs e2 = new ProjectPostEventArgs();
						e2.ProjectGuid = projectUid;
						if (projectNameFromProjectUid != null && projectNameFromProjectUid.Tables[0].Rows.Count > 0)
						{
							e2.ProjectName = (string)projectNameFromProjectUid.Tables[0].Rows[0]["PROJ_NAME"];
						}
						serverEventManager.Project.FireDeleted(projectMain.Context, e2);
					}
				}
				else
				{
					projectMain.Context.Error.SendTraceTag(947091831u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Invalid ProjectDelete Message Type: " + msg.BodyType.ToString());
					if (mContext != null)
					{
						mContext.ReturnValue = QueueProcReturnType.AbortGroup;
					}
				}
				break;
			default:
				projectMain.Context.Error.SendTraceTag(947091832u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Invalid Message Type");
				if (mContext != null)
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			if (mContext != null)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
			context.Error.AddGeneralErrorTag(913060969u, ULSCat.msoulscat_PS_ProjectOperations, PSErrorID.GeneralQueueException.ToString(), PSErrorID.GeneralQueueException, msg.MessageId, ex);
		}
	}

	public void DispatchMessage(IPlatformContext context, Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		InternalDispatchMessage(context, msg, messageGroup, jobTicket, mContext);
	}

	private static bool FireCreatingEvent(IPlatformContext context, MessageContext mContext, ServerEventManager sem, string projectName, Guid projectGuid, ProjectDataSet projectDataSet)
	{
		if (sem == null || sem.Project == null || mContext == null || context == null)
		{
			return false;
		}
		ProjectPreEventArgs e = new ProjectPreEventArgs();
		e.ProjectName = projectName;
		e.ProjectGuid = projectGuid;
		e.IsWorkingStore = true;
		e.ProjectDataSet = projectDataSet;
		e = sem.Project.FireCreating(context, e);
		if (e != null && e.Cancel)
		{
			mContext.ReturnValue = QueueProcReturnType.CancelGroup;
			mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
			return true;
		}
		if (context.Error.HasErrors)
		{
			return true;
		}
		return false;
	}

	private static void FireCreatedEvent(IPlatformContext context, ServerEventManager sem, string projectName, Guid projectGuid)
	{
		if (sem != null)
		{
			ProjectPostEventArgs e = new ProjectPostEventArgs();
			e.ProjectName = projectName;
			e.ProjectGuid = projectGuid;
			sem.Project.FireCreated(context, e);
		}
	}

	private static bool FireUpdatingEvent(IPlatformContext context, MessageContext mContext, ServerEventManager sem, string projectName, Guid projectGuid, ProjectDataSet projectDataSet)
	{
		if (sem == null || sem.Project == null || mContext == null || context == null)
		{
			return false;
		}
		ProjectPreEventArgs e = new ProjectPreEventArgs();
		e.ProjectName = projectName;
		e.ProjectGuid = projectGuid;
		e.ProjectDataSet = projectDataSet;
		e = sem.Project.FireUpdating(context, e);
		if (e != null && e.Cancel)
		{
			mContext.ReturnValue = QueueProcReturnType.CancelGroup;
			mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
			return true;
		}
		if (context.Error.HasErrors)
		{
			return true;
		}
		return false;
	}

	private static void FireUpdatedEvent(IPlatformContext context, ServerEventManager sem, string projectName, Guid projectGuid, ProjectDataSet projectDataSet)
	{
		if (sem != null)
		{
			ProjectPostUpdatedEventArgs e = new ProjectPostUpdatedEventArgs();
			e.ProjectName = projectName;
			e.ProjectGuid = projectGuid;
			e.ProjectDataSet = projectDataSet;
			sem.Project.FireUpdated(context, e);
		}
	}

	private static bool FireAddingEvent(IPlatformContext context, MessageContext mContext, ServerEventManager sem, string projectName, Guid projectGuid, ProjectDataSet projectDataSet)
	{
		if (sem == null || sem.Project == null || mContext == null || context == null)
		{
			return false;
		}
		ProjectPreEventArgs e = new ProjectPreEventArgs();
		e.ProjectName = projectName;
		e.ProjectGuid = projectGuid;
		e.ProjectDataSet = projectDataSet;
		e = sem.Project.FireAdding(context, e);
		if (e != null && e.Cancel)
		{
			mContext.ReturnValue = QueueProcReturnType.CancelGroup;
			mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
			return true;
		}
		if (context.Error.HasErrors)
		{
			return true;
		}
		return false;
	}

	private static void FireAddedEvent(IPlatformContext context, ServerEventManager sem, string projectName, Guid projectGuid, ProjectDataSet projectDataSet)
	{
		if (sem != null)
		{
			ProjectPostUpdatedEventArgs e = new ProjectPostUpdatedEventArgs();
			e.ProjectName = projectName;
			e.ProjectGuid = projectGuid;
			e.ProjectDataSet = projectDataSet;
			sem.Project.FireAdded(context, e);
		}
	}

	private static bool FireEntitiesDeleting(IPlatformContext context, MessageContext mContext, ServerEventManager sem, string projectName, Guid projectGuid, Guid[] entities)
	{
		if (sem == null || sem.Project == null || mContext == null || context == null)
		{
			return false;
		}
		ProjectPreEntitiesDeletingEventArgs e = new ProjectPreEntitiesDeletingEventArgs();
		e.ProjectName = projectName;
		e.ProjectGuid = projectGuid;
		e.Entities = entities;
		e = sem.Project.FireEntitiesDeleting(context, e);
		if (e != null && e.Cancel)
		{
			mContext.ReturnValue = QueueProcReturnType.CancelGroup;
			mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
			return true;
		}
		if (context.Error.HasErrors)
		{
			return true;
		}
		return false;
	}

	private static void FireEntitiesDeleted(IPlatformContext context, ServerEventManager sem, string projectName, Guid projectGuid, Guid[] entities)
	{
		if (sem != null)
		{
			ProjectPostEntitiesDeletedEventArgs e = new ProjectPostEntitiesDeletedEventArgs();
			e.ProjectName = projectName;
			e.ProjectGuid = projectGuid;
			e.Entities = entities;
			sem.Project.FireEntitiesDeleted(context, e);
		}
	}

	private static void FireSaveFailedEvent(IPlatformContext context, ServerEventManager sem, string projectName, Guid projectGuid)
	{
		if (sem != null)
		{
			ProjectPostEventArgs e = new ProjectPostEventArgs();
			e.ProjectName = projectName;
			e.ProjectGuid = projectGuid;
			sem.Project.FireSaveFailed(context, e);
		}
	}

	private static void GetProjectNameAndGuid(ProjectDataSet dataset, out string projectName, out Guid projectGuid)
	{
		projectName = string.Empty;
		projectGuid = Guid.Empty;
		ProjectDataSet.ProjectDataTable project = dataset.Project;
		if (project.Rows.Count > 0)
		{
			projectGuid = project[0].PROJ_UID;
			if (!project[0].IsPROJ_NAMENull())
			{
				projectName = project[0].PROJ_NAME;
			}
		}
	}
}
