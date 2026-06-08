using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.CreateWssSite, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.DeleteWssSite, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.UpdateProjectSitePath, QueueConstants.QueueID.ProjectQ)]
internal class ProcessCreateWssSiteMessages : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessCreateWssSiteMessages(IPlatformContext context)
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
			case QueueConstants.QueueMsgType.CreateWssSite:
				if (msg.MessageBody is CreateWssSiteMessage)
				{
					flag = ProcessCreateWssSiteMessage(msg, messageGroup, jobTicket, mContext);
					break;
				}
				_context.Error.SendTraceTag(947139706u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			case QueueConstants.QueueMsgType.DeleteWssSite:
				if (msg.MessageBody is DeleteWssSiteMessage)
				{
					flag = ProcessDeleteWssSiteMessage(msg, messageGroup, jobTicket, mContext);
					break;
				}
				_context.Error.SendTraceTag(947139888u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			case QueueConstants.QueueMsgType.UpdateProjectSitePath:
				if (msg.MessageBody is UpdateProjectSitePathMessage)
				{
					flag = ProcessUpdateProjectSitePathMessage(msg, messageGroup, jobTicket, mContext);
					break;
				}
				_context.Error.SendTraceTag(1651663920u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			default:
				_context.Error.SendTraceTag(947139890u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139891u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		switch (messageGroup.MessageType)
		{
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		switch (messageGroup.MessageType)
		{
		}
	}

	private bool ProcessCreateWssSiteMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		CreateWssSiteMessage createWssSiteMessage = null;
		try
		{
			_context.Error.SendTraceTag(947139892u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", "CreateWssSiteMessage");
			createWssSiteMessage = msg.MessageBody as CreateWssSiteMessage;
			Admin admin = new Admin(_context);
			bool flag2 = CheckWssSiteExists(createWssSiteMessage.ProjectUID);
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			if (serverEventManager == null)
			{
				ULS.SendTraceTag(947139893u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "ServerEventManager not found");
			}
			if (mContext == null)
			{
				ULS.SendTraceTag(947139894u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "MessageContext not found");
			}
			if (!flag2)
			{
				WssWorkspaceCreatingEventArgs e = serverEventManager.WssInterop.FireWssWorkspaceCreating(_context, new WssWorkspaceCreatingEventArgs(createWssSiteMessage.ProjectUID, Guid.Empty, createWssSiteMessage.WssURL, 0, string.Empty));
				if (e != null && e.Cancel)
				{
					if (mContext != null)
					{
						mContext.ReturnValue = QueueProcReturnType.CancelGroup;
						mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
					}
					return false;
				}
				if (_context.Error.HasErrors)
				{
					return false;
				}
				AdminProjectSiteAllocator adminProjectSiteAllocator = new AdminProjectSiteAllocator(_context);
				adminProjectSiteAllocator.EnsureProjectSiteExists(createWssSiteMessage.ProjectUID, Guid.Empty, createWssSiteMessage.WssURL, 0, string.Empty, createWssSiteMessage.ProjectSiteModeFeatureUID);
				flag = !_context.Error.HasErrors;
			}
			else if (createWssSiteMessage.IsFullPublish)
			{
				admin.SynchronizeMembershipForWssSite(createWssSiteMessage.ProjectUID);
				flag = true;
			}
			else
			{
				admin.UpdateMembershipForWssSite(createWssSiteMessage.ProjectUID, createWssSiteMessage.LastRevCounter);
				flag = true;
			}
			if (!flag)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
		}
		catch (Exception exception)
		{
			_context.Error.SendExceptionTag(947139895u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, exception, "[QUEUE] CreateWssSiteMessage failed on Project {0}", createWssSiteMessage.ProjectUID);
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
		return flag;
	}

	private bool ProcessDeleteWssSiteMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		DeleteWssSiteMessage deleteWssSiteMessage = null;
		try
		{
			_context.Error.SendTraceTag(947139897u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", "DeleteWssSiteMessage");
			deleteWssSiteMessage = msg.MessageBody as DeleteWssSiteMessage;
			Admin admin = new Admin(_context);
			admin.DeleteStaleWSSSite(deleteWssSiteMessage.WSTSServerUID, deleteWssSiteMessage.WSTSSubwebName);
			flag = !_context.Error.HasErrors;
			if (!flag)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947139937u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947139938u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", "DeleteWssSiteMessage failed on Project " + deleteWssSiteMessage.ProjectUID);
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		return flag;
	}

	private bool ProcessUpdateProjectSitePathMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		UpdateProjectSitePathMessage updateProjectSitePathMessage = null;
		try
		{
			_context.Error.SendTraceTag(1651663921u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", "UpdateProjectSitePathMessage");
			updateProjectSitePathMessage = msg.MessageBody as UpdateProjectSitePathMessage;
			Project project = new Project(_context);
			project.UpdateProjectWorkspaceAddress(updateProjectSitePathMessage.ProjectUID, updateProjectSitePathMessage.NewWebName, updateProjectSitePathMessage.NewWebAppUid, updateProjectSitePathMessage.SynchronizeSitePermissions);
			if (updateProjectSitePathMessage.UpdateContentTypes)
			{
				project.FixupContentTypes(updateProjectSitePathMessage.ProjectUID);
			}
			flag = !_context.Error.HasErrors;
			if (!flag)
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1651663922u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1651663923u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] {0}", "UpdateProjectSitePathMessage failed on Project " + updateProjectSitePathMessage.ProjectUID);
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		return flag;
	}

	private bool CheckWssSiteExists(Guid projectUID)
	{
		bool result = false;
		if (_context.Dal.Operational.Project.CheckProjectExists(projectUID))
		{
			Admin admin = new Admin(_context);
			ProjectWSSInfoDataSet projectWSSInfoDataSet = admin.ReadWssData(projectUID);
			if (projectWSSInfoDataSet != null && projectWSSInfoDataSet.ProjWssInfo.Rows.Count > 0)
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
}
