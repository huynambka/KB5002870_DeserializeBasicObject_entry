using System;
using System.Collections;
using System.Linq;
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

[QueueMsgProcessor(QueueConstants.QueueMsgType.ReportingResourcesCapacityRangeSync, QueueConstants.QueueID.ProjectQ)]
internal class ResourcesCapacityUpdateMessageProcessor : RDSBaseMessageProcessor
{
	public ResourcesCapacityUpdateMessageProcessor(IPlatformContext context)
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
			m_context.Error.AddGeneralErrorTag(1635083617u, ULSCat.msoulscat_PS_ProjectReporting, "Reporting message processor failed", PSErrorID.ReportingResourceCapacityUpdateMessageFailed, msg2.ToString(), GetSafeExceptionMessage(ex));
			m_context.Error.SendTraceTag(1635083618u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ULS Event: ReportingResourceCapacityUpdateMessageFailed was associated with exception: {0}", ex);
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

	internal void runRDSTransformation(ReportResourceCapacityRangeUpdateMessageEx resourceCapacityUpdateMessage)
	{
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		_ = m_context.Dal.Reporting.ReportingMetadata;
		ReportingResourceDal reportingResource = m_context.Dal.Reporting.ReportingResource;
		DateTime today = resourceCapacityUpdateMessage.Today;
		bool forceFullSync = resourceCapacityUpdateMessage.ForceFullSync;
		m_context.Dal.Operational.Admin.GetResourceCapacityTimeRange(out var countMonthsBehind, out var countMonthsAhead);
		if (countMonthsBehind == -1 || countMonthsAhead == -1)
		{
			throw new ReportException("Invalid data in MSP_WEB_ADMIN table in published DB. Resource capacity time range cannot be determined.");
		}
		if (countMonthsBehind < 0)
		{
			throw new ReportException($"Invalid value in MSP_WEB_ADMIN.WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND ({countMonthsBehind.ToString()}) in published DB. Should be greater than or equal to 0.");
		}
		if (countMonthsAhead < 0)
		{
			throw new ReportException($"Invalid value in MSP_WEB_ADMIN.WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD ({countMonthsAhead.ToString()}) in published DB. Should be greater than or equal to 0.");
		}
		DateTime dateTime = today.AddMonths(-countMonthsBehind);
		dateTime = new DateTime(dateTime.Year, dateTime.Month, 1);
		DateTime dateTime2 = today.AddMonths(countMonthsAhead + 1);
		dateTime2 = new DateTime(dateTime2.Year, dateTime2.Month, 1).AddDays(-1.0);
		TimeRange timeRange = new TimeRange(dateTime, dateTime2, 1440);
		ArrayList arrayList = new ArrayList();
		TimeRange timeRange2 = null;
		try
		{
			timeRange2 = reportingResource.GetResourceCapacityTimeRange();
		}
		catch (Exception ex)
		{
			throw new ReportException("Failed to read from the reporting database the resource capacity time range.", ex);
		}
		TimeRange timeRange3 = null;
		ReportingResourceTimephasedDataSet reportingResourceTimephasedDataSet = null;
		if (timeRange2 != null)
		{
			TimeRange startRange = null;
			TimeRange endRange = null;
			int startRange2 = timeRange2.GetStartRange(timeRange, out startRange);
			int endRange2 = timeRange2.GetEndRange(timeRange, out endRange);
			if (forceFullSync)
			{
				arrayList.Add(timeRange);
			}
			else
			{
				if (startRange2 == 0 && endRange2 == 0)
				{
					return;
				}
				if (startRange2 > 0)
				{
					arrayList.Add(startRange);
				}
				if (endRange2 > 0)
				{
					arrayList.Add(endRange);
				}
			}
			if (endRange2 < 0)
			{
				timeRange3 = endRange;
			}
		}
		else
		{
			arrayList.Add(timeRange);
		}
		try
		{
			using DAL.IAppLockScope appLockScope = m_context.Dal.GetAppLockScope();
			m_context.Dal.BeginTransaction();
			appLockScope.AcquireSessionAppLock(DAL.AppLockType.MSP_Project_Calendar, DAL.AppLockMode.Exclusive);
			ReportingResourceUIDListDataSet reportingResourceUIDListDataSet = null;
			try
			{
				reportingResourceUIDListDataSet = reportingResource.GetEnterpriseResourceWithCapacityUidList();
			}
			catch (Exception ex2)
			{
				throw new ReportException("Failed to read from the reporting database the list of enterprise resources.", ex2);
			}
			int count = reportingResourceUIDListDataSet.ListOfResourceUid.Rows.Count;
			Guid[] array = new Guid[count];
			bool[] array2 = new bool[count];
			if (reportingResourceUIDListDataSet.ListOfResourceUid.Rows.Count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					ReportingResourceUIDListDataSet.ListOfResourceUidRow listOfResourceUidRow = reportingResourceUIDListDataSet.ListOfResourceUid[i];
					ref Guid reference = ref array[i];
					reference = listOfResourceUidRow.ResourceUID;
				}
				if (arrayList.Count > 0)
				{
					try
					{
						IReportingResourceSerializer reportingResourceSerializer = new ReportingResourceSerializer(m_context.Dal.Operational.Dataedit);
						reportingResourceTimephasedDataSet = reportingResourceSerializer.GetResourceTimephasedData(array, array2, ReportingResourceChangeType.TimePhasedCapacity, arrayList, 1440);
					}
					catch (Exception ex3)
					{
						throw new ReportException("Failed to read from the operational system the the resource capacity data.", ex3);
					}
				}
				else
				{
					for (int j = 0; j < array.Length; j++)
					{
						array2[j] = true;
					}
				}
			}
			if (count > 0)
			{
				if (reportingResourceTimephasedDataSet != null)
				{
					reportingResource.SetTimephasedResourceData(arrayList, array, array2, reportingResourceTimephasedDataSet);
				}
				if (timeRange3 != null)
				{
					ArrayList arrayList2 = new ArrayList();
					arrayList2.Add(timeRange3);
					reportingResource.ClearTimephasedResourceData(arrayList2, array, array2);
				}
			}
			reportingResource.SaveCapacityTimeRange(timeRange);
			m_context.Dal.CommitTransaction();
			LogResourceCapacityDataset(arrayList, timeRange3, array, array2, reportingResourceTimephasedDataSet);
		}
		catch (Exception ex4)
		{
			m_context.Error.SendTraceTag(1635083630u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] ReportResourceCapacityRangeUpdateMessage failed. The operation will be rolled back. Error: {0}", ex4);
			m_context.Dal.RollbackTransaction();
			throw;
		}
		DateTime timeRangeStartBefore = DateTime.MinValue;
		DateTime timeRangeEndBefore = DateTime.MinValue;
		DateTime start = timeRange.Start;
		DateTime end = timeRange.End;
		if (timeRange2 != null)
		{
			timeRangeStartBefore = timeRange2.Start;
			timeRangeEndBefore = timeRange2.End;
		}
		ReportingPostResourceCapacityTimeRangeChangedEventArgs e = new ReportingPostResourceCapacityTimeRangeChangedEventArgs(timeRangeStartBefore, timeRangeEndBefore, start, end, forceFullSync);
		try
		{
			ServerEventManager.GetServerEventManager(m_context).Reporting.FireResourceCapacityTimeRangeChanged(m_context, e);
		}
		catch (Exception ex5)
		{
			m_context.Error.SendEventWithExceptionTag(1635083633u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.ReportingEventFireFailed, ULSTraceLevel.High, "ResourceCapacityTimeRangeChanged", e.ToString(), ex5);
		}
	}

