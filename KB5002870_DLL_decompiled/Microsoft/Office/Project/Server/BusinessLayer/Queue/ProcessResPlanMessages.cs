using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ResourcePlanCheckIn, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ResourcePlanDelete, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ResourcePlanMigrate, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.ResourcePlanSave, QueueConstants.QueueID.ProjectQ)]
internal class ProcessResPlanMessages : ProcessMessageBase
{
	private IPlatformContext _context;

	private Guid _projectUID;

	public ProcessResPlanMessages(IPlatformContext context)
	{
		_context = context;
		_projectUID = Guid.Empty;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		PSErrorID errorNum = PSErrorID.GeneralInvalidOperation;
		try
		{
			switch (messageGroup.MessageType)
			{
			case QueueConstants.QueueMsgType.ResourcePlanSave:
				if (msg.MessageBody is ResourcePlanSaveMessage)
				{
					errorNum = PSErrorID.ResourcePlanSaveFailure;
					flag = ProcessResourcePlanSaveMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(929575033u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.ResourcePlanCheckIn:
				if (msg.MessageBody is ResourcePlanCheckInMessage)
				{
					errorNum = PSErrorID.ResourcePlanCheckinFailure;
					flag = ProcessResourcePlanCheckInMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(929575034u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.ResourcePlanDelete:
				if (msg.MessageBody is ResourcePlanDeleteMessage)
				{
					errorNum = PSErrorID.ResourcePlanDeleteFailure;
					flag = ProcessResourcePlanDeleteMessage(msg, messageGroup, jobTicket, mContext);
				}
				else if (msg.MessageBody is UpdateSRAMessage)
				{
					errorNum = PSErrorID.ResourcePlanDeleteFailure;
					flag = ProcessUpdateSRAMessage(mContext);
				}
				else
				{
					_context.Error.SendTraceTag(929575216u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.ResourcePlanMigrate:
				if (msg.MessageBody is ResourcePlanMigrateMessage)
				{
					errorNum = PSErrorID.ResourcePlanMigrateFailure;
					flag = ProcessResourcePlanMigrateMessage(msg, mContext);
				}
				else if (msg.MessageBody is UpdateSRAMessage)
				{
					errorNum = PSErrorID.ResourcePlanMigrateFailure;
					flag = ProcessUpdateSRAMessage(mContext);
				}
				else
				{
					_context.Error.SendTraceTag(7373136u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			default:
				_context.Error.SendTraceTag(929575217u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
			if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
			{
				_context.Error.AddGeneralErrorTag(959788146u, ULSCat.msoulscat_PS_ProjectOperations, "", errorNum, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.BlockOnFailurePolicy.ToString());
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(929575218u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		switch (messageGroup.MessageType)
		{
		case QueueConstants.QueueMsgType.ResourcePlanCheckIn:
		case QueueConstants.QueueMsgType.ResourcePlanDelete:
		case QueueConstants.QueueMsgType.ResourcePlanPublish:
		case QueueConstants.QueueMsgType.ResourcePlanSave:
			return;
		}
		_ = 132;
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		switch (messageGroup.MessageType)
		{
		case QueueConstants.QueueMsgType.ResourcePlanCheckIn:
		case QueueConstants.QueueMsgType.ResourcePlanDelete:
		case QueueConstants.QueueMsgType.ResourcePlanPublish:
		case QueueConstants.QueueMsgType.ResourcePlanSave:
			return;
		}
		_ = 132;
	}

	private bool ProcessResourcePlanSaveMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		ResourcePlanSaveMessage resourcePlanSaveMessage = null;
		try
		{
			_context.Error.SendTraceTag(929575219u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ResourcePlanSaveMessage");
			resourcePlanSaveMessage = msg.MessageBody as ResourcePlanSaveMessage;
			ResourcePlan resourcePlan = new ResourcePlan(_context);
			result = resourcePlan.HandleModifyResourcePlan(resourcePlanSaveMessage.projectUid, resourcePlanSaveMessage.resourcePlanDataSet, resourcePlanSaveMessage.timephasedFTE, resourcePlanSaveMessage.autoCheckin);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(929575220u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(929575221u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ResourcePlanSaveMessage failed");
		}
		return result;
	}

	private bool ProcessResourcePlanCheckInMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		ResourcePlanCheckInMessage resourcePlanCheckInMessage = null;
		try
		{
			_context.Error.SendTraceTag(929575222u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ResourcePlanCheckInMessage");
			resourcePlanCheckInMessage = msg.MessageBody as ResourcePlanCheckInMessage;
			ResourcePlan resourcePlan = new ResourcePlan(_context);
			result = resourcePlan.HandleCheckinResourcePlan(resourcePlanCheckInMessage.projectUid, resourcePlanCheckInMessage.force);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(929575223u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(929575224u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ResourcePlanCheckInMessage failed");
		}
		return result;
	}

	private bool ProcessResourcePlanDeleteMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		ResourcePlanDeleteMessage resourcePlanDeleteMessage = null;
		try
		{
			_context.Error.SendTraceTag(929575225u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ResourcePlanDeleteMessage");
			resourcePlanDeleteMessage = msg.MessageBody as ResourcePlanDeleteMessage;
			ResourcePlan resourcePlan = new ResourcePlan(_context);
			_projectUID = resourcePlanDeleteMessage.projectUid;
			result = resourcePlan.HandleDeleteResourcePlan(_projectUID);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(929575265u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(929575266u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "ResourcePlanDeleteMessage failed");
		}
		return result;
	}

	private bool ProcessUpdateSRAMessage(MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(959788147u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0} for PROJ:{1}", "UpdateSRAMessage", _projectUID);
			SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.PublishedStore);
			result = svrDataEditSRA.ExecuteUpdateSRA(_projectUID, fDelete: false);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(959788148u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(959788149u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] UpdateSRAMessage failed on resource plan for project {0}", _projectUID);
		}
		return result;
	}

	private bool ProcessResourcePlanMigrateMessage(Message msg, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(7373137u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0} for PROJ:{1}", "ResourcePlanMigrateMessage", _projectUID);
			Engagement engagement = new Engagement(_context);
			ResourcePlanMigrateMessage resourcePlanMigrateMessage = (ResourcePlanMigrateMessage)msg.MessageBody;
			result = engagement.MigrateResourcePlan(resourcePlanMigrateMessage.ProjectUid, resourcePlanMigrateMessage.ResourcePlanDataSet);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(7373138u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(7373139u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] ResourcePlanMigrateMessage failed on resource plan for project {0}", _projectUID);
		}
		return result;
	}
}
