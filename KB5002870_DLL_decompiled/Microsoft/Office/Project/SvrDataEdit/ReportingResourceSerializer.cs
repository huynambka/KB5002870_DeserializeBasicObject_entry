using System;
using System.Collections;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Reporting.ReportingDataClasses;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.SvrDataEdit;

internal class ReportingResourceSerializer : IReportingResourceSerializer
{
	private class ResourceAvailabilityMultiplier : UnitMultiplier
	{
		private DayType lastDayLookedUp = DayType.BadValue;

		private int indexSegment;

		private CturUnits unitsAvailable;

		public ResourceAvailabilityMultiplier(DateTime dtStart, CturUnits unitsAvailable)
		{
			this.unitsAvailable = unitsAvailable;
		}

		public double GetUnitsForDay(DayType dayCurrent)
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			RelTime val = default(RelTime);
			((RelTime)(ref val))._002Ector(dayCurrent.DaysToDate().Subtract(WinConst.s_contour_start_date));
			if (lastDayLookedUp.IsBadDay)
			{
				indexSegment = unitsAvailable.FindSegment(val);
			}
			UnitsSeg unitsSeg = null;
			while (true)
			{
				unitsSeg = unitsAvailable.GetNthSegment(indexSegment);
				if (unitsSeg == null)
				{
					return 0.0;
				}
				if (val <= unitsSeg.SegEnd)
				{
					break;
				}
				indexSegment++;
			}
			if (unitsSeg.SegStart <= val)
			{
				return unitsSeg.Value;
			}
			return 0.0;
		}
	}

	private ResourcePool m_resourcePool;

	public ResourcePool ResourcePool => m_resourcePool;

	public static ResourcePool CreateResourcePool(ISvrDataAccess dataAccess)
	{
		ResourcePool resourcePool = new ResourcePool();
		resourcePool.InitDocument(SRADoc.serverSRAProjGuid);
		resourcePool.SetDataAccess(dataAccess);
		SvrDoc svrDoc = new SvrDoc(dataAccess.GetGlobalDocGuid(), dataAccess, null);
		RscCntr rscCntr = new RscCntr(resourcePool, svrDoc);
		ServerLevelSRACntr assnCntr = new ServerLevelSRACntr(resourcePool, svrDoc);
		resourcePool.SetContainers(new TaskCntr(resourcePool, svrDoc), rscCntr, new CalCntr(resourcePool, svrDoc), assnCntr);
		resourcePool.GetCalCntr().DefaultCalendar = svrDoc.GetCalCntr().DefaultCalendar;
		return resourcePool;
	}

	public ReportingResourceSerializer(ISvrDataAccess dataAccess)
	{
		m_resourcePool = CreateResourcePool(dataAccess);
	}

	public static UnitMultiplier GetUnitMultiplier(IRscData resourceData)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		if (resourceData.isTeam)
		{
			return (UnitMultiplier)new ConstantUnitMultiplier(0.0, DayType.MinValue, DayType.MaxValue);
		}
		if (resourceData.hunits != null)
		{
			return (UnitMultiplier)(object)new ResourceAvailabilityMultiplier(resourceData.dtStart, resourceData.hunits);
		}
		DayType val = DayType.MinValue;
		if (resourceData.dtFrom != WinConst.s_bad_date)
		{
			val = new DayType(resourceData.dtFrom);
		}
		DayType val2 = DayType.MaxValue;
		if (resourceData.dtTo != WinConst.s_bad_date)
		{
			val2 = new DayType(resourceData.dtTo);
		}
		return (UnitMultiplier)new ConstantUnitMultiplier(resourceData.unitsAvailable, val, val2);
	}

	public ReportingResourceTimephasedDataSet GetResourceTimephasedData(Guid[] resourceUIDs, bool[] validResourceFlagArray, ReportingResourceChangeType resourceChangeType, ArrayList timeRangeArray, int nIntervalLengthMinutes)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		SRADoc.LoadResources(ResourcePool, resourceUIDs);
		ReportingResourceTimephasedDataSet reportingResourceTimephasedDataSet = new ReportingResourceTimephasedDataSet();
		bool flag = (resourceChangeType & ReportingResourceChangeType.TimePhasedCapacity) != 0;
		bool flag2 = (resourceChangeType & ReportingResourceChangeType.TimePhasedCapacity) != 0;
		double num = 100.0;
		RelTime val = RelTime.FromMinutes(nIntervalLengthMinutes);
		int num2 = -1;
		int[] array = new int[timeRangeArray.Count];
		for (int i = 0; i < timeRangeArray.Count; i++)
		{
			DateTime start = ((TimeRange)timeRangeArray[i]).Start;
			int num3 = (array[i] = (int)(((TimeRange)timeRangeArray[i]).End.AddMinutes(nIntervalLengthMinutes).Subtract(start).TotalMinutes / (double)nIntervalLengthMinutes));
			if (num2 < num3)
			{
				num2 = num3;
			}
		}
		long[] array2 = (flag ? new long[num2] : null);
		long[] array3 = (flag2 ? new long[num2] : null);
		AbsDateTime val2 = default(AbsDateTime);
		AbsDateTime val3 = default(AbsDateTime);
		for (int j = 0; j < resourceUIDs.Length; j++)
		{
			IRscData dataForResource = ResourcePool.GetDataForResource(resourceUIDs[j]);
			if (dataForResource == null)
			{
				continue;
			}
			validResourceFlagArray[j] = true;
			UnitMultiplier unitMultiplier = GetUnitMultiplier(dataForResource);
			bool createdCalendar;
			ICalData dataForCalendar = CalCntr.GetDataForCalendar(ResourcePool, dataForResource.calGuid, ResourcePool.GetCalCntr().GlobalStandardCalendar.calInfo, out createdCalendar);
			for (int k = 0; k < timeRangeArray.Count; k++)
			{
				DateTime start2 = ((TimeRange)timeRangeArray[k]).Start;
				DateTime end = ((TimeRange)timeRangeArray[k]).End;
				((AbsDateTime)(ref val2))._002Ector(start2);
				((AbsDateTime)(ref val3))._002Ector(end);
				int num4 = array[k];
				if (flag)
				{
					Array.Clear(array2, 0, array2.Length);
					((CalendarFunctionality)dataForCalendar.calInfo).AddTimephased(val2, val2, val3, val, num, unitMultiplier, array2);
				}
				if (flag2)
				{
					Array.Clear(array3, 0, array2.Length);
					((CalendarFunctionality)dataForCalendar.calInfo.BaseCalendar).AddTimephased(val2, val2, val3, val, num, unitMultiplier, array3);
				}
				DateTime timeByDay = start2;
				int num5 = 0;
				while (num5 < num4)
				{
					ReportingResourceTimephasedDataSet.ResourceTimephasedDataRow resourceTimephasedDataRow = reportingResourceTimephasedDataSet.ResourceTimephasedData.NewResourceTimephasedDataRow();
					resourceTimephasedDataRow.ResourceUID = resourceUIDs[j];
					resourceTimephasedDataRow.TimeByDay = timeByDay;
					if (flag)
					{
						resourceTimephasedDataRow.Capacity = (decimal)((double)array2[num5] / (num * (double)Microsoft.Office.Project.Library.Constants.UnitsPerMinute));
					}
					if (flag2)
					{
						resourceTimephasedDataRow.BaseCapacity = (decimal)((double)array3[num5] / (num * (double)Microsoft.Office.Project.Library.Constants.UnitsPerMinute));
					}
					reportingResourceTimephasedDataSet.ResourceTimephasedData.AddResourceTimephasedDataRow(resourceTimephasedDataRow);
					num5++;
					timeByDay = timeByDay.AddMinutes(nIntervalLengthMinutes);
				}
			}
		}
		return reportingResourceTimephasedDataSet;
	}
}