	private void LogResourceCapacityDataset(ArrayList timeRangeArray, TimeRange deleteTimeRange, Guid[] resourceUidArray, bool[] validResourceFlagArray, ReportingResourceTimephasedDataSet timephasedResourceData)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (resourceUidArray != null)
			{
				stringBuilder.Append(" ResourceCount=");
				stringBuilder.Append(resourceUidArray.Length);
				if (!KillSwitch.ForceSetNonTimePhasedResourceDataKillSwitch_IsActivated)
				{
					if (validResourceFlagArray != null)
					{
						stringBuilder.Append(" ValidResourceCount=");
						stringBuilder.Append(validResourceFlagArray.Length);
						var source = from res in resourceUidArray.Zip(validResourceFlagArray, (Guid resUid, bool resValid) => new { resUid, resValid })
							where !res.resValid
							select res;
						if (source.Any())
						{
							m_context.Error.SendTraceTag(36262485u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Timephased data not being set for resourceUids : " + PSDBUtility.GuidListToCommaDelimitedString(source.Select(res => res.resUid).ToList()));
						}
					}
					else
					{
						stringBuilder.Append(" ValidResourceCount=null");
					}
				}
			}
			else
			{
				stringBuilder.Append(" ResourceArray=null");
			}
			if (timeRangeArray != null)
			{
				for (int num = 0; num < timeRangeArray.Count; num++)
				{
					TimeRange timeRange = (TimeRange)timeRangeArray[num];
					if (timeRange != null)
					{
						stringBuilder.Append(" Start=");
						stringBuilder.Append(timeRange.Start.ToString());
						stringBuilder.Append(", End=");
						stringBuilder.Append(timeRange.End.ToString());
					}
				}
			}
			else
			{
				stringBuilder.Append(" TimeRangeArray=null");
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
			if (deleteTimeRange != null)
			{
				stringBuilder.Append("Deleted time range: Start=");
				stringBuilder.Append(deleteTimeRange.Start.ToString());
				stringBuilder.Append(", End=");
				stringBuilder.Append(deleteTimeRange.End.ToString());
			}
			else
			{
				stringBuilder.Append(" Deleted time range=null");
			}
			m_context.Error.SendTraceTag(1635083634u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "[RDS] Resource capacity time range update stats: " + stringBuilder.ToString());
		}
		catch (Exception)
		{
		}
	}

	private static bool GetMessage(object msgBody, out ReportResourceCapacityRangeUpdateMessageEx msg)
	{
		msg = msgBody as ReportResourceCapacityRangeUpdateMessageEx;
		return msg != null;
	}
}
