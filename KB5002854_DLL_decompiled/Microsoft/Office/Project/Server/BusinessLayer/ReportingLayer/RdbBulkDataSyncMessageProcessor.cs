using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal class RdbBulkDataSyncMessageProcessor : RDSBaseMessageProcessor
{
	public RdbBulkDataSyncMessageProcessor(IPlatformContext context)
		: base(context)
	{
	}

	protected virtual QueueConstants.BlockPolicy GetCurrentMessageBlockPolicy()
	{
		return QueueConstants.BlockPolicy.DontBlock;
	}

	public override void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		mContext.BlockOnFailurePolicy = GetCurrentMessageBlockPolicy();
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
			runRDSTransformation(msg2.ActionsList, stopOnCommandError: true, msg2.IsRefreshItem);
			flag = true;
		}
		catch (Exception ex)
		{
			m_context.Error.AddGeneralErrorTag(1634629687u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingRdbBulkDataSyncMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex));
			m_context.Error.SendTraceTag(1634629688u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingRdbBulkDataSyncMessageFailed was associated with exception: {0}", ex);
			flag = false;
		}
		mContext.ReturnValue = ((flag && mContext.ReturnValue == QueueProcReturnType.Retry) ? QueueProcReturnType.Success : mContext.ReturnValue);
	}

	public override void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		if (messageGroup.DuplicatesExist)
		{
			Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus refreshOperationStatus = GetRefreshOperationStatus(MessageAreaType.Epm);
			if (refreshOperationStatus != Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.InProgress && refreshOperationStatus != Microsoft.Office.Project.Server.Library.Reporting.RefreshJobStatus.StoppingDueToPendingDuplicate)
			{
				mContext.ReturnValue = QueueProcReturnType.SkipGroup;
			}
		}
	}

	public override void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
	}

	internal void runRDSTransformation(ExistingActions[] commands, bool stopOnCommandError, bool isPartOfRefresh)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ExistingActions existingActions in commands)
		{
			Type type;
			try
			{
				type = Assembly.GetExecutingAssembly().GetType($"Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer.{existingActions}", throwOnError: true);
			}
			catch (Exception ex)
			{
				m_context.Error.SendTraceTag(1634629689u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to execute [{0}] bulk sync command. Error encountered when trying to find the command object: {1}", existingActions, ex);
				if (stopOnCommandError)
				{
					throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Failed to find the upgrade command [{0}] object: {1}", new object[2] { existingActions, ex.Message }), ex);
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, (stringBuilder.Length > 0) ? "[{0}]: {1}" : ", [{0}]: {1}", new object[2] { existingActions, ex.Message });
				continue;
			}
			object obj;
			try
			{
				obj = type.InvokeMember(string.Empty, BindingFlags.CreateInstance, null, null, null, CultureInfo.InvariantCulture);
				if (obj == null)
				{
					m_context.Error.SendTraceTag(1634629936u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] Failed to execute [{0}] bulk sync action. The object could not be instantiated (method returned null)", new object[1] { existingActions }));
					if (stopOnCommandError)
					{
						throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Failed to instantiate the [{0}] upgrade command object: Invoked method returned null", new object[1] { existingActions }));
					}
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, (stringBuilder.Length > 0) ? "[{0}]: {1}" : ", [{0}]: {1}", new object[2] { existingActions, "The object could not be instantiated (method returned null)" });
					continue;
				}
			}
			catch (Exception ex2)
			{
				m_context.Error.SendTraceTag(1634629937u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to execute [{0}] bulk sync action. Error encountered when trying to instantiate the command object: {1}", existingActions, ex2);
				if (stopOnCommandError)
				{
					throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Failed to instantiate the [{0}] upgrade command object: {1}", new object[2] { existingActions, ex2.Message }), ex2);
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, (stringBuilder.Length > 0) ? "[{0}]: {1}" : ", [{0}]: {1}", new object[2] { existingActions, ex2.Message });
				continue;
			}
			if (!(obj is IBulkSyncAction bulkSyncAction))
			{
				m_context.Error.SendTraceTag(1634629938u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "[RDS] Failed to execute [{0}] bulk sync action. The object found is not implementing IBulkSyncAction interface.", new object[1] { existingActions }));
				if (stopOnCommandError)
				{
					throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Failed to execute the [{0}] upgrade command object: The object found doesn't implement IBulkSyncAction", new object[1] { existingActions }));
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, (stringBuilder.Length > 0) ? "[{0}]: {1}" : ", [{0}]: {1}", new object[2] { existingActions, "The command object doesn't implement IBulkSyncAction interface" });
				continue;
			}
			try
			{
				bulkSyncAction.SetContext(m_context, isPartOfRefresh);
				bulkSyncAction.Execute();
			}
			catch (BulkSyncException ex3)
			{
				m_context.Error.SendTraceTag(1634629939u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to execute [{0}] bulk sync action. Error: {1}", existingActions, ex3);
				if (stopOnCommandError)
				{
					throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Failed when executing the [{0}] upgrade command object: {1}", new object[2]
					{
						existingActions,
						((Exception)(object)ex3).Message
					}), (Exception)(object)ex3);
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, (stringBuilder.Length > 0) ? "[{0}]: {1}" : ", [{0}]: {1}", new object[2]
				{
					existingActions,
					((Exception)(object)ex3).Message
				});
			}
			catch (Exception ex4)
			{
				m_context.Error.SendTraceTag(1634629940u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to execute [{0}] bulk sync action. Error: {1}", existingActions, ex4);
				if (stopOnCommandError)
				{
					throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Failed when executing the [{0}] upgrade command object: {0}", new object[2] { existingActions, ex4.Message }), ex4);
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, (stringBuilder.Length > 0) ? "[{0}]: {1}" : ", [{0}]: {1}", new object[2] { existingActions, ex4.Message });
			}
			finally
			{
				try
				{
					if (obj is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
				catch (Exception ex5)
				{
					m_context.Error.SendTraceTag(1634629941u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Failed to dispose the [{0}] bulk sync action. Error: {1}", existingActions, ex5);
				}
			}
		}
		if (stringBuilder.Length > 0)
		{
			throw new ReportException(string.Format(CultureInfo.InvariantCulture, "Some of the upgrade commands have failed. Details: {0}", new object[1] { stringBuilder.ToString() }));
		}
	}

	protected virtual bool GetMessage(object msgBody, out ReportRdbBulkSyncMessage msg)
	{
		msg = msgBody as ReportRdbBulkSyncMessage;
		return msg != null;
	}
}
