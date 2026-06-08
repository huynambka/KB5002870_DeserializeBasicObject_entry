using System;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.TimeSheets;

internal class TimeSheetSettings
{
	private TimeSheetSettingsDataSet.TimeSheetSettingsDataTable Settings { get; set; }

	public int DefaultDisplayEnum => Settings[0].WADMIN_TS_DEF_DISPLAY_ENUM;

	public Guid DefaultViewUid
	{
		get
		{
			if (IsTiedMode)
			{
				return ViewConstants.SingleEntryViewUID;
			}
			return ViewConstants.MyTimesheetViewUID;
		}
	}

	public bool IsTiedMode
	{
		get
		{
			if (!Settings[0].IsWADMIN_TS_TIED_MODENull())
			{
				return Settings[0].WADMIN_TS_TIED_MODE;
			}
			return false;
		}
	}

	public byte DefaultTimeSheetEntryMode => Settings[0].WADMIN_TS_DEF_ENTRY_MODE_ENUM;

	public WorkFormatType WorkFormat
	{
		get
		{
			if (Settings[0].WADMIN_TS_REPORT_UNIT_ENUM == 0)
			{
				return WorkFormatType.Hours;
			}
			return WorkFormatType.Days;
		}
	}

	internal static TimeSheetSettings GetInstance(PJContext context)
	{
		return GetInstance(context.PSI.AdminWebService.ReadTimeSheetSettings().TimeSheetSettings);
	}

	internal static TimeSheetSettings GetInstance(TimeSheetSettingsDataSet.TimeSheetSettingsDataTable timesheetSettings)
	{
		return new TimeSheetSettings(timesheetSettings);
	}

	internal static TimeSheetSettings GetInstance(TimeSheetSettingsAndPeriodDataSet.TimeSheetSettingsRow row)
	{
		TimeSheetSettingsDataSet.TimeSheetSettingsDataTable timeSheetSettingsDataTable = new TimeSheetSettingsDataSet.TimeSheetSettingsDataTable();
		TimeSheetSettingsDataSet.TimeSheetSettingsRow timeSheetSettingsRow = timeSheetSettingsDataTable.NewTimeSheetSettingsRow();
		foreach (DataColumn column in timeSheetSettingsDataTable.Columns)
		{
			timeSheetSettingsRow[column.ColumnName] = row[column.ColumnName];
		}
		timeSheetSettingsDataTable.AddTimeSheetSettingsRow(timeSheetSettingsRow);
		return GetInstance(timeSheetSettingsDataTable);
	}

	protected TimeSheetSettings(TimeSheetSettingsDataSet.TimeSheetSettingsDataTable timesheetSettings)
	{
		Settings = timesheetSettings;
	}
}
