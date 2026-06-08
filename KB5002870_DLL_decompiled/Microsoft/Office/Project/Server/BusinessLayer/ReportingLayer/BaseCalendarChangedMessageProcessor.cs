using System;
using System.Collections;
using System.Globalization;
using System.Text;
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
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingBaseCalendarSync, QueueConstants.QueueID.ProjectQ)]
internal class BaseCalendarChangedMessageProcessor : RDSBaseMessageProcessor
{
	public BaseCalendarChangedMessageProcessor(IPlatformContext context)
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
			m_context.Error.AddGeneralErrorTag(1635019384u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingBaseCalendarChangeMessageFailed, msg2, GetSafeExceptionMessage(ex));
			m_context.Error.SendTraceTag(1635019617u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingBaseCalendarChangeMessageFailed was associated with exception: {0}", ex);
			flag = false;
		}
		mContext.ReturnValue = (flag ? QueueProcReturnType.Success : mContext.ReturnValue);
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

	internal void runRDSTransformation(ReportBaseCalendarSyncMessageEx baseCalendarChangeMessage)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		ReportingResourceDal reportingResource = m_context.Dal.Reporting.ReportingResource;
		_ = m_context.Dal.Reporting.ReportingMetadata;
		ReportingPlatformReaderDal reportingPlatformReader = m_context.Dal.Reporting.ReportingPlatformReader;
		Guid[] array = null;
		try
		{
			ArrayList arrayList = new ArrayList();
			bool[] validResourceFlagArray = null;
			ReportingResourceTimephasedDataSet reportingResourceTimephasedDataSet = null;
			ReportingResourceUIDListDataSet reportingResourceUIDListDataSet = null;
			ReportingResourceUIDListDataSet reportingResourceUIDListDataSet2 = null;
			using (DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope())
			{
				m_context.Dal.BeginTransaction();
				appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Calendar, DAL.AppLockMode.Exclusive);
				try
				{
					reportingResourceUIDListDataSet = reportingPlatformReader.GetResourcesAffectedByBaseCalendar(baseCalendarChangeMessage.CalendarUID);
				}
				catch (Exception ex)
				{
					throw new ReportException("Failed to read from the published database the list of resources affected by the base calendar '" + baseCalendarChangeMessage.CalendarUID.ToString(string.Empty, CultureInfo.InvariantCulture) + "'.", ex);
				}
				try
				{
					reportingResourceUIDListDataSet2 = reportingResource.GetEnterpriseResourceWithCapacityUidList();
				}
				catch (Exception ex2)
				{
					throw new ReportException("Failed to read from the reporting database the list of enterprise resources.", ex2);
				}
				ArrayList arrayList2 = new ArrayList();
				if (reportingResourceUIDListDataSet.ListOfResourceUid.Count != 0)
				{
					for (int i = 0; i < reportingResourceUIDListDataSet.ListOfResourceUid.Count; i++)
					{
						ReportingResourceUIDListDataSet.ListOfResourceUidRow listOfResourceUidRow = reportingResourceUIDListDataSet.ListOfResourceUid[i];
						Guid resourceUID = listOfResourceUidRow.ResourceUID;
						if (reportingResourceUIDListDataSet2.ListOfResourceUid.FindByResourceUID(resourceUID) != null)
						{
							arrayList2.Add(resourceUID);
						}
					}
					array = new Guid[arrayList2.Count];
					for (int j = 0; j < arrayList2.Count; j++)
					{
						ref Guid reference = ref array[j];
						reference = (Guid)arrayList2[j];
					}
					validResourceFlagArray = new bool[array.Length];
					TimeRange timeRange = null;
					try
					{
						timeRange = reportingResource.GetResourceCapacityTimeRange();
					}
					catch (Exception ex3)
					{
						throw new ReportException("Failed to read from the reporting database the resource capacity time range.", ex3);
					}
					if (timeRange == null)
					{
						throw new ReportException("Cannot process in the reporting database the base calendar change. The resource capacity time range is not defined.");
					}
					arrayList.Add(timeRange);
					try
					{
						IReportingResourceSerializer reportingResourceSerializer = new ReportingResourceSerializer(m_context.Dal.Operational.Dataedit);
						reportingResourceTimephasedDataSet = reportingResourceSerializer.GetResourceTimephasedData(array, validResourceFlagArray, ReportingResourceChangeType.TimePhasedCapacity, arrayList, 1440);
					}
					catch (Exception ex4)
					{
						throw new ReportException("Failed to read from the operational system the the resource capacity data.", ex4);
					}
				}
				if (reportingResourceTimephasedDataSet != null && reportingResourceTimephasedDataSet.ResourceTimephasedData.Count > 0)
				{
					try
					{
						reportingResource.SetTimephasedResourceData(arrayList, array, validResourceFlagArray, reportingResourceTimephasedDataSet);
					}
					catch (Exception ex5)
					{
						throw new ReportException("Failed to write the resource capacity data in the reporting database.", ex5);
					}
				}
				m_context.Dal.CommitTransaction();
			}
			LogBaseCalendarDataset(array, reportingResourceTimephasedDataSet);
		}
		catch (Exception ex6)
		{
			m_context.Error.SendTraceTag(1635019618u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportingBaseCalendarChangeMessageFailed failed. Operation will be rolled back. Error: {0}", ex6);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		ReportingPostResourceCapacitiesChangedEventArgs e = new ReportingPostResourceCapacitiesChangedEventArgs(array);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireResourceCapacitiesChanged(m_context, e);
		}
		catch (Exception ex7)
		{
			m_context.Error.SendEventWithExceptionTag(1635019619u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ResourceCapacitiesChanged", e.ToString(), ex7);
		}
	}

	private void LogBaseCalendarDataset(Guid[] resourceUidArray, ReportingResourceTimephasedDataSet timephasedResourceData)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (resourceUidArray != null)
			{
				stringBuilder.Append(" ResourceCount=");
				stringBuilder.Append(resourceUidArray.Length);
			}
			else
			{
				stringBuilder.Append(" ResourceArray=null");
			}
			if (timephasedResourceData != null)
			{
				stringBuilder.Append(" TimephasedResourceDataRows=");
				stringBuilder.Append(timephasedResourceData.ResourceTimephasedData.Count);
			}
			else
			{
				stringBuilder.Append(" TimephasedResourceData=null");
			}
			m_context.Error.SendTraceTag(1635019620u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Base calendar transfer stats: " + stringBuilder.ToString());
		}
		catch (Exception)
		{
		}
	}

	private static bool GetMessage(object msgBody, out ReportBaseCalendarSyncMessageEx msg)
	{
		msg = msgBody as ReportBaseCalendarSyncMessageEx;
		return msg != null;
	}
}
