using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CalendarAdapterUtilities
{
	protected IPlatformContext _context;

	private Guid standardCalendarGuid = Guid.Empty;

	private string standardCalendarName;

	public Guid StandardCalendarGuid
	{
		get
		{
			if (standardCalendarGuid.Equals(Guid.Empty))
			{
				CalendarTableDataSet enterpriseStandardCalendar = _context.Dal.Operational.Project.GetEnterpriseStandardCalendar();
				if (enterpriseStandardCalendar.Calendars.Count > 0)
				{
					standardCalendarGuid = enterpriseStandardCalendar.Calendars[0].CAL_UID;
				}
				else
				{
					_context.Error.AddGeneralErrorTag(880375655u, ULSCat.msoulscat_PS_ProjectCalendars, PSErrorID.CalendarStandardCalendarNotFound.ToString(), PSErrorID.CalendarStandardCalendarNotFound);
				}
			}
			return standardCalendarGuid;
		}
	}

	public string StandardCalendarName
	{
		get
		{
			if (standardCalendarName == null)
			{
				CalendarTableDataSet calendarTableDataSet = _context.Dal.Operational.Project.CalMinimalCalendarsByUIDList(PSDBUtility.GuidArrayToCommaDelimitedString(new Guid[1] { StandardCalendarGuid }));
				if (calendarTableDataSet.Calendars.Count > 0)
				{
					standardCalendarName = calendarTableDataSet.Calendars[0].CAL_NAME;
				}
			}
			return standardCalendarName;
		}
	}

	public CalendarAdapterUtilities(IPlatformContext context)
	{
		_context = context;
	}

	public void ConvertPhysicalToLogicalDataSet(PhysicalCalendarsDataTableAdapter physicalCalendarTableAdapater, CalendarDataSetAdapter calendarDataSetAdapter, bool isBaseCalendar)
	{
		for (int i = 0; i < physicalCalendarTableAdapater.Count; i++)
		{
			AddCalendarToDataSet(physicalCalendarTableAdapater, i, calendarDataSetAdapter, isBaseCalendar);
		}
		calendarDataSetAdapter.AcceptChanges();
	}

	public CalendarTableDataSet CreateCalendarTableDataSet(CalendarDataSetAdapter calendarDataSet, PreprocessedCalendarsInformation calendarsInformation)
	{
		return CreateCalendarTableDataSet(calendarDataSet, calendarsInformation, null, null);
	}

	public CalendarTableDataSet CreateCalendarTableDataSet(CalendarDataSetAdapter calendarDataSet, PreprocessedCalendarsInformation calendarsInformation, Hashtable calendarsChangedGuids, Hashtable calendarsChangedData)
	{
		CalendarTableDataSet calendarTableDataSet = new CalendarTableDataSet();
		for (int i = 0; i < calendarDataSet.Calendars.Count; i++)
		{
			CalendarsDataRowAdapter calendarsDataRowAdapter = calendarDataSet.Calendars[i];
			CalendarTableDataSet.CalendarsRow calendarsRow = calendarTableDataSet.Calendars.NewCalendarsRow();
			switch (calendarsDataRowAdapter.RowState)
			{
			case DataRowState.Deleted:
				calendarsDataRowAdapter.RejectChanges();
				calendarsRow.CAL_UID = calendarsDataRowAdapter.CAL_UID;
				calendarsDataRowAdapter.Delete();
				if (calendarsInformation.GetAddedOrDeletedOrBaseInformationFromDB(calendarsRow.CAL_UID) == null)
				{
					continue;
				}
				break;
			case DataRowState.Added:
			case DataRowState.Modified:
			{
				ICalData copiedOrModifiedOrJustAddedCalendar = calendarsInformation.GetCopiedOrModifiedOrJustAddedCalendar(calendarsDataRowAdapter.CAL_UID);
				if (copiedOrModifiedOrJustAddedCalendar == null)
				{
					continue;
				}
				if (calendarsDataRowAdapter.RowState == DataRowState.Added || (calendarsDataRowAdapter.RowState == DataRowState.Modified && calendarsDataRowAdapter.CAL_UID != copiedOrModifiedOrJustAddedCalendar.calGuid))
				{
					calendarsChangedGuids?.Add(copiedOrModifiedOrJustAddedCalendar.calGuid, null);
				}
				calendarsChangedData?.Add(copiedOrModifiedOrJustAddedCalendar.calGuid, null);
				calendarsRow.CAL_UID = copiedOrModifiedOrJustAddedCalendar.calGuid;
				calendarsRow.CAL_IS_BASE_CAL = copiedOrModifiedOrJustAddedCalendar.fIsBase;
				if (!copiedOrModifiedOrJustAddedCalendar.fIsBase)
				{
					calendarsRow.SetCAL_NAMENull();
					calendarsRow.CAL_BASE_UID = copiedOrModifiedOrJustAddedCalendar.calInfo.BaseCalendarGuid;
				}
				else
				{
					calendarsRow.CAL_NAME = copiedOrModifiedOrJustAddedCalendar.calInfo.Name;
				}
				calendarsRow.CAL_INFO = WebProjDataReader.CreateCalendarInfo(copiedOrModifiedOrJustAddedCalendar.calInfo).Data;
				break;
			}
			case DataRowState.Unchanged:
				if (!calendarsInformation.IsCalendarUsedByChangedException(calendarsDataRowAdapter.CAL_UID))
				{
					continue;
				}
				goto case DataRowState.Added;
			default:
				continue;
			}
			calendarTableDataSet.Calendars.Rows.Add(calendarsRow);
			calendarsRow.AcceptChanges();
			switch (calendarsDataRowAdapter.RowState)
			{
			case DataRowState.Deleted:
				calendarsRow.Delete();
				continue;
			case DataRowState.Added:
				calendarsRow.SetAdded();
				continue;
			case DataRowState.Unchanged:
			case DataRowState.Modified:
				if (!calendarDataSet.Calendars.IsResourceDataSet || !calendarsInformation.GetJustAdded(calendarsRow.CAL_UID))
				{
					break;
				}
				goto case DataRowState.Added;
			default:
				continue;
			}
			calendarsRow.SetModified();
		}
		return calendarTableDataSet;
	}

	public PreprocessedCalendarsInformation PreprocessCalendarDataSet(CalendarDataSetAdapter calendarDataSet, bool validateOnly, bool resourceCalendar)
	{
		return PreprocessCalendarDataSet(calendarDataSet, validateOnly, resourceCalendar, null);
	}

	public PreprocessedCalendarsInformation PreprocessCalendarDataSet(CalendarDataSetAdapter calendarDataSet, bool validateOnly, bool resourceCalendar, Hashtable baseCalendarsChangedGuids)
	{
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Expected O, but got Unknown
		calendarDataSet.Calendars.Table.DataSet.EnforceConstraints = false;
		PreprocessedCalendarsInformation preprocessedCalendarsInformation = new PreprocessedCalendarsInformation(_context, calendarDataSet, resourceCalendar);
		CalendarExceptionsDataTableAdapter calendarExceptions = calendarDataSet.CalendarExceptions;
		Dictionary<Guid, IEnumerable<CalendarExceptionsDataRowAdapter>> dictionary = (from adapterRow in calendarExceptions
			group adapterRow by adapterRow.CAL_UID).ToDictionary((IGrouping<Guid, CalendarExceptionsDataRowAdapter> grp) => grp.Key, (IGrouping<Guid, CalendarExceptionsDataRowAdapter> grp) => grp.AsEnumerable());
		DataColumn dataColumn = calendarDataSet.Calendars.Table.Columns["BinaryCAL_INFO"];
		ArrayList arrayList = (resourceCalendar ? null : new ArrayList());
		ReadOnlyServerSettings readOnlyServerSettings = null;
		for (int num = 0; num < calendarDataSet.Calendars.Count; num++)
		{
			CalendarsDataRowAdapter calendarsDataRowAdapter = calendarDataSet.Calendars[num];
			DataRowState rowState = calendarsDataRowAdapter.RowState;
			if ((rowState == DataRowState.Added || rowState == DataRowState.Modified) && resourceCalendar && !calendarsDataRowAdapter.IsBaseCalendarUniqueIdNull() && !preprocessedCalendarsInformation.DoesCalendarExist(calendarsDataRowAdapter.BaseCalendarUniqueId, treatReservedGuidsAsExisting: false) && (calendarsDataRowAdapter.RowState != DataRowState.Added || !calendarsDataRowAdapter.BaseCalendarUniqueId.Equals(Guid.Empty)))
			{
				if (readOnlyServerSettings == null)
				{
					readOnlyServerSettings = ServerSettings.GetReadOnlySettings(_context);
				}
				if (readOnlyServerSettings.GetValue<byte>("WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE") == 0)
				{
					_context.Error.AddRowErrorTag(880375656u, ULSCat.msoulscat_PS_ProjectCalendars, calendarsDataRowAdapter, PSErrorID.CalendarInvalidBaseCalendarUniqueId);
				}
			}
			switch (calendarsDataRowAdapter.RowState)
			{
			default:
				_context.Error.AddRowErrorTag(880375657u, ULSCat.msoulscat_PS_ProjectCalendars, calendarsDataRowAdapter, PSErrorID.GeneralInvalidDataRowState);
				continue;
			case DataRowState.Deleted:
				if (!calendarsDataRowAdapter.IsCalendarUniqueIdToDuplicateNull())
				{
					_context.Error.AddRowErrorTag(880375658u, ULSCat.msoulscat_PS_ProjectCalendars, calendarsDataRowAdapter, PSErrorID.CalCalendarUniqueIdToDuplicateShouldBeNull);
				}
				if (!preprocessedCalendarsInformation.DoesCalendarExist(calendarsDataRowAdapter.CAL_UID, treatReservedGuidsAsExisting: false))
				{
					if (resourceCalendar)
					{
						calendarDataSet.Calendars.Table.Rows.RemoveAt(num);
						num--;
					}
					else
					{
						_context.Error.AddRowErrorTag(880375659u, ULSCat.msoulscat_PS_ProjectCalendars, calendarsDataRowAdapter, PSErrorID.CalendarNotFound);
					}
					continue;
				}
				if (StandardCalendarGuid.Equals(calendarsDataRowAdapter.CAL_UID))
				{
					_context.Error.AddRowErrorTag(880375660u, ULSCat.msoulscat_PS_ProjectCalendars, calendarsDataRowAdapter, PSErrorID.CalendarCannotDeleteStandardCalendar);
					continue;
				}
				arrayList?.Add(calendarsDataRowAdapter.CAL_UID);
				preprocessedCalendarsInformation.SetJustDeleted(calendarsDataRowAdapter.CAL_UID);
				break;
			case DataRowState.Modified:
			{
				ICalData copiedOrModifiedOrJustAddedCalendar2 = preprocessedCalendarsInformation.GetCopiedOrModifiedOrJustAddedCalendar(calendarsDataRowAdapter.CAL_UID);
				if (copiedOrModifiedOrJustAddedCalendar2 == null)
				{
					if (!resourceCalendar)
					{
						_context.Error.AddRowErrorTag(880375661u, ULSCat.msoulscat_PS_ProjectCalendars, calendarsDataRowAdapter, PSErrorID.CalendarNotFound);
						continue;
					}
					break;
				}
				if (resourceCalendar && ((ResourceDataSet.ResourcesRow)calendarsDataRowAdapter.Row).RES_TYPE == 1 && copiedOrModifiedOrJustAddedCalendar2.calInfo.BaseCalendarGuid != Guid.Empty)
				{
					copiedOrModifiedOrJustAddedCalendar2.calInfo.BaseCalendarGuid = Guid.Empty;
					baseCalendarsChangedGuids?.Add(calendarsDataRowAdapter.CAL_UID, baseCalendarsChangedGuids);
				}
				else if (resourceCalendar && !calendarsDataRowAdapter.IsBaseCalendarUniqueIdNull() && copiedOrModifiedOrJustAddedCalendar2.calInfo.BaseCalendarGuid != calendarsDataRowAdapter.BaseCalendarUniqueId)
				{
					copiedOrModifiedOrJustAddedCalendar2.calInfo.BaseCalendarGuid = calendarsDataRowAdapter.BaseCalendarUniqueId;
					baseCalendarsChangedGuids?.Add(calendarsDataRowAdapter.CAL_UID, baseCalendarsChangedGuids);
				}
				else if (resourceCalendar && ((ResourceDataSet.ResourcesRow)calendarsDataRowAdapter.Row).RES_TYPE != 1 && copiedOrModifiedOrJustAddedCalendar2.calInfo.BaseCalendarGuid == Guid.Empty)
				{
					copiedOrModifiedOrJustAddedCalendar2.calInfo.BaseCalendarGuid = StandardCalendarGuid;
					baseCalendarsChangedGuids?.Add(calendarsDataRowAdapter.CAL_UID, baseCalendarsChangedGuids);
				}
				if (!resourceCalendar && !calendarsDataRowAdapter.IsCAL_NAMENull() && !copiedOrModifiedOrJustAddedCalendar2.calInfo.Name.Equals(calendarsDataRowAdapter.CAL_NAME) && !SetCalendarName(preprocessedCalendarsInformation, calendarsDataRowAdapter, copiedOrModifiedOrJustAddedCalendar2))
				{
					continue;
				}
				break;
			}
			case DataRowState.Added:
			{
				if (preprocessedCalendarsInformation.DoesCalendarExist(calendarsDataRowAdapter.CAL_UID, treatReservedGuidsAsExisting: true))
				{
					if (!resourceCalendar || _context.Error.GetRowErrors(calendarsDataRowAdapter).Length == 0)
					{
						_context.Error.AddRowErrorTag(880375662u, ULSCat.msoulscat_PS_ProjectCalendars, calendarsDataRowAdapter, PSErrorID.CalendarAlreadyExists);
					}
					continue;
				}
				if (!resourceCalendar && calendarsDataRowAdapter.IsCAL_NAMENull())
				{
					_context.Error.AddRowErrorTag(880375663u, ULSCat.msoulscat_PS_ProjectCalendars, calendarsDataRowAdapter, PSErrorID.CalendarNameShouldNotBeNull);
					continue;
				}
				BasicCalendar val;
				if (calendarsDataRowAdapter.IsCalendarUniqueIdToDuplicateNull())
				{
					val = new BasicCalendar(calendarsDataRowAdapter.CAL_NAME, (DayInfo[])null, (CalendarException[])(object)DailyCalendarException.EmptyDailyCalendarExceptions, (BasicCalendar)null);
				}
				else
				{
					ICalData copiedOrModifiedOrJustAddedCalendar = preprocessedCalendarsInformation.GetCopiedOrModifiedOrJustAddedCalendar(calendarsDataRowAdapter.CalendarUniqueIdToDuplicate);
					if (copiedOrModifiedOrJustAddedCalendar == null || copiedOrModifiedOrJustAddedCalendar.fIsResCal)
					{
						_context.Error.AddRowErrorTag(880375664u, ULSCat.msoulscat_PS_ProjectCalendars, calendarsDataRowAdapter, PSErrorID.CalendarInvalidUniqueIdToDuplicate);
						continue;
					}
					val = copiedOrModifiedOrJustAddedCalendar.calInfo.Clone();
				}
				if (resourceCalendar)
				{
					if (!calendarsDataRowAdapter.IsBaseCalendarUniqueIdNull() && !calendarsDataRowAdapter.BaseCalendarUniqueId.Equals(Guid.Empty))
					{
						val.BaseCalendarGuid = calendarsDataRowAdapter.BaseCalendarUniqueId;
					}
					else
					{
						val.BaseCalendarGuid = StandardCalendarGuid;
					}
				}
				CalData calData = new CalData();
				calData.calInfo = val;
				calData.calGuid = calendarsDataRowAdapter.CAL_UID;
				calData.fIsBase = !resourceCalendar;
				calData.fIsBaseline = false;
				calData.fIsResCal = resourceCalendar;
				if (!resourceCalendar && !SetCalendarName(preprocessedCalendarsInformation, calendarsDataRowAdapter, calData))
				{
					continue;
				}
				if (resourceCalendar)
				{
					baseCalendarsChangedGuids?.Add(calendarsDataRowAdapter.CAL_UID, baseCalendarsChangedGuids);
				}
				preprocessedCalendarsInformation.SetJustAdded(calData);
				break;
			}
			case DataRowState.Unchanged:
				break;
			}
			if (resourceCalendar && calendarsDataRowAdapter.RowState != DataRowState.Deleted && dataColumn != null && !calendarsDataRowAdapter.Row.IsNull(dataColumn))
			{
				DataRowState rowState2 = calendarsDataRowAdapter.RowState;
				if (rowState2 == DataRowState.Added || rowState2 == DataRowState.Modified)
				{
					ICalData copiedOrModifiedOrJustAddedCalendar3 = preprocessedCalendarsInformation.GetCopiedOrModifiedOrJustAddedCalendar(calendarsDataRowAdapter.CAL_UID);
					DalDataAccess.ProjDataRow projDataRow = new DalDataAccess.ProjDataRow(calendarsDataRowAdapter);
					ByteArray byteArray = projDataRow.GetByteArray(dataColumn.ColumnName);
					ProjectErrorInformation errorInformation = null;
					Guid baseCalendarGuid = copiedOrModifiedOrJustAddedCalendar3.calInfo.BaseCalendarGuid;
					DalDataAccess.FillCalendarInfo(copiedOrModifiedOrJustAddedCalendar3, byteArray, copiedOrModifiedOrJustAddedCalendar3.calInfo.Name, ref errorInformation);
					copiedOrModifiedOrJustAddedCalendar3.calInfo.BaseCalendarGuid = baseCalendarGuid;
					Validation.LogErrorInformation(calendarsDataRowAdapter, _context, errorInformation);
				}
			}
			if (!dictionary.ContainsKey(calendarsDataRowAdapter.CAL_UID))
			{
				continue;
			}
			foreach (CalendarExceptionsDataRowAdapter item in dictionary[calendarsDataRowAdapter.CAL_UID])
			{
				switch (item.RowState)
				{
				default:
					_context.Error.AddRowErrorTag(880375665u, ULSCat.msoulscat_PS_ProjectCalendars, item, PSErrorID.GeneralInvalidDataRowState);
					break;
				case DataRowState.Added:
				case DataRowState.Deleted:
				{
					DataRowState rowState3 = calendarsDataRowAdapter.RowState;
					if (rowState3 != DataRowState.Unchanged && rowState3 == DataRowState.Deleted)
					{
						if (item.RowState == DataRowState.Added)
						{
							_context.Error.AddRowErrorTag(880375666u, ULSCat.msoulscat_PS_ProjectCalendars, item, PSErrorID.CalendarCannotModifyExceptionsForCalendarBeingDeleted);
						}
						break;
					}
					ICalData copiedOrModifiedOrJustAddedCalendar4 = preprocessedCalendarsInformation.GetCopiedOrModifiedOrJustAddedCalendar(calendarsDataRowAdapter.CAL_UID);
					if (copiedOrModifiedOrJustAddedCalendar4 == null)
					{
						_context.Error.AddRowErrorTag(880375667u, ULSCat.msoulscat_PS_ProjectCalendars, item, PSErrorID.CalendarNotFound);
						break;
					}
					CalendarException ex = ConvertExceptionRowToException(item);
					if (ex != null)
					{
						if (item.RowState == DataRowState.Deleted)
						{
							ProjectErrorInformation projectErrorInformation = copiedOrModifiedOrJustAddedCalendar4.calInfo.DeleteException(ex);
							Validation.LogErrorInformation(item, _context, projectErrorInformation);
						}
						else
						{
							ProjectErrorInformation projectErrorInformation2 = copiedOrModifiedOrJustAddedCalendar4.calInfo.AddExceptions((CalendarException[])(object)new CalendarException[1] { ex });
							Validation.LogErrorInformation(item, _context, projectErrorInformation2);
						}
					}
					break;
				}
				case DataRowState.Unchanged:
					break;
				}
			}
			dictionary.Remove(calendarsDataRowAdapter.CAL_UID);
		}
		dictionary.Values.SelectMany((IEnumerable<CalendarExceptionsDataRowAdapter> rows) => rows).Apply(delegate(CalendarExceptionsDataRowAdapter row)
		{
			_context.Error.AddRowErrorTag(880375668u, ULSCat.msoulscat_PS_ProjectCalendars, row, PSErrorID.CalendarUnusedCalendarException, row.Name);
		});
		if (!_context.Error.HasErrors && arrayList != null && arrayList.Count > 0)
		{
			Guid[] deletedCalendars = (Guid[])arrayList.ToArray(typeof(Guid));
			preprocessedCalendarsInformation.CheckIfCalendarInUse(_context, deletedCalendars, calendarDataSet);
		}
		return preprocessedCalendarsInformation;
	}

	private static int GetMaxDayInfoShift()
	{
		return 5;
	}

	private void AddCalendarToDataSet(PhysicalCalendarsDataTableAdapter physicalCalendarTable, int indexCalendar, CalendarDataSetAdapter calendarDataSetAdapter, bool isBaseCalendar)
	{
		PhysicalCalendarsDataRowAdapter physicalCalendarsDataRowAdapter = physicalCalendarTable[indexCalendar];
		if (isBaseCalendar)
		{
			CalendarsDataRowAdapter calendarsDataRowAdapter = calendarDataSetAdapter.Calendars.NewCalendarsRow();
			calendarsDataRowAdapter.CopyCalendarsRowInCalendarDataSetFromCalendarTableDataSet(physicalCalendarsDataRowAdapter);
			calendarDataSetAdapter.Calendars.AddCalendarsRow(calendarsDataRowAdapter);
		}
		else
		{
			((ResourceDataSet.ResourcesDataTable)calendarDataSetAdapter.Calendars.Table).FindByRES_UID(physicalCalendarsDataRowAdapter.CAL_UID).BaseCalendarUniqueId = physicalCalendarsDataRowAdapter.CAL_BASE_UID;
		}
		CalendarFieldTracker tracker = calendarDataSetAdapter.CalendarExceptions.Tracker;
		if (tracker.CheckForFieldInCalendarDataSetCalendarExceptions || tracker.CheckForFieldInResourceDataSetCalendarExceptions)
		{
			ProjectErrorInformation errorInformation = null;
			ICalData calendarDataFromDataRow = _context.Dal.Operational.Dataedit.GetCalendarDataFromDataRow(physicalCalendarTable, indexCalendar, ref errorInformation);
			AddExceptionsToDataSet(calendarDataFromDataRow, calendarDataSetAdapter.CalendarExceptions);
		}
	}

	private static void AddDayInfoToRow(CalendarException calendarException, CalendarExceptionsDataRowAdapter calendarExceptionRow)
	{
		if (calendarException.DayInfo == null || calendarException.DayInfo.ShiftCount <= 0)
		{
			return;
		}
		calendarExceptionRow.Shift1Start = calendarException.DayInfo.GetShift(0).ShiftStart;
		calendarExceptionRow.Shift1Finish = calendarException.DayInfo.GetShift(0).ShiftEnd;
		if (calendarException.DayInfo.ShiftCount <= 1)
		{
			return;
		}
		calendarExceptionRow.Shift2Start = calendarException.DayInfo.GetShift(1).ShiftStart;
		calendarExceptionRow.Shift2Finish = calendarException.DayInfo.GetShift(1).ShiftEnd;
		if (calendarException.DayInfo.ShiftCount <= 2)
		{
			return;
		}
		calendarExceptionRow.Shift3Start = calendarException.DayInfo.GetShift(2).ShiftStart;
		calendarExceptionRow.Shift3Finish = calendarException.DayInfo.GetShift(2).ShiftEnd;
		if (calendarException.DayInfo.ShiftCount > 3)
		{
			calendarExceptionRow.Shift4Start = calendarException.DayInfo.GetShift(3).ShiftStart;
			calendarExceptionRow.Shift4Finish = calendarException.DayInfo.GetShift(3).ShiftEnd;
			if (calendarException.DayInfo.ShiftCount > 4)
			{
				calendarExceptionRow.Shift5Start = calendarException.DayInfo.GetShift(4).ShiftStart;
				calendarExceptionRow.Shift5Finish = calendarException.DayInfo.GetShift(5).ShiftEnd;
			}
		}
	}

	private static void AddDayMaskInformationToRow(int dayMask, CalendarExceptionsDataRowAdapter calendarExceptionRow)
	{
		calendarExceptionRow.RecurrenceDays = dayMask;
	}

	private static void AddExceptionInformationToRow(CalendarException calendarException, CalendarExceptionsDataRowAdapter calendarExceptionRow)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected I4, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		calendarExceptionRow.Name = ((WorkDefinition)calendarException).Name;
		calendarExceptionRow.Start = ((WorkDefinition)calendarException).Start.DaysToDate();
		calendarExceptionRow.Finish = ((WorkDefinition)calendarException).Finish.DaysToDate();
		AddDayInfoToRow(calendarException, calendarExceptionRow);
		CalendarExceptionPriority priority = calendarException.Priority;
		switch ((int)priority)
		{
		case 0:
		case 1:
			calendarExceptionRow.RecurrenceType = 0;
			calendarExceptionRow.RecurrenceFrequency = 1;
			break;
		case 7:
		{
			calendarExceptionRow.RecurrenceType = 1;
			DailySkipCalendarException ex6 = (DailySkipCalendarException)calendarException;
			calendarExceptionRow.RecurrenceFrequency = ex6.SkipCount + 1;
			break;
		}
		case 4:
		{
			calendarExceptionRow.RecurrenceType = 3;
			MonthlyOnGivenDayCalendarException ex5 = (MonthlyOnGivenDayCalendarException)calendarException;
			calendarExceptionRow.RecurrenceFrequency = ex5.SkipCount + 1;
			calendarExceptionRow.RecurrenceMonthDay = ((DayOfMonthException)ex5).DayOfMonth;
			break;
		}
		case 5:
		{
			calendarExceptionRow.RecurrenceType = 3;
			MonthlyPositionalCalendarException ex4 = (MonthlyPositionalCalendarException)calendarException;
			calendarExceptionRow.RecurrenceFrequency = ex4.SkipCount + 1;
			AddExceptionPositionInformationToRow(((PositionalCalendarException)ex4).DayMask, ((PositionalCalendarException)ex4).NumericalPosition, calendarExceptionRow);
			break;
		}
		case 6:
		{
			calendarExceptionRow.RecurrenceType = 2;
			WeeklyCalendarException ex3 = (WeeklyCalendarException)calendarException;
			calendarExceptionRow.RecurrenceFrequency = ex3.SkipCount + 1;
			AddDayMaskInformationToRow(ex3.DayMask, calendarExceptionRow);
			break;
		}
		case 2:
		{
			calendarExceptionRow.RecurrenceType = 4;
			calendarExceptionRow.RecurrenceFrequency = 1;
			YearlyOnGivenDayCalendarException ex2 = (YearlyOnGivenDayCalendarException)calendarException;
			calendarExceptionRow.RecurrenceMonthDay = ((DayOfMonthException)ex2).DayOfMonth;
			AddMonthInformationToRow(ex2.MonthNumber, calendarExceptionRow);
			break;
		}
		case 3:
		{
			calendarExceptionRow.RecurrenceType = 4;
			calendarExceptionRow.RecurrenceFrequency = 1;
			YearlyPositionalCalendarException ex = (YearlyPositionalCalendarException)calendarException;
			AddMonthInformationToRow(ex.MonthNumber, calendarExceptionRow);
			AddExceptionPositionInformationToRow(((PositionalCalendarException)ex).DayMask, ((PositionalCalendarException)ex).NumericalPosition, calendarExceptionRow);
			break;
		}
		case 8:
			break;
		}
	}

	private static void AddExceptionPositionInformationToRow(int dayMask, CalendarExceptionNumericalPosition numericalPosition, CalendarExceptionsDataRowAdapter calendarExceptionRow)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected I4, but got Unknown
		AddDayMaskInformationToRow(dayMask, calendarExceptionRow);
		calendarExceptionRow.RecurrencePosition = (int)numericalPosition;
	}

	private static void AddExceptionsToDataSet(ICalData calendar, CalendarExceptionsDataTableAdapter calendarExceptionTableAdapter)
	{
		BasicCalendar calInfo = calendar.calInfo;
		for (int i = 0; i < calInfo.ExceptionCount; i++)
		{
			CalendarException exception = calInfo.GetException(i);
			CalendarExceptionsDataRowAdapter calendarExceptionsDataRowAdapter = calendarExceptionTableAdapter.NewCalendarExceptionsRow();
			calendarExceptionsDataRowAdapter.CAL_UID = calendar.calGuid;
			AddExceptionInformationToRow(exception, calendarExceptionsDataRowAdapter);
			calendarExceptionTableAdapter.AddCalendarExceptionsRow(calendarExceptionsDataRowAdapter);
		}
	}

	private static void AddMonthInformationToRow(int monthNumber, CalendarExceptionsDataRowAdapter calendarExceptionRow)
	{
		calendarExceptionRow.RecurrenceMonth = monthNumber;
	}

	private DayInfo ConvertExceptionRowToDayInfo(CalendarExceptionsDataRowAdapter calendarExceptionRow)
	{
		int maxDayInfoShift = GetMaxDayInfoShift();
		ArrayList arrayList = new ArrayList(maxDayInfoShift);
		bool flag = false;
		for (int i = 0; i < maxDayInfoShift; i++)
		{
			GetShiftNullState(calendarExceptionRow, i, out var shiftStartNull, out var shiftFinishNull);
			if (shiftStartNull && shiftFinishNull)
			{
				continue;
			}
			if (shiftStartNull || shiftFinishNull)
			{
				_context.Error.AddRowErrorTag(880375669u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarOnlyOneShiftIsNull, i + 1, calendarExceptionRow.Name);
				flag = true;
				continue;
			}
			GetShiftValues(calendarExceptionRow, i, out var shiftStart, out var shiftFinish);
			ProjectErrorInformation val = null;
			Shift value = Shift.CreateShift(shiftStart, shiftFinish, false, ref val);
			if (val != null)
			{
				flag = true;
				Validation.LogErrorInformation(calendarExceptionRow, _context, val, 2);
			}
			else if (arrayList.Count == i)
			{
				arrayList.Add(value);
			}
			else
			{
				flag = true;
				_context.Error.AddRowErrorTag(880375670u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarInvalidShifts, i + 1);
			}
		}
		ProjectErrorInformation val2 = null;
		DayInfo result = DayInfo.CreateDayInfo((Shift[])arrayList.ToArray(typeof(Shift)), ref val2);
		if (val2 != null)
		{
			flag = true;
			Validation.LogErrorInformation(calendarExceptionRow, _context, val2);
		}
		if (flag)
		{
			return null;
		}
		return result;
	}

	private CalendarException ConvertExceptionRowToException(CalendarExceptionsDataRowAdapter calendarExceptionRow)
	{
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		if (calendarExceptionRow.IsStartNull() || calendarExceptionRow.IsFinishNull())
		{
			_context.Error.AddRowErrorTag(880375671u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarBadDateValue, calendarExceptionRow.Name);
			return null;
		}
		if (calendarExceptionRow.Start > calendarExceptionRow.Finish)
		{
			_context.Error.AddRowErrorTag(929524325u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarBadDateValue, calendarExceptionRow.Name);
			return null;
		}
		if (calendarExceptionRow.IsRecurrenceTypeNull())
		{
			_context.Error.AddRowErrorTag(880375672u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarInvalidRecurrenceType, calendarExceptionRow.Name);
			return null;
		}
		ProjectErrorInformation val = null;
		DayType val2 = DayType.FromDateTime(calendarExceptionRow.Start, ref val);
		DayType val3 = DayType.FromDateTime(calendarExceptionRow.Finish, ref val);
		DayInfo val4 = ConvertExceptionRowToDayInfo(calendarExceptionRow);
		if (val4 == null || val != null)
		{
			Validation.LogErrorInformation(calendarExceptionRow, _context, val);
			return null;
		}
		string text = (calendarExceptionRow.IsNameNull() ? "" : calendarExceptionRow.Name);
		int num = (calendarExceptionRow.IsRecurrenceFrequencyNull() ? 1 : calendarExceptionRow.RecurrenceFrequency);
		CalendarException result = null;
		int dayMask;
		switch ((CalendarConstants.CalendarRecurrenceType)calendarExceptionRow.RecurrenceType)
		{
		case CalendarConstants.CalendarRecurrenceType.Daily:
			if (!calendarExceptionRow.IsRecurrenceDaysNull() || !calendarExceptionRow.IsRecurrenceMonthDayNull() || !calendarExceptionRow.IsRecurrenceMonthNull() || !calendarExceptionRow.IsRecurrencePositionNull() || num != 1)
			{
				if (num != 1)
				{
					_context.Error.AddRowErrorTag(880375673u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarInvalidRecurrenceFrequency, calendarExceptionRow.Name);
				}
				if (!calendarExceptionRow.IsRecurrenceDaysNull())
				{
					_context.Error.AddRowErrorTag(880375674u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceDaysShouldBeNull, calendarExceptionRow.Name);
				}
				if (!calendarExceptionRow.IsRecurrenceMonthDayNull())
				{
					_context.Error.AddRowErrorTag(880375856u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceMonthDayShouldBeNull, calendarExceptionRow.Name);
				}
				if (!calendarExceptionRow.IsRecurrenceMonthNull())
				{
					_context.Error.AddRowErrorTag(880375857u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceMonthShouldBeNull, calendarExceptionRow.Name);
				}
				if (!calendarExceptionRow.IsRecurrencePositionNull())
				{
					_context.Error.AddRowErrorTag(880375858u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrencePositionShouldBeNull, calendarExceptionRow.Name);
				}
			}
			else
			{
				result = (CalendarException)(object)DailyCalendarException.CreateDailyCalendarException(text, val2, val3, val4, ref val);
			}
			break;
		case CalendarConstants.CalendarRecurrenceType.DailySkip:
			if (!calendarExceptionRow.IsRecurrenceDaysNull() || !calendarExceptionRow.IsRecurrenceMonthDayNull() || !calendarExceptionRow.IsRecurrenceMonthNull() || !calendarExceptionRow.IsRecurrencePositionNull())
			{
				if (!calendarExceptionRow.IsRecurrenceDaysNull())
				{
					_context.Error.AddRowErrorTag(880375859u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceDaysShouldBeNull, calendarExceptionRow.Name);
				}
				if (!calendarExceptionRow.IsRecurrenceMonthDayNull())
				{
					_context.Error.AddRowErrorTag(880375860u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceMonthDayShouldBeNull, calendarExceptionRow.Name);
				}
				if (!calendarExceptionRow.IsRecurrenceMonthNull())
				{
					_context.Error.AddRowErrorTag(880375861u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceMonthShouldBeNull, calendarExceptionRow.Name);
				}
				if (!calendarExceptionRow.IsRecurrencePositionNull())
				{
					_context.Error.AddRowErrorTag(880375862u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrencePositionShouldBeNull, calendarExceptionRow.Name);
				}
			}
			else
			{
				result = (CalendarException)(object)DailySkipCalendarException.CreateDailySkipCalendarException(text, val2, val3, val4, num - 1, ref val);
			}
			break;
		case CalendarConstants.CalendarRecurrenceType.Weekly:
			if (calendarExceptionRow.IsRecurrenceDaysNull() || !calendarExceptionRow.IsRecurrenceMonthDayNull() || !calendarExceptionRow.IsRecurrenceMonthNull() || !calendarExceptionRow.IsRecurrencePositionNull())
			{
				if (calendarExceptionRow.IsRecurrenceDaysNull())
				{
					_context.Error.AddRowErrorTag(880375863u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceDaysShouldNotBeNull, calendarExceptionRow.Name);
				}
				if (!calendarExceptionRow.IsRecurrenceMonthDayNull())
				{
					_context.Error.AddRowErrorTag(880375864u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceMonthDayShouldBeNull, calendarExceptionRow.Name);
				}
				if (!calendarExceptionRow.IsRecurrenceMonthNull())
				{
					_context.Error.AddRowErrorTag(880375865u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceMonthShouldBeNull, calendarExceptionRow.Name);
				}
				if (!calendarExceptionRow.IsRecurrencePositionNull())
				{
					_context.Error.AddRowErrorTag(880375905u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrencePositionShouldBeNull, calendarExceptionRow.Name);
				}
			}
			else if (GetDayMask(calendarExceptionRow, out dayMask))
			{
				result = (CalendarException)(object)WeeklyCalendarException.CreateWeeklyCalendarException(text, val2, val3, val4, num - 1, dayMask, ref val);
			}
			break;
		case CalendarConstants.CalendarRecurrenceType.Monthly:
		case CalendarConstants.CalendarRecurrenceType.Yearly:
		{
			bool flag = 4 == calendarExceptionRow.RecurrenceType;
			bool positional;
			int dayOfMonth;
			int monthNumber;
			CalendarExceptionNumericalPosition exceptionPosition;
			if (flag && num != 1)
			{
				_context.Error.AddRowErrorTag(880375906u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarInvalidRecurrenceFrequency, calendarExceptionRow.Name);
			}
			else if (GetMonthDayOrPositionalInformation(calendarExceptionRow, flag, out positional, out dayOfMonth, out monthNumber, out dayMask, out exceptionPosition))
			{
				if (!positional || (dayMask & (dayMask - 1)) == 0 || dayMask == 127)
				{
					result = (CalendarException)((!flag) ? ((!positional) ? ((object)MonthlyOnGivenDayCalendarException.CreateMonthlyOnGivenDayCalendarException(text, val2, val3, val4, num - 1, dayOfMonth, ref val)) : ((object)MonthlyPositionalCalendarException.CreateMonthlyPositionalCalendarException(text, val2, val3, val4, num - 1, dayMask, exceptionPosition, ref val))) : ((!positional) ? ((object)YearlyOnGivenDayCalendarException.CreateYearlyOnGivenDayCalendarException(text, val2, val3, val4, dayOfMonth, monthNumber, ref val)) : ((object)YearlyPositionalCalendarException.CreateYearlyPositionalCalendarException(text, val2, val3, val4, dayMask, exceptionPosition, monthNumber, ref val))));
					break;
				}
				_context.Error.AddRowErrorTag(880375907u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarInvalidRecurrenceDays, calendarExceptionRow.Name);
			}
			break;
		}
		default:
			_context.Error.AddRowErrorTag(880375908u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarInvalidRecurrenceType, calendarExceptionRow.Name);
			break;
		}
		if (val != null)
		{
			Validation.LogErrorInformation(calendarExceptionRow, _context, val);
			return null;
		}
		return result;
	}

	private bool GetDayMask(CalendarExceptionsDataRowAdapter calendarExceptionRow, out int dayMask)
	{
		dayMask = calendarExceptionRow.RecurrenceDays;
		if (dayMask == 0 || (dayMask & 0x7F) != dayMask)
		{
			_context.Error.AddRowErrorTag(880375909u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarInvalidRecurrenceDays, calendarExceptionRow.Name);
			return false;
		}
		return true;
	}

	private static bool IsValidExceptionPosition(int exceptionPosition)
	{
		return Enum.IsDefined(typeof(CalendarExceptionNumericalPosition), exceptionPosition);
	}

	private bool GetMonthDayOrPositionalInformation(CalendarExceptionsDataRowAdapter calendarExceptionRow, bool isYearlyException, out bool positional, out int dayOfMonth, out int monthNumber, out int dayMask, out CalendarExceptionNumericalPosition exceptionPosition)
	{
		dayOfMonth = 0;
		monthNumber = 0;
		dayMask = 0;
		exceptionPosition = (CalendarExceptionNumericalPosition)0;
		positional = true;
		if (isYearlyException)
		{
			if (calendarExceptionRow.IsRecurrenceMonthNull())
			{
				_context.Error.AddRowErrorTag(880375911u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceMonthShouldNotBeNull, calendarExceptionRow.Name);
				return false;
			}
			monthNumber = calendarExceptionRow.RecurrenceMonth;
		}
		else if (!calendarExceptionRow.IsRecurrenceMonthNull())
		{
			_context.Error.AddRowErrorTag(880375912u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceMonthShouldBeNull, calendarExceptionRow.Name);
			return false;
		}
		if (!calendarExceptionRow.IsRecurrenceMonthDayNull())
		{
			positional = false;
			if (!calendarExceptionRow.IsRecurrencePositionNull() || !calendarExceptionRow.IsRecurrenceDaysNull())
			{
				_context.Error.AddRowErrorTag(880375910u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarInvalidCombinationOfMonthDayAndPosition, calendarExceptionRow.Name);
				return false;
			}
			dayOfMonth = calendarExceptionRow.RecurrenceMonthDay;
		}
		else
		{
			if (calendarExceptionRow.IsRecurrenceDaysNull() || calendarExceptionRow.IsRecurrencePositionNull())
			{
				if (calendarExceptionRow.IsRecurrenceDaysNull())
				{
					_context.Error.AddRowErrorTag(880375914u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrenceDaysShouldNotBeNull, calendarExceptionRow.Name);
				}
				if (calendarExceptionRow.IsRecurrencePositionNull())
				{
					_context.Error.AddRowErrorTag(880375915u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarRecurrencePositionShouldNotBeNull, calendarExceptionRow.Name);
				}
				return false;
			}
			if (!GetDayMask(calendarExceptionRow, out dayMask))
			{
				return false;
			}
			if (!IsValidExceptionPosition(calendarExceptionRow.RecurrencePosition))
			{
				_context.Error.AddRowErrorTag(880375916u, ULSCat.msoulscat_PS_ProjectCalendars, calendarExceptionRow, PSErrorID.CalendarInvalidRecurrencePosition, calendarExceptionRow.Name);
				return false;
			}
			exceptionPosition = (CalendarExceptionNumericalPosition)calendarExceptionRow.RecurrencePosition;
		}
		return true;
	}

	private static void GetShiftNullState(CalendarExceptionsDataRowAdapter calendarExceptionRow, int indexShift, out bool shiftStartNull, out bool shiftFinishNull)
	{
		switch (indexShift)
		{
		case 0:
			shiftStartNull = calendarExceptionRow.IsShift1StartNull();
			shiftFinishNull = calendarExceptionRow.IsShift1FinishNull();
			break;
		case 1:
			shiftStartNull = calendarExceptionRow.IsShift2StartNull();
			shiftFinishNull = calendarExceptionRow.IsShift2FinishNull();
			break;
		case 2:
			shiftStartNull = calendarExceptionRow.IsShift3StartNull();
			shiftFinishNull = calendarExceptionRow.IsShift3FinishNull();
			break;
		case 3:
			shiftStartNull = calendarExceptionRow.IsShift4StartNull();
			shiftFinishNull = calendarExceptionRow.IsShift4FinishNull();
			break;
		default:
			shiftStartNull = calendarExceptionRow.IsShift5StartNull();
			shiftFinishNull = calendarExceptionRow.IsShift5FinishNull();
			break;
		}
	}

	private static void GetShiftValues(CalendarExceptionsDataRowAdapter calendarExceptionRow, int indexShift, out int shiftStart, out int shiftFinish)
	{
		switch (indexShift)
		{
		case 0:
			shiftStart = calendarExceptionRow.Shift1Start;
			shiftFinish = calendarExceptionRow.Shift1Finish;
			break;
		case 1:
			shiftStart = calendarExceptionRow.Shift2Start;
			shiftFinish = calendarExceptionRow.Shift2Finish;
			break;
		case 2:
			shiftStart = calendarExceptionRow.Shift3Start;
			shiftFinish = calendarExceptionRow.Shift3Finish;
			break;
		case 3:
			shiftStart = calendarExceptionRow.Shift4Start;
			shiftFinish = calendarExceptionRow.Shift4Finish;
			break;
		default:
			shiftStart = calendarExceptionRow.Shift5Start;
			shiftFinish = calendarExceptionRow.Shift5Finish;
			break;
		}
	}

	private bool SetCalendarName(PreprocessedCalendarsInformation calendarsInformation, CalendarsDataRowAdapter calendarRowWithNewName, ICalData calendar)
	{
		if (calendarsInformation.HasCalendarNameBeenAddedOrChanged(calendarRowWithNewName.CAL_NAME))
		{
			_context.Error.AddRowErrorTag(880375917u, ULSCat.msoulscat_PS_ProjectCalendars, calendarRowWithNewName, PSErrorID.GeneralDuplicatedNames, string.Empty);
			return false;
		}
		using (CalendarTableDataSet calendarTableDataSet = _context.Dal.Operational.Project.ReadMatchingCalendarInfo(calendarRowWithNewName.CAL_NAME))
		{
			CalendarTableDataSet.CalendarsDataTable calendars = calendarTableDataSet.Calendars;
			if (calendars != null)
			{
				for (int i = 0; i < calendars.Count; i++)
				{
					Guid cAL_UID = calendars[i].CAL_UID;
					if (!cAL_UID.Equals(calendarRowWithNewName.CAL_UID))
					{
						ICalData copiedOrModifiedOrJustAddedCalendar = calendarsInformation.GetCopiedOrModifiedOrJustAddedCalendar(cAL_UID);
						if ((copiedOrModifiedOrJustAddedCalendar == null || copiedOrModifiedOrJustAddedCalendar.calInfo.Name.Equals(calendarRowWithNewName.CAL_NAME)) && !calendarsInformation.HasCalendarBeenDeleted(cAL_UID))
						{
							_context.Error.AddRowErrorTag(880375918u, ULSCat.msoulscat_PS_ProjectCalendars, calendarRowWithNewName, PSErrorID.GeneralDuplicatedNames, string.Empty);
							return false;
						}
					}
				}
			}
		}
		ProjectErrorInformation val = calendar.calInfo.SetName(calendarRowWithNewName.CAL_NAME, false, false);
		if (val != null)
		{
			Validation.LogErrorInformation(calendarRowWithNewName, _context, val);
			return false;
		}
		calendarsInformation.SetJustAddedOrChangedName(calendar);
		return true;
	}
}
