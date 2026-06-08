using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

[QueueMsgProcessor(QueueConstants.QueueMsgType.AnalysisCreate, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.AnalysisDelete, QueueConstants.QueueID.ProjectQ)]
[QueueMsgProcessor(QueueConstants.QueueMsgType.AnalysisUpdate, QueueConstants.QueueID.ProjectQ)]
internal class ProcessAnalysisMessages : ProcessMessageBase
{
	private IPlatformContext _context;

	public ProcessAnalysisMessages(IPlatformContext context)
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
			case QueueConstants.QueueMsgType.AnalysisCreate:
				if (msg.MessageBody is AnalysisMessage)
				{
					errorNum = PSErrorID.QueueAnalysisCannotCreateAnalysis;
					flag = ProcessAnalysisCreateMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(1836676459u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.AnalysisUpdate:
				if (msg.MessageBody is AnalysisMessage)
				{
					errorNum = PSErrorID.QueueAnalysisCannotUpdateAnalysis;
					flag = ProcessAnalysisUpdateMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(1836676460u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
					mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				}
				break;
			case QueueConstants.QueueMsgType.AnalysisDelete:
				if (msg.MessageBody is AnalysisMessage)
				{
					errorNum = PSErrorID.QueueAnalysisCannotDeleteAnalysis;
					flag = ProcessAnalysisDeleteMessage(msg, messageGroup, jobTicket, mContext);
				}
				else
				{
					_context.Error.SendTraceTag(1836676461u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.High, "[QUEUE] {0}", "Invalid " + messageGroup.MessageType.ToString() + " Type: " + msg.MessageBody.ToString());
				}
				break;
			default:
				_context.Error.SendTraceTag(1836676462u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "Invalid Message Type");
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				break;
			}
			if ((!flag && mContext.MessageRetryCount == mContext.MessageRetryLimitOverride) || mContext.ReturnValue == QueueProcReturnType.AbortGroup)
			{
				_context.Error.AddGeneralErrorTag(1836676463u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "", errorNum, jobTicket.JobInfoUID, msg.MessageBody.ToString(), msg.MessageId, mContext.BlockOnFailurePolicy.ToString());
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1836676464u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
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

	private bool ProcessAnalysisCreateMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		AnalysisMessage analysisMessage = null;
		try
		{
			_context.Error.SendTraceTag(1836676719u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "AnalysisCreateMessage");
			analysisMessage = msg.MessageBody as AnalysisMessage;
			Optimizer optimizer = new Optimizer(_context);
			if (!optimizer.HandleCreateAnalysis(analysisMessage.analysisDataSet))
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				return false;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1836676720u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1836676965u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "AnalysisCreateMessage failed");
			return false;
		}
		return true;
	}

	private bool ProcessAnalysisUpdateMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		AnalysisMessage analysisMessage = null;
		try
		{
			_context.Error.SendTraceTag(1836676966u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "AnalysisUpdateMessage");
			analysisMessage = msg.MessageBody as AnalysisMessage;
			Optimizer optimizer = new Optimizer(_context);
			if (!optimizer.HandleUpdateAnalysis(analysisMessage.analysisDataSet, analysisMessage.forceRefreshPlannerData))
			{
				mContext.ReturnValue = QueueProcReturnType.AbortGroup;
				return false;
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1836676967u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1836676968u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "AnalysisUpdateMessage failed");
			return false;
		}
		return true;
	}

	private bool ProcessAnalysisDeleteMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.DontBlock;
		bool result = false;
		AnalysisMessage analysisMessage = null;
		try
		{
			_context.Error.SendTraceTag(1836676969u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "AnalysisDeleteMessage");
			analysisMessage = msg.MessageBody as AnalysisMessage;
			Optimizer optimizer = new Optimizer(_context);
			result = optimizer.HandleDeleteAnalysis(analysisMessage.analysisUid);
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1836677224u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", ex);
			_context.Error.SendTraceTag(1836677225u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "[QUEUE] {0}", "AnalysisDeleteMessage failed");
		}
		return result;
	}
}
