using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.PlannerSolutionCreate, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.PlannerSolutionDelete, QueueConstants.QueueID.ProjectQ)]
internal class ProcessPlannerSolutionMessages : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessPlannerSolutionMessages(IPlatformContext context)
	{
		_context = context;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		bool flag = false;
		PSErrorID errorNum = PSErrorID.GeneralInvalidOperation;
		try
		{
			switch (messageGroup.MessageType)
			{
			case QueueConstants.QueueMsgType.PlannerSolutionCreate:
				if (msg.MessageBody is PlannerSolutionMessage)
				{
					errorNum = PSErrorID.PlannerSolutionMessageCreateFailed;
					flag = ProcessPlannerSolutionCreateMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(1836677233u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.PlannerSolutionDelete:
				if (msg.MessageBody is PlannerSolutionMessage)
				{
					errorNum = PSErrorID.PlannerSolutionMessageDeleteFailed;
					flag = ProcessPlannerSolutionDeleteMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(1836677476u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
				}
				break;
			default:
				_context.Error.SendTraceTag(1836677482u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
			if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
			{
				_context.Error.AddGeneralErrorTag(1836677483u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "", errorNum, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.BlockOnFailurePolicy.ToString());
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1836677484u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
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

	private bool ProcessPlannerSolutionCreateMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool flag = false;
		bool bErrorIsFinal = false;
		PlannerSolutionMessage plannerSolutionMessage = null;
		try
		{
			_context.Error.SendTraceTag(1836677492u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "[QUEUE] {0}", "PlannerSolutionCreateMessage");
			plannerSolutionMessage = msg.MessageBody as PlannerSolutionMessage;
			Optimizer optimizer = new Optimizer(_context);
			flag = (plannerSolutionMessage.isTemporary ? optimizer.HandleCreateTemporaryPlannerSolution(plannerSolutionMessage.plannerSolutionDataSet, out bErrorIsFinal) : optimizer.HandleCreatePlannerSolution(plannerSolutionMessage.plannerSolutionDataSet, out var _, out bErrorIsFinal));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1836677493u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1836677494u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "[QUEUE] {0}", "PlannerSolutionCreateMessage failed");
		}
		if (!flag && bErrorIsFinal)
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
		}
		return flag;
	}

	private bool ProcessPlannerSolutionDeleteMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		PlannerSolutionMessage plannerSolutionMessage = null;
		try
		{
			_context.Error.SendTraceTag(1836677495u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "[QUEUE] {0}", "PlannerSolutionDeleteMessage");
			plannerSolutionMessage = msg.MessageBody as PlannerSolutionMessage;
			Optimizer optimizer = new Optimizer(_context);
			result = optimizer.HandleDeletePlannerSolution(plannerSolutionMessage.solutionUid);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1836677496u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1836677497u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "[QUEUE] {0}", "PlannerSolutionDeleteMessage failed");
		}
		return result;
	}
}
