using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.OptimizerSolutionCreate, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.OptimizerSolutionDelete, QueueConstants.QueueID.ProjectQ)]
internal class ProcessOptimizerSolutionMessage : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessOptimizerSolutionMessage(IPlatformContext context)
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
			case QueueConstants.QueueMsgType.OptimizerSolutionCreate:
				if (msg.MessageBody is OptimizerSolutionCreateMessage)
				{
					errorNum = PSErrorID.OptimizerSolutionCreateMessageFailed;
					flag = ProcessOptimizerSolutionCreateMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(1886022245u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.OptimizerSolutionDelete:
				if (msg.MessageBody is OptimizerSolutionDeleteMessage)
				{
					errorNum = PSErrorID.OptimizerSolutionDeleteMessageFailed;
					flag = ProcessOptimizerSolutionDeleteMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(1886022247u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			default:
				_context.Error.SendTraceTag(1886022248u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type:" + messageGroup.MessageType);
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
			if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
			{
				_context.Error.AddGeneralErrorTag(1886022249u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "", errorNum, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.BlockOnFailurePolicy.ToString());
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1886022250u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	private bool ProcessOptimizerSolutionCreateMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		OptimizerSolutionCreateMessage optimizerSolutionCreateMessage = null;
		try
		{
			_context.Error.SendTraceTag(1886022251u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "OptimizerSolutionCreateMessage");
			optimizerSolutionCreateMessage = msg.MessageBody as OptimizerSolutionCreateMessage;
			Optimizer optimizer = new Optimizer(_context);
			if (optimizerSolutionCreateMessage.isTemporary)
			{
				if (!optimizer.HandleCreateTemporaryOptimizerSolution(optimizerSolutionCreateMessage.analysisUid, optimizerSolutionCreateMessage.optimizerSolutionDataSet))
				{
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
					return false;
				}
			}
			else if (!optimizer.HandleCreateOptimizerSolution(optimizerSolutionCreateMessage.analysisUid, optimizerSolutionCreateMessage.optimizerSolutionDataSet))
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				return false;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1886022252u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1886022765u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "OptimizerSolutionCreateMessage failed");
			return false;
		}
		return true;
	}

	private bool ProcessOptimizerSolutionDeleteMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		OptimizerSolutionDeleteMessage optimizerSolutionDeleteMessage = null;
		try
		{
			_context.Error.SendTraceTag(1886022775u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "OptimizerSolutionCreateMessage");
			optimizerSolutionDeleteMessage = msg.MessageBody as OptimizerSolutionDeleteMessage;
			Optimizer optimizer = new Optimizer(_context);
			if (!optimizer.HandleDeleteOptimizerSolution(optimizerSolutionDeleteMessage.solutionUid))
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				return false;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1886022776u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1886022778u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "OptimizerSolutionDeleteMessage failed");
			return false;
		}
		return true;
	}
}
