using System;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingFiscalPeriodsSync, QueueConstants.QueueID.TimesheetQ)]
internal class FiscalPeriodChangeProcessor : RDSBaseMessageProcessor
{
	private bool IsFiscalPeriodUpgraderInstalled
	{
		get
		{
			if (TimephasedReportingSyncModeDatabaseUpgrade.IsInstalled(m_context.Dal))
			{
				return TimephasedReportingSyncMode2DatabaseUpgrade.IsInstalled(m_context.Dal);
			}
			return false;
		}
	}

	public FiscalPeriodChangeProcessor(IPlatformContext context)
		: base(context)
	{
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = QueueConstants.BlockPolicy.Block;
		bool flag = false;
		if (!GetMessage(msg.MessageBody, out var msg2))
		{
			mContext.ReturnValue = QueueProcReturnType.AbortGroup;
			return;
		}
		try
		{
			Utils.LogStartRDSMessage(jobTicket, msg, m_context.Error);
			if (!CheckIfAllowedToProceed(msg2, mContext, messageGroup, jobTicket))
			{
				return;
			}
			runRDSTransformation(msg2);
			flag = true;
		}
		catch (Exception ex)
		{
			m_context.Error.AddGeneralErrorTag(1635020387u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingFiscalPeriodChangeMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex));
			m_context.Error.SendTraceTag(1635020388u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingFiscalPeriodChangeMessageFailed was associated with exception: {0}", ex);
			flag = false;
		}
		mContext.ReturnValue = (flag ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	internal void runRDSTransformation(ReportFiscalPeriodSyncMessageEx fiscalPeriodChangeMessage)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		switch (fiscalPeriodChangeMessage.ChangeType)
		{
		case ReportingChangeType.Add:
		case ReportingChangeType.Alter:
			FiscalPeriodChange(fiscalPeriodChangeMessage);
			break;
		case ReportingChangeType.Delete:
			FiscalPeriodDelete(fiscalPeriodChangeMessage);
			break;
		default:
			throw new ReportException("Unhandled change type in FiscalPeriodChangeTransformation.run: '" + fiscalPeriodChangeMessage.ChangeType.ToString() + "'");
		}
	}

	private void FiscalPeriodChange(ReportFiscalPeriodSyncMessageEx fiscalPeriodChangeMessage)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		ReportingFiscalPeriodDal reportingFiscalPeriod = m_context.Dal.Reporting.ReportingFiscalPeriod;
		ReportingPlatformReaderDal reportingPlatformReader = m_context.Dal.Reporting.ReportingPlatformReader;
		ReportingFiscalPeriodsData fiscalPeriodData;
		try
		{
			fiscalPeriodData = reportingPlatformReader.GetFiscalPeriodData();
		}
		catch (Exception ex)
		{
			throw new ReportException("Failed to read the to read the fiscal period data from published database", ex);
		}
		try
		{
			m_context.Dal.BeginTransaction();
			reportingFiscalPeriod.TransferFiscalPeriodsData(fiscalPeriodData, IsFiscalPeriodUpgraderInstalled);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex2)
		{
			m_context.Error.SendTraceTag(1635020389u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportFiscalPeriodSyncMessage (add/change) failed. The operation will be rolled back. Error: {0}", ex2);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		ReportingPostFiscalPeriodChangedEventArgs e = new ReportingPostFiscalPeriodChangedEventArgs(fiscalPeriodChangeMessage.FiscalYears);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireFiscalPeriodChanged(m_context, e);
		}
		catch (Exception ex3)
		{
			m_context.Error.SendEventWithExceptionTag(1635020390u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "FiscalPeriodChanged", e.ToString(), ex3);
		}
	}

	private void FiscalPeriodDelete(ReportFiscalPeriodSyncMessageEx fiscalPeriodChangeMessage)
	{
		ReportingFiscalPeriodDal reportingFiscalPeriod = m_context.Dal.Reporting.ReportingFiscalPeriod;
		try
		{
			m_context.Dal.BeginTransaction();
			reportingFiscalPeriod.DeleteFiscalPeriods(fiscalPeriodChangeMessage.FiscalYears, IsFiscalPeriodUpgraderInstalled);
			m_context.Dal.CommitTransaction();
		}
		catch (Exception ex)
		{
			m_context.Error.SendTraceTag(1635020391u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportFiscalPeriodSyncMessage (delete) failed. The operation will be rolled back. Error: {0}", ex);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		ReportingPostFiscalPeriodDeletedEventArgs e = new ReportingPostFiscalPeriodDeletedEventArgs(fiscalPeriodChangeMessage.FiscalYears);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireFiscalPeriodDeleted(m_context, e);
		}
		catch (Exception ex2)
		{
			m_context.Error.SendEventWithExceptionTag(1635020392u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "FiscalPeriodDeleted", e.ToString(), ex2);
		}
	}

	private static bool GetMessage(object msgBody, out ReportFiscalPeriodSyncMessageEx msg)
	{
		msg = msgBody as ReportFiscalPeriodSyncMessageEx;
		return msg != null;
	}
}
