using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.WorkflowChangeWorkflow, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.WorkflowCommitNotify, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.WorkflowStartWorkflow, QueueConstants.QueueID.ProjectQ)]
internal class ProcessWorkflowMessage : ProcessMessageBase
{
	private const int WorkflowSleepBeforeRetry = 120;

	private IPlatformContext _context;

	public ProcessWorkflowMessage(IPlatformContext context)
	{
		_context = context;
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		QueueConstants.QueueMsgType messageType = messageGroup.MessageType;
		if (messageType == QueueConstants.QueueMsgType.WorkflowStartWorkflow && messageGroup.DuplicatesExist)
		{
			_context.Error.SendTraceTag(1718040174u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "[QUEUE] {0}", "Skipping duplicate WorkflowStartWorkflow message");
			mContext.ReturnValue = QueueProcReturnType.SkipGroup;
		}
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		PSErrorID errorNum = PSErrorID.GeneralInvalidOperation;
		try
		{
			switch (messageGroup.MessageType)
			{
			case QueueConstants.QueueMsgType.WorkflowStartWorkflow:
				if (msg.MessageBody is WorkflowStartWorkflowMessage)
				{
					errorNum = PSErrorID.WorkflowCannotStartWorkflow;
					flag = ProcessWorkflowStartMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
					_context.Error.SendTraceTag(1953132659u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.WorkflowChangeWorkflow:
				if (msg.MessageBody is WorkflowChangeWorkflowMessage)
				{
					errorNum = PSErrorID.WorkflowCannotChangeWorkflow;
					flag = ProcessWorkflowChangeWorkflowMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
					_context.Error.SendTraceTag(930772326u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
				}
				break;
			case QueueConstants.QueueMsgType.WorkflowCommitNotify:
				if (msg.MessageBody is ProjectCommitNotifyWorkflowMessage)
				{
					errorNum = PSErrorID.WorkflowCannotCommitNotify;
					flag = ProcessProjectCommitNotifyWorkflowMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
					_context.Error.SendTraceTag(1630745959u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
				}
				break;
			default:
				_context.Error.SendTraceTag(1953132660u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type:" + messageGroup.MessageType);
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
			if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
			{
				_context.Error.AddGeneralErrorTag(1953132661u, ULSCat.msoulscat_PS_PWAWorkflow, "", errorNum, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.BlockOnFailurePolicy.ToString());
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1953132662u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	private bool ProcessWorkflowStartMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		WorkflowStartWorkflowMessage workflowStartWorkflowMessage = null;
		try
		{
			_context.Error.SendTraceTag(1953132663u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessWorkflowStartMessage");
			workflowStartWorkflowMessage = msg.MessageBody as WorkflowStartWorkflowMessage;
			Workflow workflow = new Workflow(_context);
			Workflow.ServiceScope serviceScope = null;
			try
			{
				QueueProcReturnType queueProcReturnType = workflow.StartWorkflow(workflowStartWorkflowMessage.ProjectUid, workflowStartWorkflowMessage.EnterpriseProjectTypeUid, isNewProject: true, Guid.Empty, skipStage: false, Guid.Empty, workflowStartWorkflowMessage.OAuthToken);
				if (queueProcReturnType == QueueProcReturnType.Success)
				{
					result = true;
				}
				else
				{
					result = false;
					mContext.ReturnValue = queueProcReturnType;
				}
			}
			finally
			{
				serviceScope?.Dispose();
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1953132665u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[QUEUE] WorkflowStartWorkflow failed, Exception: {0}", ex);
		}
		return result;
	}

	private bool ProcessProjectCommitNotifyWorkflowMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		_context.Error.SendTraceTag(1630745960u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessProjectCommitNotifyWorkflowMessage");
		ProjectCommitNotifyWorkflowMessage message = msg.MessageBody as ProjectCommitNotifyWorkflowMessage;
		if (message != null)
		{
			CodeToRunElevated val = null;
			Workflow workflow = new Workflow(_context);
			if (workflow.CanRaiseEvent(message.ProjectUid, "OnProjectCommit", message.ProjectUid, out var isWorkflow, out var instanceUid))
			{
				if (isWorkflow)
				{
					using (new Workflow.ServiceScope(workflow, message.OAuthToken))
					{
						if (workflow.TryGetWorkflowServicesMessagingProvider(out var spwfMessagingProvider))
						{
							Dictionary<string, object> dictionary = new Dictionary<string, object>();
							spwfMessagingProvider.PublishEvent(message.ProjectUid, "OnProjectCommit", (IDictionary<string, object>)dictionary);
						}
					}
				}
				else
				{
					HttpContext current = HttpContext.Current;
					try
					{
						HttpContext.Current = null;
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								//IL_002a: Unknown result type (might be due to invalid IL or missing references)
								//IL_002f: Unknown result type (might be due to invalid IL or missing references)
								//IL_0035: Expected O, but got Unknown
								SPSite val2 = new SPSite(_context.Site.ID, _context.UrlZone);
								try
								{
									SPWeb val3 = val2.OpenWeb(_context.PWAWebId);
									try
									{
										if (val3 != null)
										{
											SPWorkflowExternalDataExchangeService.RaiseEvent(val3, ((SPMember)val3.CurrentUser).ID, instanceUid, typeof(IPSWorkflowServiceEvents), "OnProjectCommit", new object[1] { message.ProjectUid }, (SPWorkflowRunOptions)3);
										}
										else
										{
											_context.Error.SendTraceTag(1589526u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[QUEUE] ProjectCommitNotifyWorkflowMessage could not open PWA web to Raise OnProjectCommit event.");
										}
									}
									finally
									{
										((IDisposable)val3)?.Dispose();
									}
								}
								finally
								{
									((IDisposable)val2)?.Dispose();
								}
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
					}
					finally
					{
						HttpContext.Current = current;
					}
				}
			}
		}
		return true;
	}

	private bool ProcessWorkflowChangeWorkflowMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		WorkflowChangeWorkflowMessage workflowChangeWorkflowMessage = null;
		try
		{
			_context.Error.SendTraceTag(930772327u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessWorkflowChangeWorkflowMessage");
			workflowChangeWorkflowMessage = msg.MessageBody as WorkflowChangeWorkflowMessage;
			Workflow workflow = new Workflow(_context);
			using (new Workflow.ServiceScope(workflow, workflowChangeWorkflowMessage.OAuthToken))
			{
				QueueProcReturnType queueProcReturnType = workflow.ChangeWorkflow(workflowChangeWorkflowMessage.ProjectUid, workflowChangeWorkflowMessage.EnterpriseProjectTypeUid, workflowChangeWorkflowMessage.SkipToCurrentStage, workflowChangeWorkflowMessage.StageUid);
				if (queueProcReturnType == QueueProcReturnType.Success)
				{
					result = true;
				}
				else
				{
					result = false;
					mContext.ReturnValue = queueProcReturnType;
				}
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(930772329u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[QUEUE] WorkflowChangeWorkflowMessage failed, Exception: {0}", ex);
		}
		return result;
	}
}
