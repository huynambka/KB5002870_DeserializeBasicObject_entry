using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.RulesProcessAll, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.RulesProcessAllAutoForManager, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.RulesProcessAllForManager, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.RulesProcessSingleForManager, QueueConstants.QueueID.ProjectQ)]
internal class RulesMessageHandler : ProcessMessageBase
{
	private IPlatformContext _context;

	public RulesMessageHandler(IPlatformContext context)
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
			case QueueConstants.QueueMsgType.RulesProcessAll:
				if (msg.MessageBody is RulesMessage msg4)
				{
					flag = ProcessAllRules(msg4, mContext);
				}
				else
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.RulesProcessAllForManager:
				if (msg.MessageBody is RulesMessage msg3)
				{
					flag = ProcessAllRulesForManager(msg3, mContext);
				}
				else
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.RulesProcessSingleForManager:
				if (msg.MessageBody is RulesMessage msg5)
				{
					flag = ProcessSingleRuleForManager(msg5, mContext);
				}
				else
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.RulesProcessAllAutoForManager:
				if (msg.MessageBody is RulesMessage msg2)
				{
					flag = ProcessAllAutoRulesForManager(msg2, mContext);
				}
				else
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			default:
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947153201u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	private static bool ProcessAllRules(RulesMessage msg, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		return true;
	}

	private bool ProcessAllRulesForManager(RulesMessage msg, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			RulesDataSet rulesDataSet = _context.Dal.Operational.Rules.ReadRulesForMgr(msg.Manager);
			if (FirePreProcessEvent(rulesDataSet))
			{
				StatusTransactionDataSet approvals = StatusApprovalMessageHandler.ReadTransactionsForManager(_context, msg.Manager, StatusTransactionState.Submitted);
				RulesProcessor rulesProcessor = new RulesProcessor(_context, msg.Manager);
				rulesProcessor.ProcessRules(rulesDataSet, approvals);
				FirePostProcessEvent(rulesDataSet);
			}
			else
			{
				mContext.ReturnValue = QueueProcReturnType.CancelGroup;
				mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947153202u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947153203u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessAllRulesForManager Failed");
		}
		return result;
	}

	private bool ProcessSingleRuleForManager(RulesMessage msg, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			RulesDataSet rulesDataSet = _context.Dal.Operational.Rules.ReadSingleRuleForMgr(msg.Manager, msg.Rule);
			if (rulesDataSet.Rules.Rows.Count != 1)
			{
				_context.Error.AddGeneralErrorTag(880424754u, ULSCat.msoulscat_PS_ProjectServerGeneral, "An attempt is being made to read a rule that does not belong to the user.", PSErrorID.GeneralSecurityAccessDenied);
			}
			else
			{
				if (FirePreProcessEvent(rulesDataSet))
				{
					StatusTransactionDataSet approvals = StatusApprovalMessageHandler.ReadTransactionsForManager(_context, msg.Manager, StatusTransactionState.Submitted);
					RulesProcessor rulesProcessor = new RulesProcessor(_context, msg.Manager);
					rulesProcessor.ProcessSingleRule(rulesDataSet, approvals);
					FirePostProcessEvent(rulesDataSet);
				}
				else
				{
					mContext.ReturnValue = QueueProcReturnType.CancelGroup;
					mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
				}
				result = true;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947153204u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947153205u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessSingleRuleForManager Failed");
		}
		return result;
	}

	private bool ProcessAllAutoRulesForManager(RulesMessage msg, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		try
		{
			_context.Error.SendTraceTag(7910427u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Getting rules for manager: {0}", msg.Manager);
			RulesDataSet rulesDataSet = _context.Dal.Operational.Rules.ReadAutoRulesForMgr(msg.Manager);
			if (FirePreProcessEvent(rulesDataSet))
			{
				StatusTransactionDataSet statusTransactionDataSet = StatusApprovalMessageHandler.ReadTransactionsForManager(_context, msg.Manager, StatusTransactionState.Submitted);
				_context.Error.SendTraceTag(7910428u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Found {0} transactions for manager: {1}", statusTransactionDataSet.StatusTransactions.Count, msg.Manager);
				RulesProcessor rulesProcessor = new RulesProcessor(_context, msg.Manager);
				rulesProcessor.ProcessRules(rulesDataSet, statusTransactionDataSet);
				FirePostProcessEvent(rulesDataSet);
			}
			else
			{
				mContext.ReturnValue = QueueProcReturnType.CancelGroup;
				mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
			}
			result = true;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947153206u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(947153207u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[QUEUE] {0}", "ProcessAllAutoRulesForManager Failed");
		}
		return result;
	}

	private bool FirePreProcessEvent(RulesDataSet ds)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		RulesPreProcessEventArgs e = new RulesPreProcessEventArgs(ds);
		e = serverEventManager.Rules.FireProcessing(_context, e);
		if (e == null)
		{
			return true;
		}
		return !e.Cancel;
	}

	private void FirePostProcessEvent(RulesDataSet ds)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		RulesPostProcessEventArgs e = new RulesPostProcessEventArgs(ds);
		serverEventManager.Rules.FireProcessed(_context, e);
	}
}
