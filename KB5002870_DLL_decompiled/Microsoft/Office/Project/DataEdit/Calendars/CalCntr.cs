using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Calendars;

[Serializable]
internal class CalCntr : ProjCntr
{
	private BasicCalendar m_elapsedCalendar;

	private CalNode m_elapsedCalNode;

	private CalNode m_defaultCalNode;

	private CalNode m_globalStandardCalNode;

	[NonSerialized]
	private NodeConsistencyCalendarNotifications notifications;

	private BasicCalendar ElapsedCalendar
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			if (m_elapsedCalendar == null)
			{
				m_elapsedCalendar = new BasicCalendar("ELAPSED CALENDAR", BasicCalendar.Create24HourStandardWeek());
			}
			return m_elapsedCalendar;
		}
	}

	public CalNode ElapsedCalendarNode
	{
		get
		{
			if (m_elapsedCalNode == null)
			{
				CalNode calNode = new CalNode(PSUtility.NewSequentialUid(), ElapsedCalendar, fIsBase: true);
				calNode.fHasResChanges = false;
				calNode.fIsBaseline = false;
				m_elapsedCalNode = calNode;
			}
			return m_elapsedCalNode;
		}
	}

	public CalNode DefaultCalendar
	{
		get
		{
			return m_defaultCalNode;
		}
		set
		{
			m_defaultCalNode = value;
		}
	}

	public CalNode StandardCalendar => GlobalStandardCalendar;

	public CalNode GlobalStandardCalendar
	{
		get
		{
			if (m_globalStandardCalNode == null)
			{
				ULS.SendTraceTag(946105716u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Verbose, "Node Consistency Message: Get Global Standard Calendar Guid");
				Guid globalStandardCalendarGuid = base.doc.dataAccess.GetGlobalStandardCalendarGuid();
				if (globalStandardCalendarGuid != Guid.Empty)
				{
					m_globalStandardCalNode = FindCalNode(globalStandardCalendarGuid);
				}
				if (m_globalStandardCalNode == null)
				{
					bool[] workingDays = new bool[7] { false, true, true, true, true, true, false };
					m_globalStandardCalNode = CommonFunc.CreateBaseCalendar(this, workingDays, "Standard");
				}
			}
			return m_globalStandardCalNode;
		}
		set
		{
			m_globalStandardCalNode = value;
		}
	}

	public NodeConsistencyCalendarNotifications Notifications
	{
		get
		{
			if (notifications == null)
			{
				notifications = new NodeConsistencyCalendarNotifications(base.doc);
			}
			return notifications;
		}
	}

	public CalCntr(SvrDoc doc, SvrDoc global)
		: base(doc, global, CalConst.s_rg_calprops, 6, 218103808u)
	{
		AddElement(-1, new CalHelem(ElapsedCalendarNode));
	}

	public override int AddElement(int indx, ProjHelem helem)
	{
		CalNode calNode = (CalNode)helem.node;
		if (calNode.fIsBase || calNode.baseCalGuid == WinConst.s_bad_guid)
		{
			if (DefaultCalendar != null && !object.ReferenceEquals(calNode, DefaultCalendar))
			{
				calNode.calInfo.BaseCalendar = DefaultCalendar.calInfo;
			}
		}
		else if (calNode.calInfo.BaseCalendar == null)
		{
			CalNode calNode2 = FindCalNode(calNode.baseCalGuid);
			if (calNode2 != null)
			{
				calNode.calInfo.BaseCalendar = calNode2.calInfo;
			}
		}
		if (!object.ReferenceEquals(ElapsedCalendar, calNode.calInfo) && (DefaultCalendar == null || !object.ReferenceEquals(DefaultCalendar.calInfo, calNode.calInfo)))
		{
			calNode.calInfo.SetNotifications((CalendarNotifications)(object)Notifications);
		}
		return base.AddElement(indx, helem);
	}

	public CalNode LoadNode(Guid guid)
	{
		return LoadNode(guid, createResCalIfNotFound: false);
	}

	public CalNode LoadNode(Guid guid, bool createResCalIfNotFound)
	{
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			ULS.SendTraceTag(946105717u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Verbose, "dataAccess is null");
			return null;
		}
		ULS.SendTraceTag(946105718u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Verbose, "Node Consistency Message: Calendar Load. Uid={0}", guid);
		ICalData calData = null;
		try
		{
			calData = GetDataForCalendar(dataAccess, base.doc.docGuid, guid, createResCalIfNotFound ? StandardCalendar.calInfo : null, base.doc.useProjectResources, out var _);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(946105719u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading Calendar. Uid={0}", guid);
			throw;
		}
		if (calData == null)
		{
			ULS.SendTraceTag(946105720u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Medium, "Node Consistency Error: Failed to load Calendar. Uid={0}", guid);
			return null;
		}
		CalNode calNode = new CalNode(calData);
		AddElement(-1, new CalHelem(calNode));
		calNode.fnew = false;
		if (!calNode.fIsBase)
		{
			CalNode calNode2 = null;
			if (calNode.baseCalGuid != Guid.Empty)
			{
				calNode2 = FindCalNode(calNode.baseCalGuid);
				if (calNode2 == null && base.doc.useProjectResources)
				{
					base.doc.useProjectResources = false;
					calNode2 = FindCalNode(calNode.baseCalGuid);
					base.doc.useProjectResources = true;
				}
			}
			if (calNode2 != null)
			{
				calNode.calInfo.BaseCalendar = calNode2.calInfo;
			}
		}
		return calNode;
	}

	public static ICalData GetDataForCalendar(ISvrDataAccess dataAccess, Guid docGuid, Guid resourceGuid, BasicCalendar baseCalForCreatedCalendar, bool useProjectResources, out bool createdCalendar)
	{
		createdCalendar = false;
		ICalData calData = null;
		if (!useProjectResources)
		{
			calData = dataAccess.GetDataForEnterpriseCalendar(resourceGuid);
		}
		if (calData == null)
		{
			calData = dataAccess.GetDataForCalendar(docGuid, resourceGuid);
		}
		if (calData == null && baseCalForCreatedCalendar != null)
		{
			createdCalendar = true;
			return CreateResourceCalendar(resourceGuid, baseCalForCreatedCalendar);
		}
		return calData;
	}

	public static ICalData GetDataForCalendar(ISvrDocEdit dataAccess, Guid resourceGuid, BasicCalendar baseCalForCreatedCalendar, out bool createdCalendar)
	{
		createdCalendar = false;
		ICalData calData = null;
		if (calData == null)
		{
			calData = dataAccess.GetDataForCalendar(resourceGuid);
		}
		if (calData == null && baseCalForCreatedCalendar != null)
		{
			createdCalendar = true;
			return CreateResourceCalendar(resourceGuid, baseCalForCreatedCalendar);
		}
		return calData;
	}

	public static ICalData CreateResourceCalendar(Guid resourceGuid, BasicCalendar baseCalForCreatedCalendar)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		CalData calData = new CalData();
		calData.calGuid = resourceGuid;
		calData.calInfo = new BasicCalendar("", (DayInfo[])(object)new DayInfo[7], (CalendarException[])(object)new CalendarException[0], baseCalForCreatedCalendar);
		calData.fIsBase = false;
		calData.fIsBaseline = false;
		calData.fIsResCal = true;
		calData.fHasResChanges = false;
		return calData;
	}

	public CalNode FindCalNode(Guid guid)
	{
		return FindCalNode(guid, createResCalIfNotFound: false);
	}

	public CalNode FindCalNode(Guid guid, bool createResCalIfNotFound)
	{
		CalNode calNode = (CalNode)FindProjNode(guid);
		if (calNode == null)
		{
			calNode = LoadNode(guid, createResCalIfNotFound);
		}
		return calNode;
	}

	public CalNode GetNode(int indx)
	{
		return (CalNode)GetHelem(indx).node;
	}

	public int FindCalNode(string calName)
	{
		for (int i = 0; i < NumHelems(); i++)
		{
			CalNode calNode = (CalNode)GetHelem(i).node;
			if (string.Compare(calName, calNode.calendarName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	public Guid GetGuid(BasicCalendar calendar)
	{
		for (int i = 0; i < NumHelems(); i++)
		{
			CalNode calNode = (CalNode)GetHelem(i).node;
			if (object.ReferenceEquals(calNode.calInfo, calendar))
			{
				return calNode.guid;
			}
		}
		return WinConst.s_bad_guid;
	}

	public RelTime WorkTimeBetween(Guid guid, DateTime dtStart, DateTime dtEnd)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		CalNode calNode = FindCalNode(guid);
		if (calNode == null)
		{
			return new RelTime(new TimeSpan(0, 0, 0));
		}
		return ((CalendarFunctionality)calNode.calInfo).WorkTimeBetween(dtStart, dtEnd);
	}

	public CalendarFunctionality GetCalendarFunctionality(Guid guid)
	{
		return (CalendarFunctionality)(object)FindCalNode(guid)?.calInfo;
	}

	public DateTime GetDateEnd(Guid guid, DateTime dtStart, RelTime duration)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		DateTime result = dtStart;
		CalNode calNode = FindCalNode(guid);
		if (calNode != null)
		{
			result = ((CalendarFunctionality)calNode.calInfo).GetDateEnd(dtStart, duration);
		}
		return result;
	}

	public DateTime GetDateStart(Guid guid, DateTime dtEnd, RelTime duration)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		DateTime result = dtEnd;
		CalNode calNode = FindCalNode(guid);
		if (calNode != null)
		{
			result = ((CalendarFunctionality)calNode.calInfo).GetDateStart(dtEnd, duration);
		}
		return result;
	}

	public DateTime GetPrevFinishDate(Guid guid, DateTime dtFinish)
	{
		DateTime result = WinConst.s_bad_date;
		CalNode calNode = FindCalNode(guid);
		if (calNode != null)
		{
			CalendarFunctionality calInfo = (CalendarFunctionality)(object)calNode.calInfo;
			result = calInfo.GetPrevFinishDate(dtFinish);
		}
		return result;
	}

	public DateTime GetNextStartDate(Guid guid, DateTime dtStart)
	{
		DateTime result = WinConst.s_bad_date;
		CalNode calNode = FindCalNode(guid);
		if (calNode != null)
		{
			CalendarFunctionality calInfo = (CalendarFunctionality)(object)calNode.calInfo;
			result = calInfo.GetNextStartDate(dtStart);
		}
		return result;
	}

	private CalNode GetCalendarForActualException(AssnNode assnNode)
	{
		RscNode rscNode = base.doc.GetRscCntr().FindRscNode(assnNode.rscGuid);
		if (rscNode == null)
		{
			return DefaultCalendar;
		}
		if (assnNode.fWork && !rscNode.calGuid.Equals(WinConst.s_bad_guid))
		{
			return FindCalNode(rscNode.calGuid);
		}
		TaskCntr taskCntr = base.doc.GetTaskCntr();
		TaskNode taskNode = null;
		if (assnNode.taskGuid != WinConst.s_bad_guid)
		{
			taskNode = taskCntr.FindTaskNode(assnNode.taskGuid);
			return FindCalNode(taskCntr.GetCalGuid(taskNode));
		}
		return null;
	}

	public DayInfo GetDayInfoForActualExceptionDay(AssnNode assnNode, DateTime day, bool fAssumeDefaultDayForAExcept)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		ContourExceptions exceptions = assnNode.exceptions;
		if (exceptions == null)
		{
			return new DayInfo();
		}
		if (fAssumeDefaultDayForAExcept)
		{
			SimpleDateTimeException ex = exceptions.FindExceptionAtOrAfter(day);
			if (ex == null || ex.dtFinish >= day.AddDays(1.0))
			{
				return new DayInfo();
			}
			CalNode calendarForActualException = GetCalendarForActualException(assnNode);
			if (base.doc.minsPerDay != 480 && calendarForActualException != null)
			{
				for (int i = 1; i < 7; i++)
				{
					DayInfo standardWeekDayInfo = calendarForActualException.calInfo.GetStandardWeekDayInfo(i, true);
					if (standardWeekDayInfo.TotalWork == base.doc.minsPerDay)
					{
						return standardWeekDayInfo;
					}
				}
				return new DayInfo();
			}
			return ((CalendarFunctionality)DefaultCalendar.calInfo).GetDefaultDay();
		}
		List<Shift> list = new List<Shift>();
		DateTime dateTime = day.AddDays(1.0);
		for (uint num = 0u; num < WinConst.s_max_shifts; num++)
		{
			SimpleDateTimeException ex2 = exceptions.FindExceptionAtOrAfter(day);
			if (ex2 == null)
			{
				break;
			}
			DateTime dateTime2 = ex2.dtStart;
			if (dateTime2 >= dateTime)
			{
				break;
			}
			if (dateTime2 < day)
			{
				dateTime2 = day;
			}
			DateTime dtFinish = ex2.dtFinish;
			bool flag = dtFinish >= dateTime;
			short num2 = (short)dateTime2.TimeOfDay.TotalMinutes;
			short num3 = (short)(flag ? ((double)WinConst.s_mins_per_day) : dtFinish.TimeOfDay.TotalMinutes);
			list.Add(new Shift(num2, num3));
			day = dtFinish.AddMinutes(1.0);
			if (day >= dateTime)
			{
				break;
			}
			_ = num;
			_ = WinConst.s_max_shifts - 1;
		}
		return new DayInfo(list.ToArray());
	}

	public static long GetCapacity(UnitMultiplier unitMultiplier, CalNode calNode, DateTime dtStart, DateTime dtEnd)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		long[] array = new long[1];
		RelTime val = default(RelTime);
		((RelTime)(ref val))._002Ector(dtEnd - dtStart);
		if (unitMultiplier != null && calNode != null)
		{
			((CalendarFunctionality)calNode.calInfo).AddTimephased(AbsDateTime.op_Implicit(dtStart), AbsDateTime.op_Implicit(dtStart), AbsDateTime.op_Implicit(dtEnd), val, 1.0, unitMultiplier, array);
		}
		else
		{
			array[0] = 0L;
		}
		return array[0];
	}

	public long GetDefaultCapacityPerDay()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		long result = 144000000L;
		ULS.ShipAssertTag(959937121u, ULSCat.msoulscat_PS_ProjectOperations, DefaultCalendar != null, "Default Calendar is not set.");
		if (DefaultCalendar != null)
		{
			DayInfo defaultDay = ((CalendarFunctionality)DefaultCalendar.calInfo).GetDefaultDay();
			result = (long)RelTime.op_Implicit(RelTime.FromMinutes((int)defaultDay.TotalWork)) * 10000L;
		}
		return result;
	}
}
