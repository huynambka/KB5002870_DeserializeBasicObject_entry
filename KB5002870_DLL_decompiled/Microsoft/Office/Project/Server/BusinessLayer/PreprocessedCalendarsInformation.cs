using System;
using System.Collections;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PreprocessedCalendarsInformation
{
	private Hashtable calendarsUsedByChangedException;

	private Hashtable guidToAddedOrDeletedOrBaseInformation;

	private Hashtable guidToCopiedOrModifiedCalendars;

	private Hashtable guidToJustAdded = new Hashtable();

	private Hashtable guidToJustDeleted = new Hashtable();

	private Hashtable namesAddedOrChanged = new Hashtable();

	public PreprocessedCalendarsInformation(IPlatformContext context, CalendarDataSetAdapter calendarDataSet, bool resourceCalendar)
	{
		calendarsUsedByChangedException = new Hashtable(calendarDataSet.CalendarExceptions.Count);
		for (int i = 0; i < calendarDataSet.CalendarExceptions.Count; i++)
		{
			CalendarExceptionsDataRowAdapter calendarExceptionsDataRowAdapter = calendarDataSet.CalendarExceptions[i];
			DataRowState rowState = calendarExceptionsDataRowAdapter.RowState;
			if (rowState == DataRowState.Added || rowState == DataRowState.Deleted)
			{
				bool flag = false;
				if (calendarExceptionsDataRowAdapter.RowState == DataRowState.Deleted)
				{
					calendarExceptionsDataRowAdapter.RejectChanges();
					flag = true;
				}
				calendarsUsedByChangedException[calendarExceptionsDataRowAdapter.CAL_UID] = calendarsUsedByChangedException;
				if (flag)
				{
					calendarExceptionsDataRowAdapter.Delete();
				}
			}
		}
		ArrayList arrayList = new ArrayList(calendarDataSet.Calendars.Count);
		ArrayList arrayList2 = new ArrayList(2 * calendarDataSet.Calendars.Count);
		for (int j = 0; j < calendarDataSet.Calendars.Count; j++)
		{
			CalendarsDataRowAdapter calendarsDataRowAdapter = calendarDataSet.Calendars[j];
			switch (calendarsDataRowAdapter.RowState)
			{
			case DataRowState.Added:
				arrayList.Add(calendarsDataRowAdapter.CAL_UID);
				if (!calendarsDataRowAdapter.IsCalendarUniqueIdToDuplicateNull())
				{
					arrayList2.Add(calendarsDataRowAdapter.CalendarUniqueIdToDuplicate);
				}
				break;
			case DataRowState.Deleted:
				calendarsDataRowAdapter.RejectChanges();
				arrayList.Add(calendarsDataRowAdapter.CAL_UID);
				calendarsDataRowAdapter.Delete();
				break;
			case DataRowState.Modified:
				arrayList2.Add(calendarsDataRowAdapter.CAL_UID);
				break;
			case DataRowState.Unchanged:
				if (calendarsUsedByChangedException.ContainsKey(calendarsDataRowAdapter.CAL_UID))
				{
					arrayList2.Add(calendarsDataRowAdapter.CAL_UID);
				}
				break;
			}
			if (resourceCalendar)
			{
				DataRowState rowState2 = calendarsDataRowAdapter.RowState;
				if ((rowState2 == DataRowState.Added || rowState2 == DataRowState.Modified) && !calendarsDataRowAdapter.IsBaseCalendarUniqueIdNull())
				{
					arrayList.Add(calendarsDataRowAdapter.BaseCalendarUniqueId);
				}
			}
		}
		guidToCopiedOrModifiedCalendars = new Hashtable(arrayList2.Count);
		if (arrayList2.Count > 0)
		{
			Guid[] guidCals = (Guid[])arrayList2.ToArray(typeof(Guid));
			ICalData[] dataForEnterpriseCalendars = context.Dal.Operational.Dataedit.GetDataForEnterpriseCalendars(guidCals, !resourceCalendar);
			if (dataForEnterpriseCalendars != null)
			{
				foreach (ICalData calData in dataForEnterpriseCalendars)
				{
					guidToCopiedOrModifiedCalendars[calData.calGuid] = calData;
				}
				if (resourceCalendar)
				{
					DataColumn dataColumn = calendarDataSet.Calendars.Table.Columns["BinaryCAL_INFO"];
					for (int l = 0; l < calendarDataSet.Calendars.Count; l++)
					{
						CalendarsDataRowAdapter calendarsDataRowAdapter2 = calendarDataSet.Calendars[l];
						if (calendarsDataRowAdapter2.RowState == DataRowState.Modified && !calendarsUsedByChangedException.ContainsKey(calendarsDataRowAdapter2.CAL_UID) && (dataColumn == null || calendarsDataRowAdapter2.Row.IsNull(dataColumn)))
						{
							ICalData calData2 = (ICalData)guidToCopiedOrModifiedCalendars[calendarsDataRowAdapter2.CAL_UID];
							if (calData2 != null && (calendarsDataRowAdapter2.IsBaseCalendarUniqueIdNull() || (!calendarsDataRowAdapter2.IsBaseCalendarUniqueIdNull() && calData2.calInfo.BaseCalendarGuid == calendarsDataRowAdapter2.BaseCalendarUniqueId)))
							{
								guidToCopiedOrModifiedCalendars.Remove(calendarsDataRowAdapter2.CAL_UID);
							}
						}
					}
				}
			}
		}
		guidToAddedOrDeletedOrBaseInformation = new Hashtable(arrayList.Count);
		if (arrayList.Count <= 0)
		{
			return;
		}
		Guid[] arrayGuids = (Guid[])arrayList.ToArray(typeof(Guid));
		using CalendarTableDataSet calendarTableDataSet = context.Dal.Operational.Project.CalMinimalCalendarsByUIDList(PSDBUtility.GuidArrayToCommaDelimitedString(arrayGuids));
		CalendarTableDataSet.CalendarsDataTable calendars = calendarTableDataSet.Calendars;
		if (calendars != null)
		{
			for (int m = 0; m < calendars.Count; m++)
			{
				CalendarTableDataSet.CalendarsRow calendarsRow = calendars[m];
				guidToAddedOrDeletedOrBaseInformation[calendarsRow.CAL_UID] = new MinimalCalendarInformation(calendarsRow.CAL_UID, calendarsRow.IsCAL_NAMENull() ? "" : calendarsRow.CAL_NAME, calendarsRow.CAL_IS_BASE_CAL);
			}
		}
	}

	public void CheckIfCalendarInUse(IPlatformContext context, Guid[] deletedCalendars, CalendarDataSetAdapter calendarDataSet)
	{
		string calUids = PSDBUtility.GuidArrayToCommaDelimitedString(deletedCalendars);
		CalendarTableDataSet calendarTableDataSet = context.Dal.Operational.Project.CalEnterpriseResourcesUsingCalendars(calUids);
		if (calendarTableDataSet.Calendars.Count > 0)
		{
			Hashtable hashtable = new Hashtable(deletedCalendars.Length);
			for (int i = 0; i < calendarTableDataSet.Calendars.Count; i++)
			{
				CalendarTableDataSet.CalendarsRow calendarsRow = calendarTableDataSet.Calendars[i];
				ArrayList arrayList = (ArrayList)hashtable[calendarsRow.CAL_BASE_UID];
				if (arrayList == null)
				{
					arrayList = new ArrayList();
					hashtable[calendarsRow.CAL_BASE_UID] = arrayList;
				}
				arrayList.Add(calendarsRow.CAL_UID);
			}
			CalendarsDataTableAdapter calendars = calendarDataSet.Calendars;
			for (int j = 0; j < calendars.Count; j++)
			{
				CalendarsDataRowAdapter calendarsDataRowAdapter = calendars[j];
				if (calendarsDataRowAdapter.RowState == DataRowState.Deleted)
				{
					calendarsDataRowAdapter.RejectChanges();
					ArrayList arrayList2 = (ArrayList)hashtable[calendarsDataRowAdapter.CAL_UID];
					if (arrayList2 != null)
					{
						context.Error.AddRowErrorTag(880375919u, ULSCat.msoulscat_PS_ProjectCalendars, calendarsDataRowAdapter, PSErrorID.CalendarCannotDeleteCalendarUsedByEnterpriseResource, PSDBUtility.GuidArrayToCommaDelimitedString((Guid[])arrayList2.ToArray(typeof(Guid))));
					}
					calendarsDataRowAdapter.Delete();
				}
			}
			return;
		}
		DataSet dataSet = context.Dal.Operational.Project.CalProjectsUsingCalendars(calUids);
		DataSet dataSet2 = context.Dal.Working.Project.CalProjectsUsingCalendars(calUids);
		if (dataSet.Tables[0].Rows.Count <= 0 && dataSet2.Tables[0].Rows.Count <= 0)
		{
			return;
		}
		Hashtable hashtable2 = new Hashtable(deletedCalendars.Length);
		for (int k = 0; k < dataSet.Tables[0].Rows.Count; k++)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[k];
			ArrayList arrayList3 = (ArrayList)hashtable2[(Guid)dataRow["CAL_UID"]];
			if (arrayList3 == null)
			{
				arrayList3 = new ArrayList();
				hashtable2[(Guid)dataRow["CAL_UID"]] = arrayList3;
			}
			if (!arrayList3.Contains(dataRow["PROJ_UID"]))
			{
				arrayList3.Add(dataRow["PROJ_UID"]);
			}
		}
		for (int l = 0; l < dataSet2.Tables[0].Rows.Count; l++)
		{
			DataRow dataRow2 = dataSet2.Tables[0].Rows[l];
			ArrayList arrayList4 = (ArrayList)hashtable2[(Guid)dataRow2["CAL_UID"]];
			if (arrayList4 == null)
			{
				arrayList4 = new ArrayList();
				hashtable2[(Guid)dataRow2["CAL_UID"]] = arrayList4;
			}
			if (!arrayList4.Contains(dataRow2["PROJ_UID"]))
			{
				arrayList4.Add(dataRow2["PROJ_UID"]);
			}
		}
		CalendarsDataTableAdapter calendars2 = calendarDataSet.Calendars;
		for (int m = 0; m < calendars2.Count; m++)
		{
			CalendarsDataRowAdapter calendarsDataRowAdapter2 = calendars2[m];
			if (calendarsDataRowAdapter2.RowState == DataRowState.Deleted)
			{
				calendarsDataRowAdapter2.RejectChanges();
				ArrayList arrayList5 = (ArrayList)hashtable2[calendarsDataRowAdapter2.CAL_UID];
				if (arrayList5 != null)
				{
					context.Error.AddRowErrorTag(880375920u, ULSCat.msoulscat_PS_ProjectCalendars, calendarsDataRowAdapter2, PSErrorID.CalendarCannotDeleteCalendarUsedByProject, PSDBUtility.GuidArrayToCommaDelimitedString((Guid[])arrayList5.ToArray(typeof(Guid))));
				}
				calendarsDataRowAdapter2.Delete();
			}
		}
	}

	public bool DoesCalendarExist(Guid calendarGuid, bool treatReservedGuidsAsExisting)
	{
		if (((guidToAddedOrDeletedOrBaseInformation[calendarGuid] == null && guidToCopiedOrModifiedCalendars[calendarGuid] == null) || guidToJustDeleted.ContainsKey(calendarGuid)) && !guidToJustAdded.ContainsKey(calendarGuid))
		{
			if (treatReservedGuidsAsExisting)
			{
				return calendarGuid.Equals(Guid.Empty);
			}
			return false;
		}
		return true;
	}

	public MinimalCalendarInformation GetAddedOrDeletedOrBaseInformationFromDB(Guid calendarGuid)
	{
		return (MinimalCalendarInformation)guidToAddedOrDeletedOrBaseInformation[calendarGuid];
	}

	public ICalData GetCopiedOrModifiedOrJustAddedCalendar(Guid calendarGuid)
	{
		ICalData copiedOrModifiedCalendarFromDB = GetCopiedOrModifiedCalendarFromDB(calendarGuid);
		if (copiedOrModifiedCalendarFromDB != null && !guidToJustDeleted.ContainsKey(calendarGuid))
		{
			return copiedOrModifiedCalendarFromDB;
		}
		return (ICalData)guidToJustAdded[calendarGuid];
	}

	public bool HasCalendarBeenDeleted(Guid calendarGuid)
	{
		return guidToJustDeleted.ContainsKey(calendarGuid);
	}

	public bool HasCalendarNameBeenAddedOrChanged(string name)
	{
		object obj = namesAddedOrChanged[name];
		return obj != null;
	}

	public bool IsCalendarUsedByChangedException(Guid calendarGuid)
	{
		return calendarsUsedByChangedException.ContainsKey(calendarGuid);
	}

	public void SetJustAdded(ICalData calData)
	{
		guidToJustAdded[calData.calGuid] = calData;
	}

	public bool GetJustAdded(Guid calendarGuid)
	{
		return guidToJustAdded[calendarGuid] != null;
	}

	public void SetJustAddedOrChangedName(ICalData calendar)
	{
		namesAddedOrChanged[calendar.calInfo.Name] = calendar;
	}

	public void SetJustDeleted(Guid calendarGuid)
	{
		guidToJustDeleted[calendarGuid] = guidToJustDeleted;
		if (guidToJustAdded.ContainsKey(calendarGuid))
		{
			guidToJustAdded.Remove(calendarGuid);
		}
	}

	private ICalData GetCopiedOrModifiedCalendarFromDB(Guid calendarGuid)
	{
		return (ICalData)guidToCopiedOrModifiedCalendars[calendarGuid];
	}
}
